using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public interface IEscapeUsable
{
    void Use();
}

[RequireComponent(typeof(CharacterController))]
public class EscapePlayer : MonoBehaviour
{
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6f;
    public float mouseSensitivity = 2f;
    public float interactDistance = 3f;

    CharacterController body;
    Camera cam;
    Light flashlight;
    float pitch;
    float fallSpeed;

    void Start()
    {
        body = GetComponent<CharacterController>();
        cam = GetComponentInChildren<Camera>();

        // Create the flashlight on the camera
        var lightObject = new GameObject("Flashlight");
        lightObject.transform.SetParent(cam.transform, false);
        flashlight = lightObject.AddComponent<Light>();
        flashlight.type = LightType.Spot;
        flashlight.range = 20f;
        flashlight.spotAngle = 50f;
        flashlight.intensity = 3f;
        flashlight.enabled = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        Move();

        if (FlashlightPressed()) flashlight.enabled = !flashlight.enabled;
        if (InteractPressed()) Interact();
    }

    void Look()
    {
        Vector2 mouse = MouseInput() * mouseSensitivity;
        transform.Rotate(0f, mouse.x, 0f);
        pitch = Mathf.Clamp(pitch - mouse.y, -80f, 80f);
        cam.transform.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void Move()
    {
        Vector2 input = MoveInput();
        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        direction = Vector3.ClampMagnitude(direction, 1f);

        float speed = SprintHeld() ? sprintSpeed : walkSpeed;

        // Gravity
        if (body.isGrounded) fallSpeed = -1f;
        else fallSpeed -= 9.81f * Time.deltaTime;

        Vector3 velocity = direction * speed + Vector3.up * fallSpeed;
        body.Move(velocity * Time.deltaTime);
    }

    void Interact()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            IEscapeUsable usable = hit.collider.GetComponentInParent<IEscapeUsable>();
            if (usable != null) usable.Use();
        }
    }

#if ENABLE_INPUT_SYSTEM
    Vector2 MoveInput()
    {
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
        float y = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        return new Vector2(x, y);
    }
    Vector2 MouseInput() => Mouse.current == null ? Vector2.zero : Mouse.current.delta.ReadValue() * 0.05f;
    bool SprintHeld() => Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
    bool FlashlightPressed() => Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
    bool InteractPressed() => Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
    Vector2 MoveInput()
    {
        float x = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        float y = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
        return new Vector2(x, y);
    }
    Vector2 MouseInput() => new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
    bool SprintHeld() => Input.GetKey(KeyCode.LeftShift);
    bool FlashlightPressed() => Input.GetKeyDown(KeyCode.F);
    bool InteractPressed() => Input.GetKeyDown(KeyCode.E);
#endif
}