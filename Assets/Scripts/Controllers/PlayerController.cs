using System;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class PlayerController : CharacterControllerBase
{
    
    [SerializeField] private GameObject _destinationProjector;
    [SerializeField] private GameObject lines;

    [Header("Configura��es")]
    public float normalJumpForce = 5f;
    public float gravity = -4f;
    public float floatDuration = 0.5f;
    public float speed = 8f;
    public float runSpeed = 12f;
    public float rotationSpeed = 10f;
    public float minMoveRadius = 1f;

    [Header("Dash Settings")]
    public float dashForce = 15f;
    public float dashDuration = 0.3f;
    public float dashDecay = 5f;  // Taxa de desaceleração

    [Header("Smooth Jump")]
    public float startY = -1f;   // Tempo para atingir o pico
    public float jumpHeight = 4.5f;     // Altura máxima do pulo

    private bool isJumping;
    private bool isRunning = false;
    private Vector3 dashImpulse = Vector3.zero;
    private float dashRemaining = 0f;

    private CharacterController controller;
    private bool isMoving = false;
    private bool isFloating = false;
    private bool isDashing = false;
    private float verticalVelocity;

    private void Awake()
    {
        
        GameManager.Instance.setPlayer(this.gameObject);
        controller = GetComponent<CharacterController>();
    }

    private void isComingOutOfCity() {
        float zPos = this.gameObject.transform.position.z;
        if (!ExpeditionManager.Instance.getOnExpedition()) {
            CityManager.Instance.onCity = false;
            ExpeditionManager.Instance.StartExpedition();
        }
    }
    private void Update()
    {
        //isComingOutOfCity();
        Vector3 dir = calculateDir(InputManager.Instance.HandleMouseDirectionMovement());
        if (!dir.Equals(Vector3.zero))
        {
            isMoving = true;
            ApplyMovement(dir);
            DrawMovementFeedback(dir);
        }
        else
        {
            isMoving = false;
        }
    }

    private Vector3 calculateDir(Ray ray)
    {
        Vector3 moveDirection = Vector3.zero;
        Plane groundPlane = new Plane(Vector3.up, transform.position);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 mousePoint = ray.GetPoint(distance);
            Vector3 direction = (mousePoint - transform.position);
            direction.y = 0;

            float distanceToMouse = direction.magnitude;

            if (distanceToMouse > minMoveRadius)
            {
                // Normaliza a direção
                moveDirection = direction.normalized;
            }

        }
        return moveDirection;
    }

    void Start()
    {
        //Cadastrando Eventos
        EventManager.OnMoveToClick += StartMoveToClickProcess;
        EventManager.OnToolSelected += StartGetToolProcess;
        EventManager.OnGatherResource += StartGatheringResourceProcess;
        EventManager.OnPortal += ReturnWithPortal;
        EventManager.OnJump += Jump;
        EventManager.OnDash += Dash;
        EventManager.OnRun += EndRun;

        actionQueue = new ActionQueue(true);
        agent = GetComponent<NavMeshAgent>();
        ActionQueueManager.Instance.setPlayerQueue(actionQueue);
        this.id = "player";

        PathVisualizer.Instance.setLine(lines.transform);
        PathVisualizer.Instance.setAgent(agent);

    }

    void ApplyMovement(Vector3 dir)
    {
        handleVerticalForce();
        // Rotação (opcional, pode manter só no chão)
        if (dir != Vector3.zero && !isFloating)
        {
            Quaternion targetRotation = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        HandleDashAndRun(dir);
        // Movimento completo (horizontal + vertical)
        Vector3 currentSpeed = isRunning ? dir * runSpeed : dir * speed;
         
        Vector3 movement = (currentSpeed  + dashImpulse)+ Vector3.up * verticalVelocity;
        controller.Move(movement * Time.deltaTime);
    }

    private void handleVerticalForce()
    {
        // Ground check
        isFloating = !controller.isGrounded;

        // Gravidade
        if (!isJumping && !isFloating && verticalVelocity < 0)
        {
            verticalVelocity = gravity;
        }
        else if (isFloating && !isJumping)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        if (isJumping)
        {
            HandleSmoothJump();
        }
    }

    private void HandleDashAndRun(Vector3 dir)
    {
        if (dashRemaining >= dashDuration)
        {
            Vector3 dashDir = dir != Vector3.zero ? dir.normalized : transform.forward;
            dashImpulse = dashDir * dashForce;
        }
        if (dashRemaining > 0)
        {
            dashRemaining -= Time.deltaTime;
            dashImpulse = Vector3.Lerp(dashImpulse, Vector3.zero, dashDecay * Time.deltaTime);
            return;
        }
        else if (dashRemaining <= 0 && !isRunning && isDashing) { 
            isRunning = true;
            isDashing = false;
        }
        dashImpulse = Vector3.zero;
    }

    public void setPlayerInv(Inventory inv)
    {
        this.inv = inv;
    }

    void OnGUI()
    {
        GUILayout.Label($"A��es na fila: {actionQueue.getQueue().Count}");
    }


    private void OnDestroy()
    {
        EventManager.OnMoveToClick -= StartMoveToClickProcess;
        EventManager.OnToolSelected -= StartGetToolProcess;
        EventManager.OnGatherResource -= StartGatheringResourceProcess;
        EventManager.OnPortal -= ReturnWithPortal;
        EventManager.OnJump -= Jump;
        EventManager.OnDash -= Dash;
        EventManager.OnRun -= EndRun;

    }

    private void startProcess(Vector3 position) {
        if (!IsPathValid(position))
        {
            pathError();
            return;
        }
        actionQueue.Interrupt();
    }

    public void StartGatheringResourceProcess(ResourceType resource, Vector3 position) {
        startProcess(position);

        Process gatheringResourceProcess = new Process($"Gather {resource}", () => {
            Debug.Log($"Processo de coleta de {resource} completo!");
        });

        // Vari�veis compartilhadas entre suba��es
        int amountToCollect = 0;
        bool infiniteCollection = false;

        // Pr� Process: Definir quantidade a coletar (UI/input do jogador)
        UIManager.Instance.ShowQuantitySelection(
            maxValue: inv.GetRemainingCapacity(resource),
            onConfirm: (selectedAmount) =>
            {
                if (selectedAmount == -1)
                {
                    actionQueue.ResetInterruption();
                    infiniteCollection = true;
                    Debug.Log("Modo de coleta cont�nua ativado");
                }
                else
                {
                    amountToCollect = Mathf.Min(
                        selectedAmount,
                        inv.GetRemainingCapacity(resource)
                    );
                    Debug.Log($"Coletando {amountToCollect} unidades de {resource}");
                }
            },
            onCancel: () => {
                Debug.Log("Coleta cancelada pelo jogador");
                actionQueue.CancelProcess($"Gather {resource}");
            }
        );

        // Sub-a��o 1: Movimento at� o ResourceArea
        gatheringResourceProcess.AddSubAction(() => {
            MoveToDestination(
                position,
                onArrival: () => {
                    HideProjector();
                    Debug.Log("Chegou na �rea de recurso!");
                    actionQueue.SubActionCompleted();
                }
            );
        });

        // Sub-a��o 2: Executar a coleta
        gatheringResourceProcess.AddSubAction(() => {
            if (currentTool != null && currentTool.resourceType == resource)
            {

                if (infiniteCollection)
                {
                    // Modo cont�nuo (como no sistema antigo)
                    StartCoroutine(CollectResourceContinuously(resource, null));
                    actionQueue.SubActionCompleted();
                }
                else
                {
                    // Modo com quantidade definida
                    StartCoroutine(CollectSpecificAmount(resource, amountToCollect, () => {
                        actionQueue.SubActionCompleted();
                    }));
                }
            }
            else
            {
                Debug.Log($"Sem a ferramenta necess�ria!");
                actionQueue.CancelProcess($"Gather {resource}");
            }
        });

        actionQueue.EnqueueProcess(gatheringResourceProcess);
    }


    public void ReturnWithPortal(Portal portal) {
        startProcess(portal.transform.position);

        Process returnWithPortal = new Process($"Portal way", () => {
            Debug.Log("Processo Portal way completo!");
        });

        // Sub-a��o 1: Movimento at� o Ferramenta
        returnWithPortal.AddSubAction(() => {
            MoveToDestination(
                portal.transform.position,
                onArrival: () => {
                    actionQueue.SubActionCompleted(); // Avan�a para a pr�xima sub-a��o
                    UIManager.Instance.showPortalOptionsUI();
                }
            );

        });

        actionQueue.EnqueueProcess(returnWithPortal);
    }
    public void StartGetToolProcess(ToolData tool, GameObject toolBase)
    {
        startProcess(toolBase.transform.position);
        Process getToolProcess = new Process($"Get {tool.toolID}", () => {
            Debug.Log("Processo GetTool completo!");
        });

        // Sub-a��o 1: Movimento at� o Ferramenta
        getToolProcess.AddSubAction(() => {
            MoveToDestination(
                toolBase.transform.position,
                onArrival: () => actionQueue.SubActionCompleted() // Avan�a para a pr�xima sub-a��o
            );
        });

        // Sub-a��o 2: Coletar o Ferramenta
        getToolProcess.AddSubAction(() => {
            pickupOrReturnTool(tool, toolBase);
            actionQueue.SubActionCompleted(); // Finaliza o processo
        });

        actionQueue.EnqueueProcess(getToolProcess);
    }

    public void StartMoveToClickProcess(Vector3 destination, bool stoppable, System.Action arrival = null)
    {
        startProcess(destination);

        Process moveProcess = new Process("MoveToClick", stoppable: stoppable);

        moveProcess.AddSubAction(() =>
        {
            UpdateDestinationMarker(destination);
            actionQueue.SubActionCompleted();
        });

        moveProcess.AddSubAction(() => {
            MoveToDestination(
                destination,
                onArrival: () => {
                    if (arrival != null) {
                        arrival.Invoke();
                    }
                    Debug.Log("Chegou no destino!");
                    actionQueue.SubActionCompleted();
                }
            );

        });

        actionQueue.EnqueueProcess(moveProcess);
    }

    private void pickupOrReturnTool(ToolData tool, GameObject toolBase) {

        if (currentTool == null)
        {
            currentTool = tool;
            trocaMaterial(toolBase);//TODO tirar, � so para ter um feedback visual
            Debug.Log($"{toolBase.name} equipado! Posi��o: {toolBase.transform.position}");
        }
        else if (tool.toolID == currentTool.toolID)//Devolve Ferramenta
        {

            trocaMaterial(toolBase);//TODO tirar, � so para ter um feedback visual
            currentTool = null;
            Debug.Log($"{tool.name} devolvido! Posi��o: {toolBase.transform.position}");
        }
        else {
            Debug.Log($"Voc� deve deixar o {currentTool.toolID} na base dele");
        }

    }

    private void trocaMaterial(GameObject toolBase) {
        Material troca = GetComponent<Renderer>().material;
        GetComponent<Renderer>().material = toolBase.GetComponent<Renderer>().material;
        toolBase.GetComponent<Renderer>().material = troca;
    }
    void Jump()
    {
        if (IsGrounded())
        {
            isJumping = true;
            verticalVelocity = 0;
            startY = transform.position.y;
            EndRun();
        }
    }

    void HandleSmoothJump()
    {
        if (transform.position.y - startY >= jumpHeight * 0.7f)
        {
            verticalVelocity -= normalJumpForce;
            var pos = transform.position;
            pos.y = startY + jumpHeight;
            transform.position = pos;
            // Fim do pulo, começa a cair
            isJumping = false;
            isFloating = true;
            verticalVelocity = 0;
            Debug.Log(transform.position.y);
            return;
        }
        else
        {
            verticalVelocity += normalJumpForce;
        }
    }

    void EndRun() {
        isRunning = false;
        isDashing = false;
    }

    void Dash() {
        if (dashRemaining <= 0 && !isJumping)
        {
            dashRemaining = dashDuration;
            isDashing = true;
        }
    }
    bool IsGrounded()
    {
        return controller.isGrounded;
    }

    void UpdateDestinationMarker(Vector3 position)
    {
        _destinationProjector.transform.position = position;
        _destinationProjector.SetActive(true);
    }

    void HideProjector() => _destinationProjector.SetActive(false);

    void DrawMovementFeedback(Vector3 direction)
    {
        Vector3 center = transform.position;

        if (direction == Vector3.zero)
        {
            // Círculo estático (raio mínimo)
            DrawCircle(center, minMoveRadius, Color.white);
        }
        else
        {
            // Semicírculo na direção do movimento
            Vector3 forwardDir = direction.normalized;
            Vector3 rightDir = Quaternion.Euler(0, 90, 0) * forwardDir;

            // Desenha semicírculo (180° na frente)
            DrawSemiCircle(center, forwardDir, rightDir, minMoveRadius, Color.green);

            // Desenha reta no meio indicando direção
            Debug.DrawLine(center, center + forwardDir * minMoveRadius, Color.yellow);
        }
    }

    void DrawCircle(Vector3 center, float radius, Color color)
    {
        int segments = 36;
        float angle = 0;
        Vector3 lastPoint = center + Quaternion.Euler(0, 0, 0) * Vector3.right * radius;

        for (int i = 1; i <= segments; i++)
        {
            angle = i * 360f / segments;
            Vector3 newPoint = center + Quaternion.Euler(0, angle, 0) * Vector3.right * radius;
            Debug.DrawLine(lastPoint, newPoint, color);
            lastPoint = newPoint;
        }
    }

    void DrawSemiCircle(Vector3 center, Vector3 forward, Vector3 right, float radius, Color color)
    {
        int segments = 9; // Metade de 36
        float startAngle = -90;

        Vector3 lastPoint = center + Quaternion.LookRotation(forward, right) * Quaternion.Euler(0, startAngle, 0) * Vector3.right * radius;

        for (int i = 1; i <= segments; i++)
        {
            float angle = startAngle + i * 180f / segments;
            Vector3 newPoint = center + Quaternion.LookRotation(forward, right) * Quaternion.Euler(0, angle, 0) * Vector3.right * radius;
            Debug.DrawLine(lastPoint, newPoint, color);
            lastPoint = newPoint;
        }
    }

}
