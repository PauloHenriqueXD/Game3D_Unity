using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class FreeLookInputController : MonoBehaviour
{
    public CinemachineOrbitalFollow orbitalFollow;
    public int mouseButtonToRotate = 1; // 1 = botão direito
    public float sensitivity = 2f;

    [Header("Zoom")]
    public float zoomSpeed = 2f;
    public float minZoom = 0.5f;
    public float maxZoom = 2f;

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        ButtonControl rotateButton = GetButton(mouse, mouseButtonToRotate);
        if (rotateButton == null) return;

        // rotação da câmera
        if (rotateButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else if (rotateButton.wasReleasedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (rotateButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            orbitalFollow.HorizontalAxis.Value += delta.x * sensitivity * 0.1f;
            orbitalFollow.VerticalAxis.Value -= delta.y * sensitivity * 0.1f;
        }

        // zoom com a rodinha do mouse
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
        {
            float newValue = orbitalFollow.RadialAxis.Value - scroll * zoomSpeed * 0.01f;
            orbitalFollow.RadialAxis.Value = Mathf.Clamp(newValue, minZoom, maxZoom);
        }
    }

    ButtonControl GetButton(Mouse mouse, int index)
    {
        switch (index)
        {
            case 0: return mouse.leftButton;
            case 1: return mouse.rightButton;
            case 2: return mouse.middleButton;
            default: return null;
        }
    }
}