using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public InputActionMap PlayerActionMap;
    public InputActionMap UIActionMap;
    void Awake()
    {
        InputActionAsset _inputActions = this.GetComponent<PlayerInput>().actions;
        PlayerActionMap = _inputActions.FindActionMap("Player");
        UIActionMap = _inputActions.FindActionMap("UI");
    }

    void OnEnable()
    {
        PlayerActionMap.Enable();
        UIActionMap.Enable();
    }
    void OnDisable()
    {
        PlayerActionMap.Disable();
        UIActionMap.Disable();
    }

    public void MovementControl(bool TurnOnInput)
    {
        if (TurnOnInput) PlayerActionMap.Enable();
        else PlayerActionMap.Disable();
    }
}
