
using UnityEngine;

public class CatInteraction : MonoBehaviour
{
    [Header("Configurações do Gato")]
    public string catName = "Gatinho";
    public float stressReduction = 10f;

    [Header("Usos Limitados")]
    public int maxUses = 3;

    private int currentUses;
    private StressMeterController stressMeter;

    void Start()
    {
        currentUses = maxUses;

        stressMeter = FindAnyObjectByType<StressMeterController>();

        if (stressMeter == null)
        {
            Debug.LogError(
                "ERRO: StressMeterController não encontrado!"
            );
        }
        else
        {
            Debug.Log("Sistema de estresse encontrado pelo gato!");
        }
    }

    public void Interact()
    {
        Debug.Log("Interação com o gato detectada!");

        if (ExpedienteState.Bloqueado)
        {
            Debug.Log("Interação bloqueada pelo expediente.");
            return;
        }

        if (stressMeter == null)
        {
            stressMeter = FindAnyObjectByType<StressMeterController>();

            if (stressMeter == null)
            {
                Debug.LogError("Não existe StressMeterController!");
                return;
            }
        }

        if (currentUses <= 0)
        {
            Debug.Log(
                catName + " já foi acariciado 3 vezes!"
            );
            return;
        }

        stressMeter.RemoveStress(stressReduction);

        currentUses--;

        Debug.Log(
            "Você acariciou " + catName +
            "! Estresse reduzido em " + stressReduction +
            ". Usos restantes: " + currentUses
        );
    }
}
