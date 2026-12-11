using System.Linq;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;

// Define os tipos de ações
public enum DrinkAction
{
    PickCup,
    Add,
    Mix,
    PutLid,

    Pour,

    Deliver,
}

// Define os recipientes
public enum DrinkContainer
{
    None,
    Cup
   
}

// Etapas da receita
[System.Serializable]
public class DrinkStep
{
    [Header(" Ação da etapa")]
    public DrinkAction action;

    [Header("Nome do Igrediente")]
    public string ingredientName;

    [Header("Recipiente")]
    public DrinkContainer container = DrinkContainer.Cup;
}

[CreateAssetMenu(
    fileName = "NovaReceita",
    menuName = "Cafeteria/Receita de Bebida"
)]
public class DrinkRecipe : ScriptableObject
{
    [Header("Nome da bebida")]
    public string drinkName;

    [Header("Etapas da receita")]
    public DrinkStep[] steps;

    [Header("Tempo de preparo")]
    [Min(1f)]
    public float preparationTime = 5f;
    void OnValidate()
    {
        if (steps == null)
            return;

        for (int i = 0; i < steps.Length; i++)
        {
            DrinkStep step = steps [i];

            if (step == null)
                continue;

            if (step.action == DrinkAction.Pour ||
                step.action == DrinkAction.Deliver)
            {
                Debug.LogWarning(
                    "Não utilize Pour ou Deliver na receita.",
                    this
                );
            }

            if (step.action == DrinkAction.Add &&
                string.IsNullOrWhiteSpace(step.ingredientName))
            {
                Debug.LogWarning(
                    "Uma etapa Add precisa de um ingrediente.",
                    this
                );
            }

            if (step.container != DrinkContainer.Cup)
            {
                Debug.LogWarning(
                    "Todas as etapas devem utilizar o copo.",
                    this
                );
            }
        }

        if (steps.Length > 0 &&
            steps[0] != null &&
            steps[0].action != DrinkAction.PickCup)
        {
            Debug.LogWarning(
                "A receita deve começar com PickCup.",
                this
            );
        }
    }
}





