using UnityEngine;
using UnityEngine.InputSystem;

public class LockMouse : MonoBehaviour
{
    [SerializeField] private bool lockOnStart = true;

    void Start()
    {
        if (lockOnStart)
            Lock();
    }

    public void Lock()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Unlock()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Unlock();
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame
                 && Cursor.lockState != CursorLockMode.Locked)
            Lock();
    }
}
