using UnityEngine;

[CreateAssetMenu(fileName = "CafeOrderSettings", menuName = "Scriptable Objects/CafeOrderSettings")]
public class CafeOrderSettings : ScriptableObject


{
    [Header("Bebidas disponíveis")]
    public DrinkRecipe[] availableDrinks;

    [Header("Sobremesas disponíveis")]
    public DessertData[] availableDesserts;

    [Header("Quantidade de produtos")]
    [Min(1)]
    public int minProductsPerOrder = 1;

    [Min(1)]
    public int maxProductsPerOrder = 4;
}

