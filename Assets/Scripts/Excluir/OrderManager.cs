using UnityEngine;
using TMPro;
using System.Collections;

public class OrderManager : MonoBehaviour
{
    [Header("Referências de UI")]
    public GameObject orderPanel;
    public TextMeshProUGUI orderText;
    public TextMeshProUGUI timerText;

    [Header("Configurações do Pedido")]
    public float timeLimit = 20f;
    private float currentTime;
    private bool orderActive = false;

    [Header("Penalidade de Estresse")]
    public float stressPenalty = 25f;

    [Header("Lista de Pedidos Possíveis")]
    public string[] possibleOrders = { "Café Expresso", "Cappuccino", "Café com Leite", "Mocha" };

    private StressMeterController stressMeter;

    void Start()
    {
        stressMeter = FindAnyObjectByType<StressMeterController>();

        if (orderPanel != null)
            orderPanel.SetActive(false);

        // REMOVIDO o Invoke automático. O pedido agora só nasce quando interagir com o NPC!
    }

    void Update()
    {
        if (orderActive)
        {
            currentTime -= Time.deltaTime;

            if (timerText != null)
            {
                timerText.text = "Tempo: " + Mathf.Ceil(currentTime) + "s";
            }

            if (currentTime <= 0f)
            {
                FailOrder();
            }
        }
    }

    // Chamado pelo NPC quando o jogador interage com ele
    public void RequestNewOrder()
    {
        // Se já houver um pedido ativo, o NPC não gera outro por enquanto
        if (orderActive)
        {
            Debug.Log("Já existe um pedido em andamento!");
            return;
        }

        int randomIndex = Random.Range(0, possibleOrders.Length);
        string currentOrder = possibleOrders[randomIndex];

        if (orderText != null)
        {
            orderText.text = "Pedido: " + currentOrder;
        }

        currentTime = timeLimit;
        orderActive = true;

        if (orderPanel != null)
            orderPanel.SetActive(true);

        Debug.Log("Cliente fez o pedido: " + currentOrder);
    }

    // Chamado quando o jogador entrega o pedido a tempo
    public void CompleteOrder()
    {
        if (!orderActive) return;

        orderActive = false;
        if (orderPanel != null) orderPanel.SetActive(false);

        Debug.Log("Pedido entregue com sucesso! Cliente satisfeito.");

        // Opcional: Alivia um pouco o estresse ao acertar
        // if (stressMeter != null) stressMeter.RemoveStress(10f);
    }

    // Chamado quando o tempo de 20 segundos acaba
    void FailOrder()
    {
        orderActive = false;
        if (orderPanel != null) orderPanel.SetActive(false);

        Debug.Log("Tempo esgotado! Pedido falhou. Aumentando estresse...");

        if (stressMeter != null)
        {
            stressMeter.AddStress(stressPenalty);
        }
    }
}