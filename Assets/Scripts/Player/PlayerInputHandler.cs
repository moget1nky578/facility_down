using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("Управление (Input System)")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference reloadAction;

    public bool InventoryPressedThisFrame { get; private set; }
    public bool ReloadPressedThisFrame { get; private set; }
    public bool IsInMinigame { get; set; }
    public Vector2 MoveInput { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsAttacking { get; private set; }
    public bool AttackPressedThisFrame { get; private set; }
    public Vector2 MouseWorldPos { get; private set; }


    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        sprintAction.action.Enable();
        attackAction.action.Enable();
        if (reloadAction != null) reloadAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        sprintAction.action.Disable();
        attackAction.action.Disable();
        if (reloadAction != null) reloadAction.action.Disable();
    }

    private void Update()
    {
        MoveInput = moveAction.action.ReadValue<Vector2>();
        IsSprinting = sprintAction.action.IsPressed();

        IsAttacking = !IsInMinigame && attackAction.action.IsPressed();
        AttackPressedThisFrame = !IsInMinigame && attackAction.action.WasPressedThisFrame();

        ReloadPressedThisFrame = (reloadAction != null && reloadAction.action.WasPressedThisFrame()) || (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame);

        InventoryPressedThisFrame = Keyboard.current != null && (Keyboard.current.tabKey.wasPressedThisFrame || Keyboard.current.iKey.wasPressedThisFrame);

        if (mainCam != null && !IsInMinigame)
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            MouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);
        }
    }
}
