
using UnityEngine;

[CreateAssetMenu(
    fileName = "NovaSobremesa",
    menuName = "Cafeteria/Sobremesa"
)]
public class DessertData : ScriptableObject
{
    [Header("Identificação")]
    public string dessertName;

    [Header("Tempo de preparo")]
    [Min(1f)]
    public float preparationTime = 2f;
}
