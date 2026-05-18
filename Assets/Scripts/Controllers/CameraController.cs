using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private Vector3 offset = new Vector3(0, 10, -10);
    [SerializeField] private float normalSpeed = 5f;
    [SerializeField] private float boostedSpeed = 10f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 20f;
    [SerializeField] private float smoothTime = 0.3f;

    private Camera cam;
    private Vector3 velocity = Vector3.zero;
    private bool isFollowingPlayer = true;
    private float currentZoom;
    private float targetZoom;

    

    [Header("Toggle Settings")]
    
    [SerializeField] private float toggleSmoothTime = 0.5f;
    [SerializeField] private float lockedZoom = 5f;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }

        // Configuração inicial da câmera ortográfica
        currentZoom = cam.orthographicSize;
        targetZoom = currentZoom;

        // Posiciona a câmera com o offset inicial
        if (playerTarget != null)
        {
            transform.position = playerTarget.position + offset;
        }

        EventManager.OnCameraZoom += HandleZoom;
        EventManager.OnToggleCamera += ToggleCameraFollow;
        EventManager.OnHandleMoviment += HandleMovement;
    }

    private void OnDestroy()
    {
        EventManager.OnCameraZoom -= HandleZoom;
        EventManager.OnToggleCamera -= ToggleCameraFollow;
        EventManager.OnHandleMoviment -= HandleMovement;
    }

    private void Update()
    {
        if (isFollowingPlayer && playerTarget != null)
        {
            FollowPlayer();
        }
    }


    private void HandleZoom(float scrollInput)
    {
        targetZoom -= scrollInput * zoomSpeed;
        targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);

        // Suaviza o zoom
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * zoomSpeed);
    }
    
    private void HandleMovement(Vector3 direction)
    {
        if (!isFollowingPlayer)
        {
            FreeMoviment(direction);

        }
        
    }
    private void FreeMoviment(Vector3 direction)
    {
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? boostedSpeed : normalSpeed;
        // Converte a entrada para a direção correta considerando a rotação isométrica
        // Usamos transform.right para o movimento horizontal (X) e transform.forward para o movimento vertical (Z)
        // Note: transform.forward em uma câmara isométrica tem componentes X e Z.
        Vector3 moveDirection = transform.right * direction.x + transform.forward * direction.y;
        moveDirection.y = 0; // Ignora qualquer componente Y para manter a altura fixa
        moveDirection.Normalize();
        if (direction.y != 0)
        {
            moveDirection *= 2;
        }

        // Calcula a nova posição apenas em X e Z
        Vector3 targetPosition = transform.position + moveDirection * currentSpeed * Time.deltaTime;

        // Mantém a altura Y atual (não altera o Y)
        targetPosition.y = transform.position.y;

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
        
    }

    private void FollowPlayer()
    {
        if (playerTarget == null) return;

        Vector3 targetPosition = playerTarget.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }

    public void ToggleCameraFollow()
    {
        isFollowingPlayer = !isFollowingPlayer;

        if (isFollowingPlayer)
        {
            StartCoroutine(SmoothToggleTransition());
        }
    }

    private IEnumerator SmoothToggleTransition()
    {
        float elapsedTime = 0f;
        Vector3 startPosition = transform.position;

        while (elapsedTime < toggleSmoothTime && isFollowingPlayer && playerTarget != null)
        {
            targetZoom = lockedZoom;
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / toggleSmoothTime;

            Vector3 targetPosition = playerTarget.position + offset;
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);

            yield return null;
        }
        
    }

    // Métodos públicos para controle externo
    public void SetFollowPlayer(bool shouldFollow)
    {
        isFollowingPlayer = shouldFollow;
    }

    public void SetPlayerTarget(Transform newTarget)
    {
        playerTarget = newTarget;
    }

    public void SetOffset(Vector3 newOffset)
    {
        offset = newOffset;
    }

    public bool IsFollowingPlayer()
    {
        return isFollowingPlayer;
    }

}