using UnityEngine;
using UnityEngine.InputSystem;

public class InputComponent : MonoBehaviour
{
    #region Input Actions
    [SerializeField] private InputActionProperty ShootAction;
    [SerializeField] private InputActionProperty PauseMenuAction;
    [SerializeField] private InputActionProperty UndoAction;
    #endregion

    public void OnEnable()
    {
        ShootAction.action?.Enable();
        PauseMenuAction.action?.Enable();
        UndoAction.action?.Enable();
    }

    public void OnDisable()
    {
        ShootAction.action?.Disable();
        PauseMenuAction.action?.Disable();
        UndoAction.action?.Disable();
    }
}