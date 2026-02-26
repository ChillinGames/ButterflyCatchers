using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ButtonText : MonoBehaviour
{
    public RectTransform targetText;
    public InputActionReference triggerAction;

    private Vector2 endPos = new Vector2(0, -7);
    private Vector2 startPos = new Vector2(0, 18);
    private bool IsDown = false;

    void OnEnable() { if (triggerAction != null) triggerAction.action.performed += OnTriggered; }
    void OnDisable() { if (triggerAction != null) triggerAction.action.performed -= OnTriggered; }

    private void OnTriggered(InputAction.CallbackContext context)
    {
        if (EventSystem.current.currentSelectedGameObject == gameObject)
        {
            // if (context.ReadValue<float>() == 1) TriggerMove(true);
            // else TriggerMove(false);
        }
    }

    public void TriggerMove(bool Pressed)
    {
        triggerAction.action.Enable();
        Debug.Log(gameObject.name + " TriggerMove pressed " + Pressed);
        if (Pressed) targetText.anchoredPosition = endPos;
        else targetText.anchoredPosition = startPos;
        // targetText.ForceUpdateRectTransforms();
        IsDown = !IsDown;
    }



}
