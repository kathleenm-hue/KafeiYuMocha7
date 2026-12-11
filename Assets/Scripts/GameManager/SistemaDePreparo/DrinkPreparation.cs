
using System;
using System.Collections.Generic;
using UnityEngine;

public class DrinkPreparation : MonoBehaviour
{
    [Header("Receita atual")]
    public DrinkRecipe currentRecipe;

    [Header("Progresso")]
    public int currentStep = 0;

    [Header("Estado do copo")]
    public bool hasCup = false;
    public bool isMixed = false;
    public bool hasLid = false;

    [Header("Ingredientes registrados")]
    [SerializeField]
    private List<string> addedIngredients = new List<string>();

    // Permite consultar os ingredientes sem alterar a lista.
    public IReadOnlyList<string> AddedIngredients
    {
        get { return addedIngredients; }
    }

    // Verifica se todas as etapas foram concluídas.
    public bool IsReady
    {
        get
        {
            return currentRecipe != null &&
                   currentRecipe.steps != null &&
                   currentStep >= currentRecipe.steps.Length &&
                   currentStep > 0;
        }
    }

    // Define uma nova receita.
    public bool SetRecipe(DrinkRecipe recipe)
    {
        ResetPreparation();

        if (recipe == null)
        {
            Debug.LogWarning("Receita nula!");
            return false;
        }

        if (recipe.steps == null || recipe.steps.Length == 0)
        {
            Debug.LogWarning("Receita sem etapas: " + recipe.drinkName);
            return false;
        }

        // Verifica todas as etapas antes de aceitar a receita.
        for (int i = 0; i < recipe.steps.Length; i++)
        {
            DrinkStep step = recipe.steps[i];

            if (step == null)
            {
                Debug.LogWarning("Etapa vazia na receita!");
                return false;
            }

            if (step.action == DrinkAction.Pour ||
                step.action == DrinkAction.Deliver)
            {
                Debug.LogWarning("A receita contém uma ação antiga.");
                return false;
            }

            if (step.container != DrinkContainer.Cup)
            {
                Debug.LogWarning("A receita deve utilizar somente o copo.");
                return false;
            }

            if (step.action == DrinkAction.Add &&
                string.IsNullOrWhiteSpace(step.ingredientName))
            {
                Debug.LogWarning("Ingrediente não configurado.");
                return false;
            }
        }

        if (recipe.steps[0].action != DrinkAction.PickCup)
        {
            Debug.LogWarning("A primeira etapa precisa ser PickCup.");
            return false;
        }

        currentRecipe = recipe;

        Debug.Log("Pedido recebido: " + recipe.drinkName);

        return true;
    }

    // Executa a etapa atual da receita.
    public bool ExecuteStep(
        DrinkAction action,
        string ingredient,
        DrinkContainer container)
    {
        if (currentRecipe == null)
        {
            Debug.LogWarning("Nenhum pedido ativo!");
            return false;
        }

        if (IsReady)
        {
            Debug.Log("A bebida já está pronta!");
            return false;
        }

        // CORREÇÃO: verifica se o índice está fora dos limites.
        if (currentStep < 0 ||
            currentStep >= currentRecipe.steps.Length)
        {
            Debug.LogWarning("Etapa inválida!");
            return false;
        }

        DrinkStep step = currentRecipe.steps[currentStep];

        // Verifica a ação.
        if (action != step.action)
        {
            Debug.Log("Ação incorreta!");
            Debug.Log("Esperado: " + step.action);
            return false;
        }

        // Verifica o recipiente.
        if (container != step.container)
        {
            Debug.Log("Recipiente incorreto!");
            return false;
        }

        // Verifica o ingrediente somente nas ações Add.
        if (action == DrinkAction.Add)
        {
            if (!hasCup)
            {
                Debug.Log("Você precisa pegar o copo primeiro!");
                return false;
            }

            if (isMixed || hasLid)
            {
                Debug.Log("Não é possível adicionar ingredientes agora!");
                return false;
            }

            if (!string.Equals(
                ingredient?.Trim(),
                step.ingredientName?.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                Debug.Log("Ingrediente incorreto!");
                Debug.Log("Esperado: " + step.ingredientName);
                return false;
            }
        }

        // Executa as ações.
        switch (action)
        {
            case DrinkAction.PickCup:

                if (hasCup)
                {
                    Debug.Log("Você já pegou o copo!");
                    return false;
                }

                hasCup = true;
                break;

            case DrinkAction.Mix:

                if (!hasCup || isMixed ||
                    addedIngredients.Count == 0)
                {
                    Debug.Log("Não é possível misturar agora!");
                    return false;
                }

                isMixed = true;
                break;

            case DrinkAction.PutLid:

                if (!hasCup || hasLid)
                {
                    Debug.Log("Não é possível colocar a tampa!");
                    return false;
                }

                hasLid = true;
                break;

            case DrinkAction.Add:

                addedIngredients.Add(step.ingredientName);
                break;
        }

        // Avança para a próxima etapa.
        currentStep++;

        Debug.Log("Etapa concluída!");

        if (IsReady)
        {
            Debug.Log("Bebida pronta: " + currentRecipe.drinkName);
        }
        else
        {
            Debug.Log(
                "Próxima etapa: " +
                currentRecipe.steps[currentStep].action
            );
        }

        return true;
    }

    // Limpa o preparo para iniciar outra bebida.
    public void ResetPreparation()
    {
        currentRecipe = null;
        currentStep = 0;

        hasCup = false;
        isMixed = false;
        hasLid = false;

        addedIngredients.Clear();
    }
}
