using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform cam; //rotacion en el eje x

    [Header("Configuración")]
    [Tooltip("Sensibilidad de rotación del ratón.")]
    [SerializeField] private float m_mouseSensitivity = 200f;
    [Tooltip("Limite de rotación vertical (pitch) para evitar que la cámara se voltee.")]
    [SerializeField] private Vector2 m_pitchLimits = new Vector2(-40f, 80f);
    protected float m_yaw = 0f; // rotación horizontal
    protected float m_pitch = 0f; // rotación vertical


    //Colisiones
    [Header("Colisiones")]
    [Tooltip("Las capas con las que la cámara colisionará.")]
    [SerializeField] private LayerMask m_collisionMask;
    [Tooltip("Distancia mínima entre la cámara y el objetivo.")]
    [SerializeField] private float m_collisionBuffer = 0.2f;
    [SerializeField] private float m_cameraPositionLerpSpeed = 5f;

    private Transform _cameraTransform;
    private float _targetDistance;
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Si no pusiste offset, dale uno por defecto
        if (cam != null && cam.localPosition == Vector3.zero)
            cam.localPosition = new Vector3(0f, 0f, -5f);

        _cameraTransform = transform.GetChild(0);
        _targetDistance = -_cameraTransform.localPosition.z;
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        HandleRotation();

        HandleCollision();
    }

    private void HandleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * m_mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * m_mouseSensitivity * Time.deltaTime;

        m_yaw += mouseX;

        m_pitch -= mouseY; // Invertir para que mover el ratón hacia arriba mire hacia arriba
        m_pitch = Mathf.Clamp(m_pitch, m_pitchLimits.x, m_pitchLimits.y);

        transform.rotation = Quaternion.Euler(m_pitch, 0f, 0f);

        //yaw en el pivot (este script va en el pivot)
        transform.rotation = Quaternion.Euler(0f, m_yaw, 0f);

        // Pitch en la cámara hija
        if (cam != null)
            cam.localRotation = Quaternion.Euler(m_pitch, 0f, 0f);
    }

    private void HandleCollision()
    {
        Vector3 desiredPosition = transform.TransformPoint(new Vector3(0f, 0f, -_targetDistance));
        RaycastHit hit;

        if (Physics.Linecast(transform.position, desiredPosition, out hit, m_collisionMask))
        {
            desiredPosition = hit.point + hit.normal * m_collisionBuffer;
        }

        _cameraTransform.position = Vector3.Lerp(_cameraTransform.position, desiredPosition, Time.deltaTime * m_cameraPositionLerpSpeed);
    }
}
