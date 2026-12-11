
using UnityEngine;

public class DrinkDelivery : MonoBehaviour
{
    [Header("Sistema de preparo")]
    public DrinkPreparation preparation;

    public bool DeliverTo(NPC npc)
    {
        if (ExpedienteState.Bloqueado)
            return false;
        if (npc == null)
        {
            Debug.LogWarning("NPC não encontrado!");
            return false;
        }

        if (preparation == null)
        {
            Debug.LogWarning("DrinkPreparation não configurado!");
            return false;
        }

        if (!preparation.IsReady)
        {
            Debug.LogWarning("A bebida ainda não está pronta!");
            Debug.Log("Etapa atual: " + preparation.currentStep);

            return false;
        }

        // Envia a bebida para avaliação do NPC.
        bool received = npc.ReceiveDrink(preparation);

        if (!received)
        {
            Debug.LogWarning("O NPC não recebeu a bebida!");
            return false;
        }

        Debug.Log("Bebida entregue com sucesso!");

        // Limpa os dados para o próximo pedido.
        preparation.ResetPreparation();

        return true;
    }

    public bool DeliverTo(NPCClient client)
    {
        if (ExpedienteState.Bloqueado || client == null || preparation == null || !preparation.IsReady)
            return false;

        bool received = client.ReceiveDrink(preparation);
        if (received)
            preparation.ResetPreparation();
        return received;
    }
}
