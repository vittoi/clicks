using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    public float positionOffSet;//Para evitar boneco preso
    [SerializeField] private KeyCode toggleCameraKey = KeyCode.Y;
    [SerializeField] private float edgeSize = 20f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Opcional: persistir entre cenas
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameManager.Instance.ToggleSystemPause();

        }

        if (!GameManager.Instance.isPaused())
        {
            CamerasInputs();

            //Player
            if (Input.GetKeyDown(KeyCode.Space)) {
                EventManager.TriggerJump();
            }
            if (Input.GetKeyDown(KeyCode.LeftShift)) {
                EventManager.TriggerDash();
            }
            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                EventManager.TriggerRun();
            }
            if (Input.GetMouseButtonDown(0))
            {
                DebugRaycastHit();
                if (EventSystem.current.IsPointerOverGameObject())
                    return;

                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                bool isHited = Physics.Raycast(ray, out hit, 100f);

                if (isHited)
                {
                    GameObject hitedObj = hit.collider.gameObject;
                    int chaoCidLayer = LayerMask.NameToLayer("ChaoCidade");
                    int chaoExpLayer = LayerMask.NameToLayer("ChaoExpedicao");
                    int coletaLayer = LayerMask.NameToLayer("Coleta");
                    int deathLayer = LayerMask.NameToLayer("OutLimit");

                    // Prioridade 1: Clicaveis
                    // Tenta pegar componente IClickable
                    IClickable clickable = hit.collider.GetComponent<IClickable>();

                    if (clickable != null)
                    {
                        clickable.OnClick();
                        if (clickable.ConsumeClick)
                            return; // Não move o personagem
                    }

                    // Prioridade 2: Chao (só executa se não clicou em nenhum clickable)
                    if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, 5.0f, NavMesh.AllAreas))
                    {
                        // Compara usando os índices dos layers diretamente
                        if (hitedObj.layer == chaoCidLayer && CityManager.Instance.onCity)
                        {
                            //EventManager.TriggerMoveToClick(navHit.position, true);
                        }
                        else if (hitedObj.layer == chaoExpLayer && (!CityManager.Instance.onCity || BuildingManager.Instance.isGateOpen()))
                        {
                            EventManager.TriggerMoveToClick(navHit.position, true);
                        }
                        else if (hitedObj.layer == coletaLayer && (!CityManager.Instance.onCity || BuildingManager.Instance.isGateOpen()))
                        {
                            ResourceType type = hitedObj.GetComponent<ResourceArea>().resourceType;
                            EventManager.TriggerGatherResouce(type, navHit.position);
                        }
                    }
                    else
                    {
                        Debug.LogWarning("Nenhuma área navegável próxima!");
                    }
                    
                }
            }
            
        }
    }

    private Vector3 KeyboardInput() { 
        return new Vector3(
                Input.GetAxis("Horizontal"),
                Input.GetAxis("Vertical"),
                0
            );
    }
    void DebugRaycastHit()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Raycast SEM filtro de layer para debug
        if (Physics.Raycast(ray, out hit, 100f))
        {
            GameObject hitObj = hit.collider.gameObject;
            string layerName = LayerMask.LayerToName(hitObj.layer);

            // Debug no console também
            Debug.Log($"Clique detectado em: {hitObj.name} | Layer: {layerName} (Index: {hitObj.layer}) | Posição: {hit.point}");

            // Desenha uma linha vermelha do clique até a câmera
            Debug.DrawLine(ray.origin, hit.point, Color.red, 2f);
        }
        else
        {
            Debug.Log("Não atingiu nada!");

            // Desenha linha amarela até onde foi o raycast
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.blue, 2f);
        }
    }

    public Ray HandleMouseDirectionMovement()
    {
        return Camera.main.ScreenPointToRay(Input.mousePosition); 
    }

    private Vector3 EdgeScreenInput()
    {
        Vector3 movement = Vector3.zero;
        Vector3 mousePosition = Input.mousePosition;

        // Verifica se o mouse está nas bordas da tela
        if (mousePosition.x <= edgeSize)
        {
            movement.x -= 1f; // Esquerda
        }
        else if (mousePosition.x >= Screen.width - edgeSize)
        {
            movement.x += 1f; // Direita
        }

        if (mousePosition.y <= edgeSize)
        {
            movement.y -= 1f; // Baixo
        }
        else if (mousePosition.y >= Screen.height - edgeSize)
        {
            movement.y += 1f; // Cima
        }

        return movement;
    }
    private void CamerasInputs()
    {
        Vector3 inputDirection = EdgeScreenInput().Equals(Vector3.zero) ? KeyboardInput() : EdgeScreenInput();

        if (inputDirection != Vector3.zero)
        {
            EventManager.TriggerCameraMoviment(inputDirection);
        }
        //Camera
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollInput != 0)
        {
            // Dispara o evento com o valor do scroll (já multiplicado pela velocidade)
            EventManager.TriggerCameraZoom(scrollInput);
        }

        if (Input.GetKeyDown(toggleCameraKey))
        {
            EventManager.TriggerToogleCam();
        }
    }
}
