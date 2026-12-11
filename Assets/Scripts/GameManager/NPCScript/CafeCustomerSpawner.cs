
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CafeCustomerSpawner : MonoBehaviour
{
    [Header("Quantidade de clientes")]
    public int maximoDeClientes = 3;
    public float atrasoEntreClientes = 1f;

    [Header("Pontos da cafeteria")]
    public Transform pontoSpawn;
    public Transform pontoBalcao;
    public Transform pontoSaida;

    [Header("Pontos da fila")]
    public Transform[] pontosFila;

    [Header("Expediente")]
    public float duracaoExpediente = 600f;
    public float pararSpawnAntes = 30f;

    private NPCClient modelo;
    private float proximoSpawn;
    private float tempoExpediente;

    private bool expedienteContando;
    private bool pararNovosClientes;

    private readonly List<NPCClient> fila = new List<NPCClient>();
    private readonly Dictionary<NPCClient, Transform> destinosAtuais =
        new Dictionary<NPCClient, Transform>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void GarantirSpawner()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name !=
            "Cafeteria_Working_20261126")
            return;

        if (ExpedienteState.Bloqueado ||
            FindAnyObjectByType<CafeCustomerSpawner>() != null)
            return;

        GameObject objeto = new GameObject("CafeCustomerSpawner");
        objeto.AddComponent<CafeCustomerSpawner>();
    }

    void Start()
    {
        if (pontoSpawn == null)
            pontoSpawn = EncontrarPonto("Spawn");

        if (pontoBalcao == null)
            pontoBalcao = EncontrarPonto("PontoBalcao");

        if (pontoSaida == null)
            pontoSaida = EncontrarPonto("PontoSaida");

        NPCClient[] clientes =
     FindObjectsByType<NPCClient>();

        if (clientes.Length > 0)
        {
            modelo = clientes[0];

            // Registra os clientes que já existem na cena.
            foreach (NPCClient cliente in clientes)
            {
                fila.Add(cliente);
            }
        }

        proximoSpawn = Time.time + atrasoEntreClientes;

        Debug.Log("[CLIENTES] Spawner e fila inicializados.");
    }

    void Update()
    {
        DiaManager dia = FindAnyObjectByType<DiaManager>();

        if (ExpedienteState.Bloqueado || dia == null)
            return;

        if (!dia.ExpedienteIniciado)
            return;

        // Conta o tempo do expediente.
        if (Time.timeScale > 0f && !pararNovosClientes)
        {
            tempoExpediente += Time.unscaledDeltaTime;

            if (tempoExpediente >= duracaoExpediente - pararSpawnAntes)
            {
                pararNovosClientes = true;
                Debug.Log("[CLIENTES] Limite de chegada atingido. Novos clientes bloqueados.");
            }
        }

        // Remove clientes que já saíram da cena.
        RemoverClientesQueSairam();

        // Atualiza as posições da fila.
        AtualizarFila();

        // Gera um novo cliente se houver espaço.
        if (!pararNovosClientes &&
            modelo != null &&
            fila.Count < maximoDeClientes &&
            Time.time >= proximoSpawn)
        {
            CriarCliente();
            proximoSpawn = Time.time + atrasoEntreClientes;
        }
    }


    void CriarCliente()
    {
        Vector3 posicaoSolicitada = pontoSpawn != null
            ? pontoSpawn.position
            : modelo.transform.position;

        Quaternion rotacao = pontoSpawn != null
            ? pontoSpawn.rotation
            : modelo.transform.rotation;

        // Procura uma posição próxima que esteja na NavMesh.
        NavMeshHit hit;

        if (!NavMesh.SamplePosition(
            posicaoSolicitada,
            out hit,
            2f,
            NavMesh.AllAreas))
        {
            Debug.LogError(
                "[CLIENTES] Não foi encontrada uma NavMesh próxima ao ponto de spawn."
            );

            return;
        }

        // Cria o NPC diretamente sobre a NavMesh.
        NPCClient cliente = Instantiate(
            modelo,
            hit.position,
            rotacao
        );

        cliente.name = "NPC_Cliente_Runtime";

        cliente.orderTaken = false;
        cliente.hasReceivedDrink = false;
        cliente.lastDrinkWasCorrect = false;

        cliente.counterPoint = pontoBalcao;
        cliente.exitPoint = pontoSaida;

        // O spawner controla o movimento até o balcão.
        cliente.goToCounterOnStart = false;

        if (cliente.agent == null)
            cliente.agent = cliente.GetComponent<NavMeshAgent>();

        if (cliente.agent != null)
        {
            cliente.agent.Warp(hit.position);
            cliente.agent.isStopped = false;
        }

        fila.Add(cliente);

        Debug.Log("[CLIENTES] Novo cliente entrou no final da fila.");
    }

    void AtualizarFila()
    {
        for (int i = 0; i < fila.Count; i++)
        {
            NPCClient cliente = fila[i];

            if (cliente == null || cliente.agent == null)
                continue;

            if (!cliente.agent.isOnNavMesh)
                continue;

            // Clientes que já estão saindo não voltam para a fila.
            if (EstaIndoParaSaida(cliente))
                continue;

            Transform destino;

            if (i == 0)
            {
                destino = pontoBalcao;
            }
            else
            {
                int indiceFila = i - 1;

                if (pontosFila == null ||
                    indiceFila >= pontosFila.Length)
                    continue;

                destino = pontosFila[indiceFila];
            }

            if (destino == null)
                continue;

            // Só altera o destino quando a posição muda.
            if (!destinosAtuais.ContainsKey(cliente) ||
                destinosAtuais[cliente] != destino)
            {
                cliente.agent.isStopped = false;
                cliente.agent.SetDestination(destino.position);

                destinosAtuais[cliente] = destino;
            }
        }
    }

    bool EstaIndoParaSaida(NPCClient cliente)
    {
        if (pontoSaida == null || cliente.agent == null)
            return false;

        if (!cliente.agent.hasPath)
            return false;

        return Vector3.Distance(
            cliente.agent.destination,
            pontoSaida.position
        ) < 0.2f;
    }

    void RemoverClientesQueSairam()
    {
        for (int i = fila.Count - 1; i >= 0; i--)
        {
            if (fila[i] == null)
            {
                destinosAtuais.Remove(fila[i]);
                fila.RemoveAt(i);
            }
        }
    }

    Transform EncontrarPonto(string nome)
    {
        GameObject objeto = GameObject.Find(nome);
        return objeto != null ? objeto.transform : null;
    }
}

