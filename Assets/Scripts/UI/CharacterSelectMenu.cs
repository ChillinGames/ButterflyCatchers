using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CharacterSelectMenu : MonoBehaviour {

    public TMP_Text TextName;
    public TMP_Text TextTitle;
    public Image ImgIcon;
    public Image ImgRun;
    public Image ImgSwing;
    public Image ImgRange;
    public Image ImgAura;
    public Image ImgLuck;

    private int SelectedIndex = 0;
    private InputManager _inputManager;
    private InputAction _nextAction;
    private InputAction _previousAction;
    private InputAction _submitAction;
    private float _submitAllowedAt = 0f;

    public void OnEnable()
    // public void OpenMenu()
    {
        if (Assets.i != null) {
            CharLoad(Assets.i.Stats_Characters[SelectedIndex]);
            gameObject.SetActive(true);
            Time.timeScale = 0f;
            _submitAllowedAt = Time.unscaledTime + 0.2f;
            BindInput();
        }
    }
    public void OnDisable() {
        UnbindInput();
        Time.timeScale = 1f;
    }
    public void Select() {
        GetComponentInParent<PlayerStats>().CharBase = Assets.i.Stats_Characters[SelectedIndex];
        GetComponentInParent<MenuManager>().CharacterSelect(false);
    }

    void CharLoad(PlayerCharBase CBase) {
        GetComponentInParent<PlayerStats>().CharBase = CBase;
        // Debug.Log(gameObject.name + " SelectedIndex " + (GetComponentInParent<PlayerStats>().CharBase.name).ToString());

        TextName.text = CBase.characterName.ToString();
        TextTitle.text = CBase.profession;
        ImgIcon.sprite = CBase.characterImage;

        SetWidthFromPercent(CBase.run, ImgRun);
        SetWidthFromPercent(CBase.swing, ImgSwing);
        SetWidthFromPercent(CBase.range, ImgRange);
        SetWidthFromPercent(CBase.aura, ImgAura);
        SetWidthFromPercent(CBase.luck, ImgLuck);
    }




    public void SetWidthFromPercent(float percent, Image targetImage) {
        percent = Mathf.Clamp(percent, 0f, 100f);

        float minWidth = 75f;
        float maxWidth = 311f;
        float newWidth = Mathf.Lerp(minWidth, maxWidth, percent / 100f);

        RectTransform rt = targetImage.rectTransform;
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);
    }

    public void Next(bool right) {
        SelectedIndex += right ? 1 : -1;
        int count = Assets.i.Stats_Characters.Count;
        SelectedIndex = (SelectedIndex % count + count) % count;
        CharLoad(Assets.i.Stats_Characters[SelectedIndex]);
    }

    private void BindInput() {
        if (_inputManager == null) _inputManager = GetComponentInParent<InputManager>();
        if (_inputManager == null) return;

        if (_nextAction == null) _nextAction = _inputManager.PlayerActionMap.FindAction("Next");
        if (_previousAction == null) _previousAction = _inputManager.PlayerActionMap.FindAction("Previous");
        if (_submitAction == null) _submitAction = _inputManager.UIActionMap.FindAction("Submit");

        if (_nextAction != null) _nextAction.performed += OnNextPerformed;
        if (_previousAction != null) _previousAction.performed += OnPreviousPerformed;
        if (_submitAction != null) _submitAction.performed += OnSubmitPerformed;
    }

    private void UnbindInput() {
        if (_nextAction != null) _nextAction.performed -= OnNextPerformed;
        if (_previousAction != null) _previousAction.performed -= OnPreviousPerformed;
        if (_submitAction != null) _submitAction.performed -= OnSubmitPerformed;
    }

    private void OnNextPerformed(InputAction.CallbackContext context) {
        Next(true);
    }

    private void OnPreviousPerformed(InputAction.CallbackContext context) {
        Next(false);
    }

    private void OnSubmitPerformed(InputAction.CallbackContext context) {
        if (Time.unscaledTime < _submitAllowedAt) return;
        Select();
    }

}
