using UnityEngine;
using UnityEngine.InputSystem;

public class MenuManager : MonoBehaviour
{
    public PauseMenu pauseMenuUI;
    public CharacterSelectMenu characterSelectMenu;
    private InputManager _InputManager;
    private bool isResults = false;
    private bool isPaused = false;

    void Start()
    {
        Globals.PlayersMenuManagers.Add(this);
        Transform UIHolder = transform.parent;
        _InputManager = UIHolder.GetComponentInParent<InputManager>();
        InputActionMap inputUiActions = _InputManager.UIActionMap;
        inputUiActions.FindAction("OpenPauseMenu").performed += ctx => OnPause();
        pauseMenuUI.gameObject.SetActive(false);
        // characterSelectMenu.gameObject.SetActive(false);
    }

    public void OnPause()
    {
        if (!isResults)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void CharacterSelect(bool on)
    {
        characterSelectMenu.gameObject.SetActive(on);
        // _InputManager.MovementControl(!on);
        // Time.timeScale = on ? 0f : 1f;
    }

    public void PauseGame()
    {
        if (Globals.GameState != Globals.eGameState.Tally)
        {
            _InputManager.MovementControl(false);
            pauseMenuUI.gameObject.SetActive(true); // Show the pause menu
            Time.timeScale = 0f; // Pause game time
            isPaused = true;
            Globals.GameState = Globals.eGameState.Pause;
        }
    }
    public void OpenResultsMenu()
    {
        isResults = true;
        _InputManager.MovementControl(false);
        pauseMenuUI.gameObject.SetActive(true);
        pauseMenuUI.EnableExit(false);
        Globals.GameState = Globals.eGameState.Tally;
    }

    public void ResumeGame() // Public method for a "Resume" button in your menu
    {
        _InputManager.MovementControl(true);
        pauseMenuUI.gameObject.SetActive(false); // Hide the pause menu
        Time.timeScale = 1f; // Resume game time
        isPaused = false;
        isResults = false;
        pauseMenuUI.EnableExit(true);
        Globals.GameState = Globals.eGameState.InGame;
    }

    // public void CloseResultsMenu()
    // {
    //     isResults = false;
    //     pauseMenuUI.gameObject.SetActive(false);
    //     pauseMenuUI.EnableExit(true);
    // }
}