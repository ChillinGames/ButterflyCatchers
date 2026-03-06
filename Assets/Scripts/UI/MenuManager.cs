using UnityEngine;
using UnityEngine.InputSystem;

public class MenuManager : MonoBehaviour {
    public PauseMenu pauseMenuUI;
    public CharacterSelectMenu characterSelectMenu;
    [SerializeField] private GameObject pauseLeftArrow;
    [SerializeField] private GameObject pauseRightArrow;
    private InputManager _InputManager;
    private InputAction _navigateAction;
    private float _navigateAllowedAt;
    private bool isResults = false;
    private bool isPaused = false;
    private const float NavigateRepeatDelay = 0.2f;

    void Start() {
        Globals.PlayersMenuManagers.Add(this);
        Transform UIHolder = transform.parent;
        _InputManager = UIHolder.GetComponentInParent<InputManager>();
        InputActionMap inputUiActions = _InputManager.UIActionMap;
        inputUiActions.FindAction("OpenPauseMenu").performed += ctx => OnPause();
        _navigateAction = inputUiActions.FindAction("Navigate");
        if (_navigateAction != null) _navigateAction.performed += OnNavigatePerformed;
        pauseMenuUI.gameObject.SetActive(false);
        SetPauseArrowsVisible(false);
    }

    void OnDestroy() {
        if (_navigateAction != null) _navigateAction.performed -= OnNavigatePerformed;
    }

    public void OnPause() {
        if (!isResults) {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void CharacterSelect(bool on) {
        if (isPaused) {
            characterSelectMenu.SetCurrentCharacterOnly(true);
            pauseMenuUI.gameObject.SetActive(!on);
            characterSelectMenu.gameObject.SetActive(on);
            SetPauseArrowsVisible(true);
            return;
        }

        characterSelectMenu.SetCurrentCharacterOnly(false);
        characterSelectMenu.gameObject.SetActive(on);
        if (_InputManager != null) _InputManager.MovementControl(!on);
    }

    public void OpenLevelCharacterSelect() {
        isPaused = false;
        isResults = false;
        pauseMenuUI.gameObject.SetActive(false);
        SetPauseArrowsVisible(false);
        pauseMenuUI.EnableExit(true);
        Globals.GameState = Globals.eGameState.InGame;
        CharacterSelect(true);
    }

    public void CyclePausedMenus(bool right) {
        if (!isPaused || isResults) return;
        _ = right;

        bool showCharacterSelect = !characterSelectMenu.gameObject.activeSelf;
        CharacterSelect(showCharacterSelect);
    }

    private void OnNavigatePerformed(InputAction.CallbackContext context) {
        if (!isPaused || isResults) return;
        if (Time.unscaledTime < _navigateAllowedAt) return;

        Vector2 direction = context.ReadValue<Vector2>();
        if (direction.x >= 0.5f) {
            CyclePausedMenusRight();
            _navigateAllowedAt = Time.unscaledTime + NavigateRepeatDelay;
        }
        else if (direction.x <= -0.5f) {
            CyclePausedMenusLeft();
            _navigateAllowedAt = Time.unscaledTime + NavigateRepeatDelay;
        }
    }

    public void CyclePausedMenusLeft() {
        CyclePausedMenus(false);
    }

    public void CyclePausedMenusRight() {
        CyclePausedMenus(true);
    }

    public void PauseGame() {
        if (Globals.GameState != Globals.eGameState.Tally) {
            _InputManager.MovementControl(false);
            pauseMenuUI.gameObject.SetActive(true); // Show the pause menu
            characterSelectMenu.gameObject.SetActive(false);
            SetPauseArrowsVisible(true);
            Time.timeScale = 0f; // Pause game time
            isPaused = true;
            Globals.GameState = Globals.eGameState.Pause;
        }
    }
    public void OpenResultsMenu() {
        isResults = true;
        _InputManager.MovementControl(false);
        pauseMenuUI.gameObject.SetActive(true);
        characterSelectMenu.gameObject.SetActive(false);
        SetPauseArrowsVisible(false);
        pauseMenuUI.EnableExit(false);
        Globals.GameState = Globals.eGameState.Tally;
    }

    public void ResumeGame() // Public method for a "Resume" button in your menu
    {
        _InputManager.MovementControl(true);
        pauseMenuUI.gameObject.SetActive(false); // Hide the pause menu
        characterSelectMenu.gameObject.SetActive(false);
        SetPauseArrowsVisible(false);
        Time.timeScale = 1f; // Resume game time
        isPaused = false;
        isResults = false;
        pauseMenuUI.EnableExit(true);
        Globals.GameState = Globals.eGameState.InGame;
    }

    private void SetPauseArrowsVisible(bool visible) {
        if (pauseLeftArrow != null) pauseLeftArrow.SetActive(visible);
        if (pauseRightArrow != null) pauseRightArrow.SetActive(visible);
    }

    // public void CloseResultsMenu()
    // {
    //     isResults = false;
    //     pauseMenuUI.gameObject.SetActive(false);
    //     pauseMenuUI.EnableExit(true);
    // }
}