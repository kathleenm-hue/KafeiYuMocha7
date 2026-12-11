
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class NPC : MonoBehaviour
{
    [Header("Pedido")]
    public DrinkRecipe requestedRecipe;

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
    public bool lastDrinkWasCorrect = false;

    private bool isLeaving = false;
    private bool hasReachedCounter = false;
    private float orderDeadline;


    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

       
        if (preparation == null)
            preparation = PlayerCafeInteraction.SharedPreparation;

        if (preparation == null)
        {
            Debug.LogError("NPC: Não encontrou DrinkPreparation do jogador!");
        }

        // Esconde o balão no início.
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

        if (orderTaken && !hasReceivedDrink && Time.time >= orderDeadline)
        {
            StressMeterController stress = FindAnyObjectByType<StressMeterController>();
            if (stress != null) stress.AddStress(25f);
            StartLeaving();
            return;
        }

        CheckCounter();
        CheckExit();
    }

  
    void GoToCounter()
    {
        if (agent == null)
        {
            Debug.LogError("NPC: NavMeshAgent não configurado!");
            return;
        }

        if (counterPoint == null)
        {
            Debug.LogError("NPC: Ponto do balcão não configurado!");
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("NPC: Não está sobre a NavMesh!");
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(counterPoint.position);

        Debug.Log("NPC indo até o balcão!");
    }

    // Verifica se o NPC chegou ao balcão.

    void CheckCounter()
    {
        if (hasReachedCounter || isLeaving || hasReceivedDrink)
            return;

        if (agent == null || counterPoint == null)
            return;

        if (agent.pathPending)
            return;

        float distance = Vector3.Distance(
            transform.position,
            counterPoint.position
        );

        // Espera o NPC chegar ao balcão.
        if (agent.hasPath &&
            agent.remainingDistance > agent.stoppingDistance + 0.2f)
            return;

        if (!agent.hasPath &&
            distance > agent.stoppingDistance + 0.2f)
            return;

        // Obtém a preparação do jogador.
        DrinkPreparation playerPreparation =
            PlayerCafeInteraction.SharedPreparation;

        if (playerPreparation == null)
        {
            Debug.LogError(
                "NPC: Não encontrou o DrinkPreparation do Player!"
            );
            return;
        }

        // Tenta registrar o pedido.
        if (InteragirPlayer(playerPreparation))
        {
            hasReachedCounter = true;
            agent.isStopped = true;

            Debug.Log("NPC chegou ao balcão e fez o pedido!");
        }
    }




    public bool InteragirPlayer()
    {
        return InteragirPlayer(
            PlayerCafeInteraction.SharedPreparation
        );
    }

    public bool InteragirPlayer(DrinkPreparation playerPreparation)
    {
        if (hasReceivedDrink || orderTaken)
            return false;

        if (requestedRecipe == null)
        {
            Debug.LogError("NPC: Nenhuma receita atribuída!");
            return false;
        }

        if (playerPreparation == null)
        {
            Debug.LogError("NPC: DrinkPreparation não encontrado!");
            return false;
        }

        if (!playerPreparation.SetRecipe(requestedRecipe))
        {
            Debug.LogError("NPC: Não foi possível registrar a receita!");
            return false;
        }

        preparation = playerPreparation;
        orderTaken = true;
        orderDeadline = Time.time + 25f;

        ShowOrder();

        Debug.Log("NPC pediu: " + requestedRecipe.drinkName);

        return true;
    }


    // Mostra o nome da bebida no balão.
    void ShowOrder()
    {
        if (requestedRecipe == null)
            return;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        if (dialogueText != null)
        {
            dialogueText.text =
                "Olá! Quero um " +
                requestedRecipe.drinkName + "!";

            Debug.Log("Texto exibido: " + dialogueText.text);
        }
        else
        {
            Debug.LogError(
                "NPC: Dialogue Text não foi conectado no Inspector!"
            );
        }
    }

    // Recebe e avalia a bebida.
    public bool ReceiveDrink(DrinkPreparation deliveredDrink)
    {
        if (hasReceivedDrink || !orderTaken)
            return false;

        if (deliveredDrink == null || !deliveredDrink.IsReady)
            return false;

        bool correctRecipe =
            deliveredDrink.currentRecipe == requestedRecipe;

        bool correctIngredients =
            IngredientsMatchRecipe(deliveredDrink);

        bool correctActions = true;

        foreach (DrinkStep step in requestedRecipe.steps)
        {
            if (step.action == DrinkAction.Mix &&
                !deliveredDrink.isMixed)
            {
                correctActions = false;
            }

            if (step.action == DrinkAction.PutLid &&
                !deliveredDrink.hasLid)
            {
                correctActions = false;
            }
        }

        lastDrinkWasCorrect =
            correctRecipe &&
            correctIngredients &&
            correctActions;

        if (lastDrinkWasCorrect)
        {
            Debug.Log("NPC aprovou a bebida!");

            if (dialogueText != null)
                dialogueText.text = "Muito obrigado!";
        }
        else
        {
            Debug.Log("NPC não gostou da bebida!");

            if (dialogueText != null)
                dialogueText.text = "Esse não era meu pedido!";
        }

        hasReceivedDrink = true;

        if (leaveAfterDelivery)
            StartLeaving();

        return true;
    }

    // Confere os ingredientes e a ordem.
    bool IngredientsMatchRecipe(DrinkPreparation drink)
    {
        List<string> expectedIngredients = new List<string>();

        foreach (DrinkStep step in requestedRecipe.steps)
        {
            if (step.action == DrinkAction.Add)
                expectedIngredients.Add(step.ingredientName);
        }

        if (expectedIngredients.Count != drink.AddedIngredients.Count)
            return false;

        for (int i = 0; i < expectedIngredients.Count; i++)
        {
            if (!string.Equals(
                expectedIngredients[i],
                drink.AddedIngredients[i],
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    // Envia o NPC até a saída.
    void StartLeaving()
    {
        if (agent == null || exitPoint == null)
        {
            Debug.LogWarning("NPC: Configure Agent e Exit Point!");
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning("NPC: Não está sobre a NavMesh!");
            return;
        }

        isLeaving = true;
        agent.isStopped = false;
        agent.SetDestination(exitPoint.position);

        Debug.Log("NPC indo embora!");
    }

    // Verifica se chegou à saída.
    void CheckExit()
    {
        if (!isLeaving || agent == null)
            return;

        if (agent.pathPending || !agent.hasPath)
            return;

        if (agent.remainingDistance <= agent.stoppingDistance + 0.15f)
        {
            Destroy(gameObject);
        }
    }
}
