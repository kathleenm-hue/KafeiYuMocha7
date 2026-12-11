
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerCafeInteraction : MonoBehaviour
{
    public static DrinkPreparation SharedPreparation { get; private set; }

    [Header("Câmera")]
    public Camera playerCamera;

    [Header("Interface")]
    public Image progressCircle;

    [Header("Entrega")]
    public DrinkDelivery drinkDelivery;

    [Header("Sistema de preparo")]
    public DrinkPreparation drinkPreparation;

    [Header("Configuração")]
    public float interactionDistance = 3f;
    public float interactionDuration = 2f;

    [Header("Progresso")]
    [Range(0f, 1f)]
    public float interactionProgress = 0f;

    private CafeInteractable currentInteractable;
    private NPC currentNpc;
    private NPCClient currentClient;
    private NPCClient activeClient;
    private DessertInteractable currentDessert;
    private Coroutine interactionCoroutine;
    private InteractableOutline currentOutline;

    [Header("Destaque de objetos")]
    public bool enableOutline = true;
    public float outlineDetectionDistance = 3f;

    private bool InputHeld =>
        Input.GetKey(KeyCode.E) || Input.GetMouseButton(0);

    void Awake()
    {
        if (SceneManager.GetActiveScene().name != "Cafeteria_Working_20261126")
        {
            enabled = false;
            SharedPreparation = null;
            return;
        }

        if (drinkPreparation == null)
            drinkPreparation = GetComponent<DrinkPreparation>();

        if (drinkDelivery == null)
            drinkDelivery = GetComponent<DrinkDelivery>();

        SharedPreparation = drinkPreparation;

        InteracaoJogador legado = GetComponent<InteracaoJogador>();

        if (legado != null)
            legado.enabled = false;
    }

    void Start()
    {
        if (drinkDelivery != null && drinkPreparation != null)
            drinkDelivery.preparation = drinkPreparation;

        if (drinkPreparation == null)
            Debug.LogError("DrinkPreparation não encontrado no Player!");

        if (drinkDelivery == null)
            Debug.LogError("DrinkDelivery não encontrado no Player!");

        if (progressCircle != null)
        {
            progressCircle.type = Image.Type.Filled;
            progressCircle.fillMethod = Image.FillMethod.Radial360;
            progressCircle.fillAmount = 0f;
            progressCircle.gameObject.SetActive(false);
        }
    }

    void Update()
    {

 
    
            DetectInteractableOutline();

            if (ExpedienteState.Bloqueado)
            {
                CancelInteraction();

                if (currentOutline != null)
                {
                    currentOutline.HideOutline();
                    currentOutline = null;
                }

                return;
            }


            if (ExpedienteState.Bloqueado)
        {
            CancelInteraction();
            return;
        }
       

        if (activeClient == null || activeClient.PedidoFinalizado)
        {
            activeClient = null;
        }

        if (Input.GetKeyDown(KeyCode.E))
            StartInteraction();

        if (Input.GetMouseButtonDown(0) &&
            interactionCoroutine == null)
        {
            StartInteraction();
        }

        if (Input.GetMouseButtonUp(0))
            CancelInteraction();
    }

    void StartInteraction()
    {
        if (playerCamera == null)
        {
            Debug.LogError("Câmera não configurada!");
            return;
        }

        if (interactionCoroutine != null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (!Physics.Raycast(
    ray,
    out RaycastHit hit,
    interactionDistance,
    Physics.DefaultRaycastLayers,
    QueryTriggerInteraction.Collide))
        {
            Debug.Log("Não encontrou nenhum objeto.");
            return;
        }

        Debug.Log("Objeto atingido: " + hit.collider.name);

        // =====================================
        // INTERAÇÃO COM O GATO
        // =====================================

        CatInteraction cat =
            hit.collider.GetComponentInParent<CatInteraction>();

        if (cat != null)
        {
            cat.Interact();
            return;
        }

        // =====================================
        // INTERAÇÃO COM NPC
        // =====================================

        NPC npc = hit.collider.GetComponentInParent<NPC>();

        if (npc != null)
        {
            currentNpc = npc;
            interactionCoroutine = StartCoroutine(HoldInteraction());
            return;
        }

        // =====================================
        // INTERAÇÃO COM CLIENTE
        // =====================================

        NPCClient client = hit.collider.GetComponentInParent<NPCClient>();

        if (client != null)
        {
            if (activeClient != null && activeClient != client)
            {
                Debug.Log("Termine o pedido do cliente atual primeiro!");
                return;
            }

            if (!client.orderTaken)
            {
                bool iniciouPedido = client.InteragirPlayer(drinkPreparation);

                if (iniciouPedido)
                    activeClient = client;

                return;
            }

            if (activeClient == null)
                activeClient = client;

            if (!client.OrderTimerStarted)
            {
                client.DismissOrderDialogue();
                return;
            }

            if (activeClient != client)
                return;

            currentClient = client;
            interactionCoroutine = StartCoroutine(HoldInteraction());
            return;
        }

        // =====================================
        // INTERAÇÃO COM SOBREMESA
        // =====================================

        DessertInteractable dessert =
            hit.collider.GetComponentInParent<DessertInteractable>();

        if (dessert != null)
        {
            currentDessert = dessert;
            interactionCoroutine = StartCoroutine(HoldInteraction());
            return;
        }

        // =====================================
        // INTERAÇÃO COM OBJETOS DA CAFETERIA
        // =====================================

        CafeInteractable interactable =
            hit.collider.GetComponentInParent<CafeInteractable>();

        if (interactable == null)
            return;

        currentInteractable = interactable;
        interactionCoroutine = StartCoroutine(HoldInteraction());
    }

    IEnumerator HoldInteraction()
    {
        float elapsedTime = 0f;
        interactionProgress = 0f;

        if (progressCircle != null)
        {
            progressCircle.gameObject.SetActive(true);
            progressCircle.fillAmount = 0f;
        }

        while (elapsedTime < interactionDuration)
        {
            if (!InputHeld || !IsStillLookingAtTarget())
            {
                LimparAlvo();
                HideProgress();

                Debug.Log("Interação cancelada!");
                yield break;
            }

            elapsedTime += Time.deltaTime;

            interactionProgress = Mathf.Clamp01(
                elapsedTime / interactionDuration
            );

            if (progressCircle != null)
                progressCircle.fillAmount = interactionProgress;

            yield return null;
        }

        CafeInteractable interactable = currentInteractable;
        NPC npc = currentNpc;
        NPCClient client = currentClient;
        DessertInteractable dessert = currentDessert;

        LimparAlvo();
        HideProgress();

        if (npc != null)
        {
            if (drinkDelivery != null)
                drinkDelivery.DeliverTo(npc);
        }
        else if (client != null)
        {
            if (client == activeClient)
                EntregarProdutoAoCliente(client);
        }
        else if (dessert != null)
        {
            dessert.Interact();
        }
        else if (interactable != null)
        {
            if (drinkPreparation == null)
            {
                Debug.LogError("DrinkPreparation não encontrado!");
                yield break;
            }

            interactable.preparation = drinkPreparation;
            interactable.Interact();
        }
    }

    void EntregarProdutoAoCliente(NPCClient client)
    {
        if (client == null || client != activeClient)
            return;

        if (!client.OrderTimerStarted)
        {
            Debug.LogWarning("Feche o diálogo antes de entregar produtos!");
            return;
        }

        DessertInteractable sobremesa =
            DessertInteractable.HeldDessert;

        if (sobremesa != null)
        {
            bool recebeu = client.ReceiveDessert(sobremesa);

            if (recebeu)
                Debug.Log("Tentativa de entrega da sobremesa concluída.");
            else
                Debug.Log("O NPC não recebeu a sobremesa.");

            return;
        }

        if (drinkPreparation != null &&
            drinkPreparation.IsReady &&
            drinkDelivery != null)
        {
            drinkDelivery.preparation = drinkPreparation;

            bool recebeu = drinkDelivery.DeliverTo(client);

            if (recebeu)
                Debug.Log("Tentativa de entrega da bebida concluída.");

            return;
        }

        Debug.LogWarning(
            "Você precisa pegar uma sobremesa ou preparar uma bebida!"
        );
    }

    void LimparAlvo()
    {
        interactionCoroutine = null;
        currentInteractable = null;
        currentNpc = null;
        currentClient = null;
        currentDessert = null;
    }

    void OnGUI()
    {
        if (ExpedienteState.Bloqueado || playerCamera == null)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Max(16, Screen.height / 45),
            fontStyle = FontStyle.Bold
        };

        style.normal.textColor = Color.white;

        if (Physics.Raycast(
            playerCamera.transform.position,
            playerCamera.transform.forward,
            out RaycastHit hit,
            interactionDistance))
        {
            if (hit.collider.GetComponentInParent<NPCClient>() != null ||
                hit.collider.GetComponentInParent<CafeInteractable>() != null ||
                hit.collider.GetComponentInParent<DessertInteractable>() != null ||
                hit.collider.GetComponentInParent<CatInteraction>() != null)
            {
                GUI.Label(
                    new Rect(
                        Screen.width * 0.3f,
                        Screen.height * 0.82f,
                        Screen.width * 0.4f,
                        36f
                    ),
                    "Aperte E para interagir",
                    style
                );
            }
        }

        if (drinkPreparation != null &&
            drinkPreparation.currentRecipe != null)
        {
            GUIStyle recipeStyle = new GUIStyle(style)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = Mathf.Max(13, Screen.height / 65)
            };

            string receita =
                "RECEITA: " +
                drinkPreparation.currentRecipe.drinkName + "\n";

            for (int i = 0;
                i < drinkPreparation.currentRecipe.steps.Length;
                i++)
            {
                DrinkStep step =
                    drinkPreparation.currentRecipe.steps[i];

                string marcador =
                    i < drinkPreparation.currentStep ? "✓" :
                    i == drinkPreparation.currentStep ? ">" : "-";

                receita += marcador + " " + step.action;

                if (step.action == DrinkAction.Add)
                    receita += ": " + step.ingredientName;

                receita += "\n";
            }

            GUI.Label(
                new Rect(24f, Screen.height - 190f, 360f, 170f),
                receita,
                recipeStyle
            );
        }
    }

    bool IsStillLookingAtTarget()
    {
        if (playerCamera == null)
            return false;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            return false;

        if (currentNpc != null)
        {
            return hit.collider.GetComponentInParent<NPC>() == currentNpc;
        }

        if (currentClient != null)
        {
            return hit.collider.GetComponentInParent<NPCClient>() == currentClient;
        }

        if (currentDessert != null)
        {
            return hit.collider.GetComponentInParent<DessertInteractable>() == currentDessert;
        }

        return hit.collider.GetComponentInParent<CafeInteractable>() ==
               currentInteractable;
    }

    void CancelInteraction()
    {
        if (interactionCoroutine == null)
            return;

        StopCoroutine(interactionCoroutine);

        LimparAlvo();
        HideProgress();

        Debug.Log("Interação cancelada!");
    }

    void HideProgress()
    {
        interactionProgress = 0f;

        if (progressCircle != null)
        {
            progressCircle.fillAmount = 0f;
            progressCircle.gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        if (SharedPreparation == drinkPreparation)
            SharedPreparation = null;
    }


    void DetectInteractableOutline()
    {
        if (!enableOutline || playerCamera == null)
            return;

        InteractableOutline detectedOutline = null;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            outlineDetectionDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide))
        {
            bool isInteractable =
                hit.collider.GetComponentInParent<NPC>() != null ||
                hit.collider.GetComponentInParent<NPCClient>() != null ||
                hit.collider.GetComponentInParent<CatInteraction>() != null ||
                hit.collider.GetComponentInParent<DessertInteractable>() != null ||
                hit.collider.GetComponentInParent<CafeInteractable>() != null;

            if (isInteractable)
            {
                detectedOutline =
                    hit.collider.GetComponentInParent<InteractableOutline>();
            }
        }

        if (detectedOutline == currentOutline)
            return;

        if (currentOutline != null)
            currentOutline.HideOutline();

        currentOutline = detectedOutline;

        if (currentOutline != null)
            currentOutline.ShowOutline();
    }

}
