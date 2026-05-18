using Unity.Cinemachine;
using UnityEngine;

public class FollowCameraRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 3f;
    public float minVerticalAngle = -30f;
    public float maxVerticalAngle = 70f;

    private CinemachineVirtualCamera vcam;
    private CinemachineTransposer transposer;
    private float currentRotationX;
    private float currentRotationY;
    private Vector3 initialOffset;

    private void Awake()
    {
        vcam = GetComponent<CinemachineVirtualCamera>();
        transposer = vcam.GetCinemachineComponent<CinemachineTransposer>();
        initialOffset = transposer.m_FollowOffset;

        // Inicializa com a rotação atual
        currentRotationX = transform.eulerAngles.y;
        currentRotationY = transform.eulerAngles.x;
    }

    private void Update()
    {
        if (Input.GetMouseButton(1)) // Botão direito pressionado
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            currentRotationX += Input.GetAxis("Mouse X") * rotationSpeed;
            currentRotationY -= Input.GetAxis("Mouse Y") * rotationSpeed;
            currentRotationY = Mathf.Clamp(currentRotationY, minVerticalAngle, maxVerticalAngle);

            // Aplica rotação
            Quaternion rotation = Quaternion.Euler(currentRotationY, currentRotationX, 0);

            // Atualiza o offset baseado na rotação
            transposer.m_FollowOffset = rotation * initialOffset;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}