using UnityEngine;
using UnityEngine.InputSystem;

public class DragCamera : MonoBehaviour
{
    [SerializeField] private float dragSpeed = 1f;
    [SerializeField] private Camera targerCamera;

    [SerializeField] private bool clampXPostion = false;
    [SerializeField] private bool clampYPostion = false;

    [SerializeField] private Vector2 clampXValue = Vector2.zero;
    [SerializeField] private Vector2 clampYValue = Vector2.zero;
    
    private Vector2 _dragOrigin;

    private void OnEnable()
    {
        MapHandler.SetCamera += SetCameraY;
    }

    private void OnDisable()
    {
        MapHandler.SetCamera -= SetCameraY;
    }

    private void SetCameraY(float y)
    {
        Vector3 position = transform.position;
        position.y = y;
        transform.position = position;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        targerCamera = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePostion = Mouse.current.position.ReadValue();
            
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            _dragOrigin = mousePostion;
            return;
        }
        
        if (!Mouse.current.rightButton.isPressed)
            return;

        Vector2 delta = mousePostion - _dragOrigin;
        _dragOrigin = mousePostion;

        Vector2 viewportDelta = new Vector2(delta.x / Screen.width, delta.y / Screen.height);

        float cameraHeight = targerCamera.orthographicSize * 2f;
        float cameraWidth = cameraHeight * targerCamera.aspect;

        Vector3 move = -targerCamera.transform.right * viewportDelta.x * cameraWidth + 
                       -targerCamera.transform.up * viewportDelta.y * cameraHeight;
        
        Vector3 calculatedPosition = transform.position + move * dragSpeed;
        
        if (clampXPostion)
        {
            calculatedPosition.x = Mathf.Clamp(calculatedPosition.x, clampXValue.x, clampXValue.y);
        }
        if (clampYPostion)
        {
            calculatedPosition.y = Mathf.Clamp(calculatedPosition.y, clampYValue.x, clampYValue.y);
        }

        transform.position = calculatedPosition;
    }
}
