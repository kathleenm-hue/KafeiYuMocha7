using UnityEngine;

public class CustomeDrinkOrder : MonoBehaviour
{
   /* [Header("Pedido do cliente")]
    public DrinkRecipe requestedRecipe;

    [Header("Sistema de preparo")]
    public DrinkPreparation preparation;

    [Header("Configuração")]
    public bool applyOnStart = false;

    void Start()
    {
        if (applyOnStart)
        {
            ApplyOrder();
        }
    }

    // Aplica o pedido no sistea de preparo
    public bool ApplyOrder()
    {
        if (requestedRecipe == null)
        {
            Debug.LogWarning(
                "Receita solicitada não configurada!"
            );

            return false;
        }

        if (preparation == null)
        {
            Debug.LogWarning(
                "Sistema de preparo não configurado!"
            );

            return false;
        }

        return preparation.SetRecipe(requestedRecipe);
    }
    
    public void SetOrder(DrinkRecipe recipe)
    {
        requestedRecipe = recipe;

        if (preparation != null)
        {
            ApplyOrder();
        }
    }*/
}