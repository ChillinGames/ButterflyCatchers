using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public TMP_Text TextScore;
    public TMP_Text TextLength;
    public PlayerStats playerStats;
    public Button btnExit;
    private Image _btnExitSprite;
    private MenuManager _MenuM;
    void OnEnable()
    {
        if (_MenuM == null) _MenuM = GetComponentInParent<MenuManager>();
        if (_btnExitSprite == null) _btnExitSprite = btnExit.GetComponent<Image>();
        TextScore.text = playerStats.Money.ToString();
        TextLength.text = Globals.GameLengthMinutes + " Min";
    }
    public void Replay(bool FiveMin)
    {
        Assets.i._LevelManager.StartLevel(FiveMin);
        _MenuM.ResumeGame();
    }
    public void EnableExit(bool bolEnable)
    {
        btnExit.interactable = bolEnable;
        _btnExitSprite.color = bolEnable ? Color.white : new Color32(215, 200, 190, 255);
    }
}
