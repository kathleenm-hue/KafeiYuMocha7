
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SistemaLimpezaCafeteria : MonoBehaviour
{
    [Header("Jogador")]
    public Transform jogador;

    [Header("Sujeiras")]
    public GameObject[] sujeiras;
    public int clientesParaSujar = 4;
    public int sujeirasPorCiclo = 9;

    [Header("Interacao")]
    public float distanciaLimpeza = 3.5f;
    public TMP_Text textoInteracao;

    [Header("Teste")]
    public bool testarComTeclaT = true;
    public float prazoLimpeza = 30f;
    public float penalidadeSujeira = 10f;

    private int clientesAtendidos = 0;
    private int proximaSujeira = 0;

    // Limite exclusivo para os testes com T
    private int clientesTesteComT = 0;
    private readonly Dictionary<GameObject, float> prazos = new Dictionary<GameObject, float>();
    private readonly HashSet<GameObject> sujeirasPenalizadas = new HashSet<GameObject>();

    void Start()
    {
        if (SceneManager.GetActiveScene().name != "Cafeteria_Working_20261126")
        {
            enabled = false;
            return;
        }

        foreach (GameObject sujeira in sujeiras)
        {
            if (sujeira != null)
                sujeira.SetActive(false);
        }

        prazos.Clear();
        sujeirasPenalizadas.Clear();

        if (textoInteracao != null)
            textoInteracao.gameObject.SetActive(false);
    }

    void Update()
    {
        if (ExpedienteState.Bloqueado)
        {
            if (textoInteracao != null)
                textoInteracao.gameObject.SetActive(false);
            return;
        }

        // T simula clientes, mas possui limite
        if (testarComTeclaT &&
            Input.GetKeyDown(KeyCode.T))
        {
            if (clientesTesteComT < clientesParaSujar)
            {
                clientesTesteComT++;
                RegistrarClienteAtendido();
            }
            else
            {
                Debug.Log("Limite de teste atingido!");
            }
        }

        if (jogador == null)
            return;

        GameObject sujeiraPerto = null;
        float menorDistancia = distanciaLimpeza;

        foreach (GameObject sujeira in sujeiras)
        {
            if (sujeira == null || !sujeira.activeSelf)
                continue;

            if (!prazos.ContainsKey(sujeira))
                prazos[sujeira] = Time.time + prazoLimpeza;

            if (Time.time >= prazos[sujeira] && !sujeirasPenalizadas.Contains(sujeira))
            {
                sujeirasPenalizadas.Add(sujeira);
                StressMeterController stress = FindAnyObjectByType<StressMeterController>();
                if (stress != null) stress.AddStress(penalidadeSujeira);
                Debug.Log("[LIMPEZA] Prazo de sujeira expirou; penalidade aplicada.");
            }

            Vector3 posJogador = jogador.position;
            Vector3 posSujeira = sujeira.transform.position;

            // Calcula distancia horizontal
            posJogador.y = 1;
            posSujeira.y = 1;

            float distancia = Vector3.Distance(
                posJogador, posSujeira
            );

            if (distancia <= menorDistancia)
            {
                menorDistancia = distancia;
                sujeiraPerto = sujeira;
            }
        }

        if (textoInteracao != null)
        {
            textoInteracao.gameObject.SetActive(
                sujeiraPerto != null
            );

            if (sujeiraPerto != null)
                textoInteracao.text =
                    "Aperte E para limpar";
        }

        if (sujeiraPerto != null &&
            Input.GetKeyDown(KeyCode.E))
        {
            sujeiraPerto.SetActive(false);
            prazos.Remove(sujeiraPerto);
            sujeirasPenalizadas.Remove(sujeiraPerto);
            Debug.Log("Sujeira limpa!");
        }
    }

    public void RegistrarClienteAtendido()
    {
        clientesAtendidos++;

        Debug.Log(
            "Clientes atendidos: " + clientesAtendidos
        );

        if (clientesParaSujar > 0 &&
            clientesAtendidos % clientesParaSujar == 0)
        {
            SujarCafeteria();
        }
    }

    void SujarCafeteria()
    {
        if (sujeiras == null || sujeiras.Length == 0)
            return;

        int ativadas = 0;

        for (int i = 0; i < sujeiras.Length; i++)
        {
            int indice = (proximaSujeira + i)
                % sujeiras.Length;

            GameObject sujeira = sujeiras[indice];

            if (sujeira != null && !sujeira.activeSelf)
            {
                sujeira.SetActive(true);
                prazos[sujeira] = Time.time + prazoLimpeza;
                sujeirasPenalizadas.Remove(sujeira);
                ativadas++;

                proximaSujeira =
                    (indice + 1) % sujeiras.Length;

                if (ativadas >= sujeirasPorCiclo)
                    break;
            }
        }

        Debug.Log("A cafeteria ficou mais suja!");
    }
}
