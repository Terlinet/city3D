using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum MobileControlAction
{
    Forward,
    Backward,
    Left,
    Right,
    Interact,
    Jump,
    Sprint,
    SwapCharacter
}

public static class MobileControlState
{
    private static readonly HashSet<MobileControlAction> HeldActions =
        new HashSet<MobileControlAction>();

    private static Vector2 joystickAxis;

    public static Vector2 JoystickAxis => joystickAxis;

    public static float Horizontal =>
        Mathf.Clamp(
            joystickAxis.x +
            (HeldActions.Contains(MobileControlAction.Right) ? 1f : 0f) -
            (HeldActions.Contains(MobileControlAction.Left) ? 1f : 0f),
            -1f, 1f);

    public static float Vertical =>
        Mathf.Clamp(
            joystickAxis.y +
            (HeldActions.Contains(MobileControlAction.Forward) ? 1f : 0f) -
            (HeldActions.Contains(MobileControlAction.Backward) ? 1f : 0f),
            -1f, 1f);

    public static bool InteractRequested { get; private set; }
    public static bool JumpRequested { get; private set; }
    public static bool SwapCharacterRequested { get; private set; }

    public static void SetJoystick(Vector2 axis)
    {
        joystickAxis = Vector2.ClampMagnitude(axis, 1f);
    }

    public static void ResetJoystick()
    {
        joystickAxis = Vector2.zero;
    }

    public static bool IsHeld(MobileControlAction action) =>
        HeldActions.Contains(action);

    public static void SetHeld(MobileControlAction action, bool held)
    {
        if (held)
            HeldActions.Add(action);
        else
            HeldActions.Remove(action);
    }

    public static void RequestInteract()
    {
        InteractRequested = true;
    }

    public static bool ConsumeInteract()
    {
        if (!InteractRequested)
            return false;

        InteractRequested = false;
        return true;
    }

    public static void RequestJump()
    {
        JumpRequested = true;
    }

    public static bool ConsumeJump()
    {
        if (!JumpRequested)
            return false;

        JumpRequested = false;
        return true;
    }

    public static void RequestSwapCharacter()
    {
        SwapCharacterRequested = true;
    }

    public static bool ConsumeSwapCharacter()
    {
        if (!SwapCharacterRequested)
            return false;

        SwapCharacterRequested = false;
        return true;
    }
}

public sealed class TouchControlButton : MonoBehaviour, IPointerDownHandler,
    IPointerUpHandler, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField] private MobileControlAction action;
    [SerializeField] private Text label;

    public void Initialize(MobileControlAction controlAction, Text buttonLabel)
    {
        action = controlAction;
        label = buttonLabel;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (action != MobileControlAction.Interact &&
            action != MobileControlAction.Jump &&
            action != MobileControlAction.SwapCharacter)
            MobileControlState.SetHeld(action, true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        MobileControlState.SetHeld(action, false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (action == MobileControlAction.Sprint)
            MobileControlState.SetHeld(action, false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (action == MobileControlAction.Interact)
            MobileControlState.RequestInteract();
        else if (action == MobileControlAction.Jump)
            MobileControlState.RequestJump();
        else if (action == MobileControlAction.SwapCharacter)
            MobileControlState.RequestSwapCharacter();
    }
}
