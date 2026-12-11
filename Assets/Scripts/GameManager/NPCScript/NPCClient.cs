
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class NPCClient : MonoBehaviour
{
    public enum ProductType
    {
        Drink,
        Dessert
    }

    [System.Serializable]
    public class OrderItem
    {
        public ProductType type;
        public DrinkRecipe drink;
        public DessertData dessert;
        public bool delivered;
    }

    [Header("Configuração dos pedidos")]
    public CafeOrderSettings orderSettings;

    [Header("Pedido atual")]
    public List<OrderItem> currentOrder = new List<OrderItem>();

    [Header("Sistema de preparo")]
    public DrinkPreparation preparation;

    [Header("Diálogo")]
    public TMP_Text dialogueText;
    public GameObject dialoguePanel;

    [Header("Movimento")]
    public NavMeshAgent agent;
    public Transform counterPoint;
    public bool goToCounterOnStart = true;
    public Transform exitPoint;
    public bool leaveAfterDelivery = true;

    [Header("Estado")]
    public bool orderTaken = false;
    public bool hasReceivedDrink = false;
    public bool hasReceivedDessert = false;
    public bool lastDrinkWasCorrect = false;
    public bool lastDessertWasCorrect = false;

    private bool isLeaving;
    private bool hasReachedCounter;
    private bool penalizedForExpiredOrder;
    private bool countedForCleaning;
    private bool orderFailed;
    private bool orderTimerStarted;

    private float orderDeadline;

    public bool IsLeaving => isLeaving;
    public bool OrderTimerStarted => orderTimerStarted;

    public bool PedidoFinalizado =>
        PedidoCompleto || isLeaving || orderFailed;

    private bool PedidoCompleto
    {
        get
        {
            if (currentOrder.Count == 0)
                return false;

            foreach (OrderItem item in currentOrder)
            {
                if (!item.delivered)
                    return false;
            }

            return true;
        }
    }

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (preparation == null)
            preparation = PlayerCafeInteraction.SharedPreparation;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (goToCounterOnStart)
            GoToCounter();
    }

    void Update()
    {
        if (ExpedienteState.Bloqueado)
        {
            if (agent != null)
                agent.isStopped = true;

            return;
        }

        if (orderTaken &&
            orderTimerStarted &&
            !PedidoCompleto &&
            !orderFailed &&
            !penalizedForExpiredOrder &&
            !isLeaving &&
            Time.time >= orderDeadline)
        {
            penalizedForExpiredOrder = true;

            AplicarEstresse(25f);
            RegistrarCicloDoCliente();
            StartLeaving();

            Debug.Log(" Pedido expirou!");
            return;
        }

        CheckCounterArrival();
        CheckExit();
    }

    void GoToCounter()
    {
        if (agent == null || counterPoint == null)
        {
            Debug.LogError("NPC: Configure Agent e Counter Point!");
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("NPC: Não está sobre a NavMesh!");
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(counterPoint.position);
    }

    void CheckCounterArrival()
    {
        if (hasReachedCounter || isLeaving ||
            agent == null || counterPoint == null)
            return;

        if (agent.pathPending)
            return;

        float distance = Vector3.Distance(
            transform.position,
            counterPoint.position
        );

        if (!agent.hasPath &&
            distance > agent.stoppingDistance + 0.35f)
            return;

        if ((agent.hasPath &&
             agent.remainingDistance <= agent.stoppingDistance + 0.2f) ||
            distance <= agent.stoppingDistance + 0.35f)
        {
            hasReachedCounter = true;
            agent.isStopped = true;

            Debug.Log(" Cliente chegou ao balcão.");
        }
    }

    public void Interact()
    {
        if (!orderTaken && !isLeaving)
            InteragirPlayer();
    }

    public bool InteragirPlayer()
    {
        return InteragirPlayer(
            PlayerCafeInteraction.SharedPreparation
        );
    }

    public bool InteragirPlayer(DrinkPreparation playerPreparation)
    {
        if (orderTaken || isLeaving)
            return false;

        if (!hasReachedCounter)
            return false;

        if (orderSettings == null)
        {
            Debug.LogError("NPC: Order Settings não configurado!");
            return false;
        }

        if (!GerarPedidoAleatorio())
            return false;

        bool precisaBebida = false;

        foreach (OrderItem item in currentOrder)
        {
            if (item.type == ProductType.Drink)
                precisaBebida = true;
        }

        if (precisaBebida)
        {
            if (playerPreparation == null)
            {
                Debug.LogError("NPC: DrinkPreparation não encontrado!");
                currentOrder.Clear();
                return false;
            }

            preparation = playerPreparation;
        }

        orderTaken = true;
        orderTimerStarted = false;
        penalizedForExpiredOrder = false;
        orderFailed = false;

        ShowOrder();

        Debug.Log(" Pedido aleatório gerado.");
        Debug.Log(" Aguardando o jogador fechar o diálogo.");

        return true;
    }

    public bool DismissOrderDialogue()
    {
        if (!orderTaken ||
            orderTimerStarted ||
            isLeaving ||
            orderFailed)
            return false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        orderTimerStarted = true;
        orderDeadline = Time.time + CalcularPrazoPedido();

        Debug.Log(
            "Cronômetro iniciado! Prazo: " +
            CalcularPrazoPedido() + " segundos."
        );

        return true;
    }

    bool GerarPedidoAleatorio()
    {
        currentOrder.Clear();

        List<OrderItem> disponiveis = new List<OrderItem>();

        if (orderSettings.availableDrinks != null)
        {
            foreach (DrinkRecipe drink in orderSettings.availableDrinks)
            {
                if (drink != null)
                {
                    disponiveis.Add(new OrderItem
                    {
                        type = ProductType.Drink,
                        drink = drink
                    });
                }
            }
        }

        if (orderSettings.availableDesserts != null)
        {
            foreach (DessertData dessert in orderSettings.availableDesserts)
            {
                if (dessert != null)
                {
                    disponiveis.Add(new OrderItem
                    {
                        type = ProductType.Dessert,
                        dessert = dessert
                    });
                }
            }
        }

        if (disponiveis.Count == 0)
        {
            Debug.LogError("NPC: Nenhum produto disponível no catálogo!");
            return false;
        }

        int minimo = Mathf.Clamp(
            orderSettings.minProductsPerOrder,
            1,
            disponiveis.Count
        );

        int maximo = Mathf.Clamp(
            orderSettings.maxProductsPerOrder,
            minimo,
            disponiveis.Count
        );

        int quantidade = UnityEngine.Random.Range(
            minimo,
            maximo + 1
        );

        for (int i = 0; i < quantidade; i++)
        {
            int indice = UnityEngine.Random.Range(
                0,
                disponiveis.Count
            );

            currentOrder.Add(disponiveis[indice]);
            disponiveis.RemoveAt(indice);
        }

        return currentOrder.Count > 0;
    }

    float CalcularPrazoPedido()
    {
        float total = 0f;

        foreach (OrderItem item in currentOrder)
        {
            if (item.type == ProductType.Dessert &&
                item.dessert != null)
            {
                total += item.dessert.preparationTime;
            }
            else if (item.type == ProductType.Drink &&
                     item.drink != null)
            {
                total += item.drink.preparationTime;
            }
        }

        return Mathf.Max(1f, total);
    }

    void ShowOrder()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        string texto = "Olá! Quero:\n";

        foreach (OrderItem item in currentOrder)
        {
            if (item.type == ProductType.Drink)
                texto += "- " + item.drink.drinkName + "\n";
            else
                texto += "- " + item.dessert.dessertName + "\n";
        }

        texto += "\nAperte E para fechar.";

        if (dialogueText != null)
            dialogueText.text = texto;
    }

    public bool ReceiveDrink(DrinkPreparation deliveredDrink)
    {
        if (!orderTaken ||
            !orderTimerStarted ||
            isLeaving ||
            deliveredDrink == null ||
            !deliveredDrink.IsReady)
            return false;

        OrderItem requestedItem = currentOrder.Find(
            item => item.type == ProductType.Drink &&
                    !item.delivered &&
                    item.drink == deliveredDrink.currentRecipe
        );

        if (requestedItem == null)
        {
            FalharPedido("Essa bebida não era meu pedido!");
            return true;
        }

        if (!IngredientsMatchRecipe(deliveredDrink, requestedItem.drink))
        {
            FalharPedido("Essa bebida está incorreta!");
            return true;
        }

        requestedItem.delivered = true;
        hasReceivedDrink = true;
        lastDrinkWasCorrect = true;

        AplicarEstresse(-10f);

        VerificarConclusaoPedido();

        return true;
    }

    public bool ReceiveDessert(DessertInteractable deliveredDessert)
    {
        if (!orderTaken ||
            !orderTimerStarted ||
            isLeaving ||
            deliveredDessert == null ||
            deliveredDessert.DadosSobremesa == null)
            return false;

        OrderItem requestedItem = currentOrder.Find(
            item => item.type == ProductType.Dessert &&
                    !item.delivered &&
                    item.dessert == deliveredDessert.DadosSobremesa
        );

        if (requestedItem == null)
        {
            FalharPedido("Essa sobremesa não era meu pedido!");
            deliveredDessert.Entregar();
            return true;
        }

        requestedItem.delivered = true;
        hasReceivedDessert = true;
        lastDessertWasCorrect = true;

        deliveredDessert.Entregar();

        AplicarEstresse(-10f);

        VerificarConclusaoPedido();

        return true;
    }

    void FalharPedido(string mensagem)
    {
        if (orderFailed || isLeaving)
            return;

        orderFailed = true;

        if (dialogueText != null)
            dialogueText.text = mensagem;

        AplicarEstresse(15f);
        RegistrarCicloDoCliente();
        StartLeaving();

        Debug.Log("Clientes " + mensagem);
    }

    void VerificarConclusaoPedido()
    {
        if (!PedidoCompleto)
        {
            if (dialogueText != null)
                dialogueText.text = "Obrigado! Ainda falta meu pedido.";

            return;
        }

        if (dialogueText != null)
            dialogueText.text = "Muito obrigado!";

        RegistrarCicloDoCliente();

        Debug.Log(" Todos os produtos foram entregues.");

        if (leaveAfterDelivery)
            StartLeaving();
    }

    bool IngredientsMatchRecipe(
        DrinkPreparation drink,
        DrinkRecipe recipe)
    {
        List<string> expected = new List<string>();

        foreach (DrinkStep step in recipe.steps)
        {
            if (step.action == DrinkAction.Add)
                expected.Add(step.ingredientName);
        }

        if (expected.Count != drink.AddedIngredients.Count)
            return false;

        for (int i = 0; i < expected.Count; i++)
        {
            if (!string.Equals(
                expected[i],
                drink.AddedIngredients[i],
                StringComparison.OrdinalIgnoreCase))
                return false;
        }

        bool correctActions = true;

        foreach (DrinkStep step in recipe.steps)
        {
            if (step.action == DrinkAction.Mix &&
                !drink.isMixed)
                correctActions = false;

            if (step.action == DrinkAction.PutLid &&
                !drink.hasLid)
                correctActions = false;
        }

        return correctActions;
    }

    void AplicarEstresse(float valor)
    {
        StressMeterController stress =
            FindAnyObjectByType<StressMeterController>();

        if (stress != null)
            stress.AddStress(valor);
    }

    void RegistrarCicloDoCliente()
    {
        if (countedForCleaning)
            return;

        countedForCleaning = true;

        SistemaLimpezaCafeteria limpeza =
            FindAnyObjectByType<SistemaLimpezaCafeteria>();

        if (limpeza != null)
            limpeza.RegistrarClienteAtendido();
    }

    void StartLeaving()
    {
        if (isLeaving)
            return;

        if (agent == null || exitPoint == null)
        {
            Debug.LogWarning("NPC: Configure Agent e Exit Point!");
            return;
        }

        if (!agent.isOnNavMesh)
            return;

        isLeaving = true;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        agent.isStopped = false;
        agent.SetDestination(exitPoint.position);

        Debug.Log(" Cliente começou a sair.");
    }

    void CheckExit()
    {
        if (!isLeaving || agent == null)
            return;

        if (agent.pathPending || !agent.hasPath)
            return;

        if (agent.remainingDistance <= agent.stoppingDistance + 0.15f)
        {
            Debug.Log(" Cliente saiu da fila.");
            Destroy(gameObject);
        }
    }
}
