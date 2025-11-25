using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch; 

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [Header("Input Data")]
    public bool isSculpting;      
    public Vector2 inputPosition; 
    public float pressure;        

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable() { EnhancedTouchSupport.Enable(); }
    private void OnDisable() { EnhancedTouchSupport.Disable(); }

    private void Update()
    {
        // DEBUG: Mouse algilaniyor mu?
        if (Mouse.current == null) {
            Debug.LogError("Mouse (veya Trackpad) BULUNAMADI! Input System ayarlari hatali olabilir.");
            return;
        }

        // 1. Mouse Testi (En basit hali)
        if (Mouse.current.leftButton.isPressed)
        {
            Debug.Log("TIKLAMA ALGILANDI! Pozisyon: " + Mouse.current.position.ReadValue());
            isSculpting = true;
            inputPosition = Mouse.current.position.ReadValue();
            pressure = 1.0f;
        }
        else
        {
            isSculpting = false;
        }
    }
}