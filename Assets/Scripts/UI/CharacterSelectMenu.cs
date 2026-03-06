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
    public TMP_Text TextActionButton;
    public RectTransform ActionButtonRect;
    private Color overflowBarColor = new Color32(0, 255, 255, 255);

    private int SelectedIndex = 0;
    private InputManager _inputManager;
    private InputAction _navigateAction;
    private InputAction _submitAction;
    private float _submitAllowedAt = 0f;
    private float _navigateAllowedAt = 0f;
    private bool _isCurrentCharacterOnly = false;
    private const float ActionButtonSelectWidth = 436.7f;
    private const float ActionButtonExitWidth = 340.8278f;
    private const float NavigateRepeatDelay = 0.2f;
    private const float StatBarMinWidth = 75f;
    private const float StatBarMaxWidth = 311f;
    private const float OverflowBarMinWidth = 75f;
    private const float OverflowBarMaxWidth = 311f;

    private Image _imgRunOverflow;
    private Image _imgSwingOverflow;
    private Image _imgRangeOverflow;
    private Image _imgAuraOverflow;
    private Image _imgLuckOverflow;

    public void OnEnable()
    // public void OpenMenu()
    {
        if (Assets.i != null) {
            SyncSelectedIndexFromCurrentCharacter();
            CharLoad(Assets.i.Stats_Characters[SelectedIndex]);
            RefreshActionButtonState();
            gameObject.SetActive(true);
            Time.timeScale = 0f;
            _submitAllowedAt = Time.unscaledTime + 0.2f;
            BindInput();
        }
    }
    public void OnDisable() {
        UnbindInput();
        if (Globals.GameState != Globals.eGameState.Pause) {
            Time.timeScale = 1f;
        }
    }

    public void SetCurrentCharacterOnly(bool currentCharacterOnly) {
        _isCurrentCharacterOnly = currentCharacterOnly;
        RefreshActionButtonState();

        if (gameObject.activeInHierarchy && Assets.i != null && Assets.i.Stats_Characters.Count > 0) {
            SyncSelectedIndexFromCurrentCharacter();
            CharLoad(Assets.i.Stats_Characters[SelectedIndex]);
        }
    }

    public void Select() {
        if (_isCurrentCharacterOnly) {
            GetComponentInParent<MenuManager>().ResumeGame();
            return;
        }

        GetComponentInParent<PlayerStats>().CharBase = Assets.i.Stats_Characters[SelectedIndex];
        GetComponentInParent<MenuManager>().CharacterSelect(false);
    }

    void CharLoad(PlayerCharBase CBase) {
        if (CBase == null) return;

        EnsureOverflowBars();

        TextName.text = CBase.characterName.ToString();
        TextTitle.text = CBase.profession;
        ImgIcon.sprite = CBase.characterImage;

        PlayerRuntimeStats displayStats = GetDisplayStats();
        if (displayStats != null) {
            SetStatWidth(displayStats.run, ImgRun, _imgRunOverflow);
            SetStatWidth(displayStats.swing, ImgSwing, _imgSwingOverflow);
            SetStatWidth(displayStats.range, ImgRange, _imgRangeOverflow);
            SetStatWidth(displayStats.aura, ImgAura, _imgAuraOverflow);
            SetStatWidth(displayStats.luck, ImgLuck, _imgLuckOverflow);
            return;
        }

        SetStatWidth(CBase.run, ImgRun, _imgRunOverflow);
        SetStatWidth(CBase.swing, ImgSwing, _imgSwingOverflow);
        SetStatWidth(CBase.range, ImgRange, _imgRangeOverflow);
        SetStatWidth(CBase.aura, ImgAura, _imgAuraOverflow);
        SetStatWidth(CBase.luck, ImgLuck, _imgLuckOverflow);
    }




    public void SetWidthFromPercent(float percent, Image targetImage) {
        percent = Mathf.Clamp(percent, 0f, 100f);

        float newWidth = Mathf.Lerp(StatBarMinWidth, StatBarMaxWidth, percent / 100f);

        RectTransform rt = targetImage.rectTransform;
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);
    }

    private void SetOverflowWidthFromPercent(float percent, Image targetImage) {
        if (targetImage == null) return;

        percent = Mathf.Clamp(percent, 0f, 100f);
        if (percent <= 0f) {
            RectTransform hiddenRect = targetImage.rectTransform;
            hiddenRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0f);
            targetImage.enabled = false;
            return;
        }

        float widthLerp = Mathf.Clamp01((percent - 1f) / 99f);
        float newWidth = Mathf.Lerp(OverflowBarMinWidth, OverflowBarMaxWidth, widthLerp);

        RectTransform rt = targetImage.rectTransform;
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);
        targetImage.enabled = true;
    }

    private void SetStatWidth(float value, Image baseImage, Image overflowImage) {
        float basePercent = Mathf.Clamp(value, 0f, 100f);
        float overflowPercent = Mathf.Clamp(value - 100f, 0f, 100f);

        SetWidthFromPercent(basePercent, baseImage);
        SetOverflowWidthFromPercent(overflowPercent, overflowImage);
    }

    public void Next(bool right) {
        if (_isCurrentCharacterOnly) {
            GetComponentInParent<MenuManager>().CharacterSelect(false);
            return;
        }

        SelectedIndex += right ? 1 : -1;
        int count = Assets.i.Stats_Characters.Count;
        SelectedIndex = (SelectedIndex % count + count) % count;
        CharLoad(Assets.i.Stats_Characters[SelectedIndex]);
    }

    private void BindInput() {
        if (_inputManager == null) _inputManager = GetComponentInParent<InputManager>();
        if (_inputManager == null) return;

        if (_navigateAction == null) _navigateAction = _inputManager.UIActionMap.FindAction("Navigate");
        if (_submitAction == null) _submitAction = _inputManager.UIActionMap.FindAction("Submit");

        if (_submitAction != null) _submitAction.performed += OnSubmitPerformed;

        if (!_isCurrentCharacterOnly) {
            if (_navigateAction != null) _navigateAction.performed += OnNavigatePerformed;
        }
    }

    private void UnbindInput() {
        if (_navigateAction != null) _navigateAction.performed -= OnNavigatePerformed;
        if (_submitAction != null) _submitAction.performed -= OnSubmitPerformed;
    }

    private void OnNavigatePerformed(InputAction.CallbackContext context) {
        if (_isCurrentCharacterOnly) return;
        if (Time.unscaledTime < _navigateAllowedAt) return;

        Vector2 direction = context.ReadValue<Vector2>();
        if (direction.x >= 0.5f) {
            Next(true);
            _navigateAllowedAt = Time.unscaledTime + NavigateRepeatDelay;
        }
        else if (direction.x <= -0.5f) {
            Next(false);
            _navigateAllowedAt = Time.unscaledTime + NavigateRepeatDelay;
        }
    }

    private void OnSubmitPerformed(InputAction.CallbackContext context) {
        if (Time.unscaledTime < _submitAllowedAt) return;
        Select();
    }

    private void SyncSelectedIndexFromCurrentCharacter() {
        PlayerStats playerStats = GetComponentInParent<PlayerStats>();
        if (playerStats == null || playerStats.CharBase == null) return;

        int index = Assets.i.Stats_Characters.IndexOf(playerStats.CharBase);
        if (index >= 0) SelectedIndex = index;
    }

    private PlayerRuntimeStats GetDisplayStats() {
        if (!_isCurrentCharacterOnly) return null;

        PlayerStats playerStats = GetComponentInParent<PlayerStats>();
        if (playerStats == null) return null;
        return playerStats.CurrentStats;
    }

    private void EnsureOverflowBars() {
        _imgRunOverflow = EnsureOverflowBar(ImgRun, _imgRunOverflow);
        _imgSwingOverflow = EnsureOverflowBar(ImgSwing, _imgSwingOverflow);
        _imgRangeOverflow = EnsureOverflowBar(ImgRange, _imgRangeOverflow);
        _imgAuraOverflow = EnsureOverflowBar(ImgAura, _imgAuraOverflow);
        _imgLuckOverflow = EnsureOverflowBar(ImgLuck, _imgLuckOverflow);
    }

    private Image EnsureOverflowBar(Image baseImage, Image existingOverflow) {
        if (baseImage == null) return null;
        if (existingOverflow != null) {
            existingOverflow.color = overflowBarColor;
            existingOverflow.raycastTarget = false;
            return existingOverflow;
        }

        string overflowName = baseImage.name + "_Overflow";
        Transform existingTransform = baseImage.transform.parent.Find(overflowName);
        if (existingTransform != null) {
            Image existingImage = existingTransform.GetComponent<Image>();
            if (existingImage != null) {
                existingImage.color = overflowBarColor;
                existingImage.raycastTarget = false;
                return existingImage;
            }
        }

        GameObject overflowObj = new GameObject(overflowName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        overflowObj.transform.SetParent(baseImage.transform.parent, false);

        RectTransform baseRect = baseImage.rectTransform;
        RectTransform overflowRect = overflowObj.GetComponent<RectTransform>();
        overflowRect.anchorMin = baseRect.anchorMin;
        overflowRect.anchorMax = baseRect.anchorMax;
        overflowRect.pivot = baseRect.pivot;
        overflowRect.anchoredPosition = baseRect.anchoredPosition;
        overflowRect.sizeDelta = baseRect.sizeDelta;
        overflowRect.localScale = baseRect.localScale;
        overflowRect.localRotation = baseRect.localRotation;

        overflowObj.transform.SetSiblingIndex(baseImage.transform.GetSiblingIndex() + 1);

        Image overflowImage = overflowObj.GetComponent<Image>();
        overflowImage.sprite = baseImage.sprite;
        overflowImage.type = baseImage.type;
        overflowImage.preserveAspect = baseImage.preserveAspect;
        overflowImage.fillCenter = baseImage.fillCenter;
        overflowImage.raycastTarget = false;
        overflowImage.color = overflowBarColor;

        SetOverflowWidthFromPercent(0f, overflowImage);
        return overflowImage;
    }

    private void RefreshActionButtonState() {
        if (TextActionButton == null) {
            Transform actionTextTransform = transform.Find("Panel/SELECT/Text (TMP)");
            if (actionTextTransform != null) TextActionButton = actionTextTransform.GetComponent<TMP_Text>();
        }

        if (ActionButtonRect == null) {
            Transform actionButtonTransform = transform.Find("Panel/SELECT");
            if (actionButtonTransform != null) ActionButtonRect = actionButtonTransform.GetComponent<RectTransform>();
        }

        if (TextActionButton != null) {
            TextActionButton.text = _isCurrentCharacterOnly ? "EXIT" : "SELECT";
        }

        if (ActionButtonRect != null) {
            float targetWidth = _isCurrentCharacterOnly ? ActionButtonExitWidth : ActionButtonSelectWidth;
            ActionButtonRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
        }
    }

}
