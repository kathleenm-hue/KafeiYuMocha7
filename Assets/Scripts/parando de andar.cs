using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class NPCAndarEParar : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 2f;
    // Usada só se "Ponto Destino" estiver vazio (direção no mundo).
    public Vector3 direcao = Vector3.forward;
    // Objeto vazio colocado no chão, na frente do balcão.
    public Transform pontoDestino;
    public float distanciaChegada = 0.3f;

    [Header("Parada")]
    public string tagBalcao = "Balcao"; // tag do objeto que faz o NPC parar

    [Header("Pedido no balcão")]
    public string pedido = "Quero um matcha e um bolo de cenoura, por favor!";
    public TMP_Text textoPedido;

    // Quanto tempo o cliente fica parado no balcão antes de ir embora.
    public float tempoNoBalcao = 20f;
    // Se marcado, o cliente só vai embora quando FinalizarPedido() for chamado.
    public bool esperarChamada = false;

    [Header("Fila de clientes")]
    // Ordem da primeira vez: 0 entra primeiro, 1 depois, 2 em seguida...
    // Depois da primeira volta, a vez gira sozinha (quem esperou mais entra).
    public int ordem = 0;
    // Segundos de espera entre um cliente sair e o próximo entrar.
    public float atrasoAposSaida = 3f;
    public bool esconderNaFila = true;   // fica invisível enquanto espera a vez

    [Header("Meia volta e saída")]
    public float velocidadeGiro = 240f; // graus por segundo
    // Objeto vazio na porta/rua. Se preenchido, o cliente vai até ele ao sair.
    public Transform pontoSaida;
    // Máximo de segundos andando para sair. Passou disso, ele volta para o início
    // (mesmo sem chegar na saída). 0 = só volta quando chegar no Ponto Saida.
    public float tempoParaSumir = 8f;

    [Header("Animação")]
    public Animator animator; // se vazio, procura no próprio NPC ou nos filhos
    public AnimationClip animacaoParado;
    public string parametroAndando = "";
    public string estadoAndando = "mixamo_com";
    public string estadoParado = "parando de andar";

    [Header("Física")]
    public bool travarAltura = true;
    public bool usarFisica = false;

    private enum Fase { NaFila, Andando, Esperando, Virando, Saindo }
    private Fase fase = Fase.NaFila;
    private bool pedidoFinalizado = false;

    private Rigidbody rb;
    private float alturaInicial;
    private Vector3 ultimaDirecao = Vector3.zero;
    private Vector3 direcaoSaidaSemPonto = Vector3.zero;

    // Onde o cliente começou (para voltar depois de sair)
    private Vector3 posicaoInicial;
    private Quaternion rotacaoInicial;

    // ---- Controle de vez (compartilhado por todos os clientes) ----
    private static readonly List<NPCAndarEParar> todos = new List<NPCAndarEParar>();
    private static NPCAndarEParar ocupante = null; // cliente que está sendo atendido agora
    private static int contadorVez = 0;
    private int ultimaVez = 0;  // 0 = ainda não foi atendido
    private int rodada = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetarEstatico()
    {
        todos.Clear();
        ocupante = null;
        contadorVez = 0;
    }

    // Usado para tocar o clip de parado direto, sem passar pelo Animator Controller
    private PlayableGraph graph;
    private AnimationClipPlayable clipPlayable;
    private bool tocandoClipParado = false;
    private RuntimeAnimatorController controllerOriginal;

    void Awake()
    {
        fase = Fase.NaFila; // todos começam esperando a vez
        todos.Add(this);

        rb = GetComponent<Rigidbody>();
        alturaInicial = rb.position.y;
        posicaoInicial = transform.position;
        rotacaoInicial = transform.rotation;

        rb.constraints = travarAltura
            ? RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY
            : RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (usarFisica)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }
        else
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            animator.applyRootMotion = false;
        }
        else
        {
            Debug.LogWarning("Nenhum Animator encontrado no NPC!");
        }
    }

    void Start()
    {
        EsconderPedido();
        EntrarNaFila();
    }

    // ---------------- FILA / VEZ ----------------

    void EntrarNaFila()
    {
        rodada++;
        fase = Fase.NaFila;
        MostrarNaCena(!esconderNaFila);
        StartCoroutine(EsperarVez());
    }

    IEnumerator EsperarVez()
    {
        // Espera: ninguém sendo atendido E ser a minha vez
        while (ocupante != null || !EhMinhaVez())
            yield return null;

        // Reserva a vez (ninguém mais entra até eu voltar ao início)
        ocupante = this;
        ultimaVez = ++contadorVez;

        yield return new WaitForSeconds(atrasoAposSaida);

        MostrarNaCena(true);
        IniciarEntrada();
    }

    // Entre quem está esperando, vai quem nunca foi (menor "ordem") ou quem esperou mais
    bool EhMinhaVez()
    {
        NPCAndarEParar melhor = null;
        foreach (NPCAndarEParar c in todos)
        {
            if (c == null || c.fase != Fase.NaFila) continue;
            if (melhor == null || c.VemAntesDe(melhor)) melhor = c;
        }
        return melhor == this;
    }

    bool VemAntesDe(NPCAndarEParar outro)
    {
        if (ultimaVez != outro.ultimaVez) return ultimaVez < outro.ultimaVez;
        if (ordem != outro.ordem) return ordem < outro.ordem;
        return string.Compare(gameObject.name, outro.gameObject.name) < 0;
    }

    void MostrarNaCena(bool visivel)
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            r.enabled = visivel;
    }

    // ---------------- ENTRADA ----------------

    void IniciarEntrada()
    {
        fase = Fase.Andando;

        bool chegouIgnorado;
        Vector3 d = CalcularDirecao(out chegouIgnorado);
        if (d.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(d);
            ultimaDirecao = d;
        }

        AnimacaoAndando();
        Debug.Log(gameObject.name + " entrando | rodada " + rodada);

        if (pontoDestino == null && !usarFisica)
            Debug.LogWarning("Sem 'Ponto Destino': com a física desligada o cliente não para ao tocar no balcão. Preencha o Ponto Destino.");
    }

    Vector3 CalcularDirecao(out bool chegou)
    {
        chegou = false;

        Transform alvo = (fase == Fase.Saindo) ? pontoSaida : pontoDestino;
        if (alvo != null)
        {
            Vector3 d = alvo.position - rb.position;
            d.y = 0f;
            if (d.magnitude <= distanciaChegada)
            {
                chegou = true;
                return Vector3.zero;
            }
            return d.normalized;
        }

        if (fase == Fase.Saindo)
            return direcaoSaidaSemPonto;

        Vector3 dir = direcao;
        dir.y = 0f;
        return dir.normalized;
    }

    void FixedUpdate()
    {
        if (fase != Fase.Andando && fase != Fase.Saindo) return;

        bool chegou;
        Vector3 dir = CalcularDirecao(out chegou);

        if (chegou)
        {
            if (fase == Fase.Andando) Parar();
            else ReiniciarCiclo(); // chegou na saída: volta para o início
            return;
        }

        if (dir.sqrMagnitude < 0.0001f) return;

        ultimaDirecao = dir;
        Vector3 novaPos = rb.position + dir * velocidade * Time.fixedDeltaTime;
        if (!usarFisica || travarAltura)
            novaPos.y = alturaInicial;
        rb.MovePosition(novaPos);

        rb.MoveRotation(Quaternion.RotateTowards(
            rb.rotation, Quaternion.LookRotation(dir), velocidadeGiro * Time.fixedDeltaTime));
    }

    void OnCollisionEnter(Collision colisao)
    {
        if (fase == Fase.Andando && EhBalcao(colisao.transform))
            Parar();
    }

    void OnTriggerEnter(Collider outro)
    {
        if (fase == Fase.Andando && EhBalcao(outro.transform))
            Parar();
    }

    bool EhBalcao(Transform t)
    {
        while (t != null)
        {
            if (t.CompareTag(tagBalcao)) return true;
            t = t.parent;
        }
        return false;
    }

    // ---------------- BALCÃO ----------------

    [ContextMenu("Testar Parar")]
    public void Parar()
    {
        if (fase != Fase.Andando) return;
        fase = Fase.Esperando;

        if (!rb.isKinematic)
            rb.linearVelocity = Vector3.zero; // Unity 6
        rb.isKinematic = true;

        AnimacaoParado();
        Debug.Log(gameObject.name + " parou no balcão.");

        FazerPedido();
        StartCoroutine(RotinaPedido());
    }

    [ContextMenu("Testar Finalizar Pedido")]
    public void FinalizarPedido()
    {
        pedidoFinalizado = true;
    }

    // Verdadeiro quando o cliente já deu meia volta e está indo embora.
    public bool JaSaiu
    {
        get { return fase == Fase.Saindo; }
    }

    // Verdadeiro enquanto o cliente está parado no balcão esperando o pedido.
    public bool AguardandoEntrega
    {
        get { return fase == Fase.Esperando && !pedidoFinalizado; }
    }

    // O jogador chama isto ao entregar o copo.
    public void ReceberItem()
    {
        if (!AguardandoEntrega) return;
        Debug.Log("[PEDIDO] " + gameObject.name + " recebeu o pedido. Obrigado!");
        pedidoFinalizado = true;
    }

    void FazerPedido()
    {
        Debug.Log("[PEDIDO] " + gameObject.name + " diz: " + pedido);

        if (textoPedido != null)
        {
            textoPedido.text = pedido;
            textoPedido.gameObject.SetActive(true);
        }
    }

    void EsconderPedido()
    {
        if (textoPedido != null)
            textoPedido.gameObject.SetActive(false);
    }

    IEnumerator RotinaPedido()
    {
        // 1) Espera no balcão
        float t = 0f;
        while (!pedidoFinalizado && (esperarChamada || t < tempoNoBalcao))
        {
            t += Time.deltaTime;
            yield return null;
        }

        // 2) Meia volta
        EsconderPedido();
        fase = Fase.Virando;
        VoltarAAnimacaoDeAndar();

        Vector3 dirSaida;
        if (pontoSaida != null)
        {
            dirSaida = pontoSaida.position - rb.position;
            dirSaida.y = 0f;
        }
        else
        {
            dirSaida = -ultimaDirecao;
        }
        if (dirSaida.sqrMagnitude < 0.0001f)
            dirSaida = -transform.forward;
        dirSaida.Normalize();
        direcaoSaidaSemPonto = dirSaida;

        Quaternion alvo = Quaternion.LookRotation(dirSaida);
        while (Quaternion.Angle(rb.rotation, alvo) > 0.5f)
        {
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, alvo, velocidadeGiro * Time.fixedDeltaTime));
            yield return new WaitForFixedUpdate();
        }
        rb.MoveRotation(alvo);

        // 3) Vai embora
        if (usarFisica)
            rb.isKinematic = false;
        fase = Fase.Saindo;
        Debug.Log(gameObject.name + " saindo.");

        if (tempoParaSumir > 0f)
            StartCoroutine(VoltarAoInicioPorTempo(rodada));
    }

    // Se passar o tempo andando e ele ainda não chegou na saída, volta para o início
    IEnumerator VoltarAoInicioPorTempo(int rodadaAtual)
    {
        yield return new WaitForSeconds(tempoParaSumir);
        if (rodada == rodadaAtual && fase == Fase.Saindo)
            ReiniciarCiclo();
    }

    // Volta ao ponto onde começou, zera tudo, libera a vez e entra no fim da fila
    void ReiniciarCiclo()
    {
        if (fase != Fase.Saindo) return;
        fase = Fase.NaFila;

        if (!rb.isKinematic)
            rb.linearVelocity = Vector3.zero;
        rb.position = posicaoInicial;
        rb.rotation = rotacaoInicial;
        transform.SetPositionAndRotation(posicaoInicial, rotacaoInicial);

        pedidoFinalizado = false;
        ultimaDirecao = Vector3.zero;
        direcaoSaidaSemPonto = Vector3.zero;
        EsconderPedido();
        PararClipParado();

        Debug.Log(gameObject.name + " voltou ao início.");

        // Libera a vez para o próximo cliente
        if (ocupante == this) ocupante = null;

        EntrarNaFila();
    }

    // ---------------- ANIMAÇÃO ----------------

    void Update()
    {
        if (tocandoClipParado && graph.IsValid() && animacaoParado != null)
        {
            if (clipPlayable.GetTime() >= animacaoParado.length)
                clipPlayable.SetTime(0);
        }
    }

    void LateUpdate()
    {
        if (fase != Fase.Esperando || animator == null || tocandoClipParado) return;
        if (!string.IsNullOrEmpty(parametroAndando)) return;
        if (string.IsNullOrEmpty(estadoParado)) return;
        if (!animator.HasState(0, Animator.StringToHash(estadoParado))) return;
        if (animator.IsInTransition(0)) return;

        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(estadoParado))
            animator.CrossFadeInFixedTime(estadoParado, 0.15f);
    }

    void VoltarAAnimacaoDeAndar()
    {
        PararClipParado();
        AnimacaoAndando();
    }

    void AnimacaoAndando()
    {
        if (animator == null) return;

        animator.speed = 1f;

        if (!string.IsNullOrEmpty(parametroAndando))
            animator.SetBool(parametroAndando, true);
        else if (!string.IsNullOrEmpty(estadoAndando))
            TrocarEstado(estadoAndando);
    }

    void AnimacaoParado()
    {
        if (animator == null) return;

        animator.speed = 1f;

        if (animacaoParado != null)
        {
            TocarClipParado();
            return;
        }

        if (!string.IsNullOrEmpty(parametroAndando))
        {
            animator.SetBool(parametroAndando, false);
            return;
        }

        if (!string.IsNullOrEmpty(estadoParado) && animator.HasState(0, Animator.StringToHash(estadoParado)))
        {
            animator.CrossFadeInFixedTime(estadoParado, 0.15f);
            return;
        }

        Debug.LogWarning("Nenhuma animação de parado configurada. Congelando a pose.");
        animator.speed = 0f;
    }

    void TrocarEstado(string nome)
    {
        int hash = Animator.StringToHash(nome);
        if (animator.HasState(0, hash))
            animator.CrossFadeInFixedTime(hash, 0.15f);
        else
            Debug.LogWarning("O estado '" + nome + "' não existe no Animator.");
    }

    void TocarClipParado()
    {
        PararClipParado();

        if (animator.runtimeAnimatorController != null)
        {
            controllerOriginal = animator.runtimeAnimatorController;
            animator.runtimeAnimatorController = null;
        }

        graph = PlayableGraph.Create("NPCParado");
        graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

        AnimationPlayableOutput saida = AnimationPlayableOutput.Create(graph, "Parado", animator);
        clipPlayable = AnimationClipPlayable.Create(graph, animacaoParado);
        saida.SetSourcePlayable(clipPlayable);

        graph.Play();
        tocandoClipParado = true;
    }

    void PararClipParado()
    {
        if (graph.IsValid())
            graph.Destroy();
        tocandoClipParado = false;

        if (controllerOriginal != null && animator != null)
        {
            animator.runtimeAnimatorController = controllerOriginal;
            controllerOriginal = null;
        }
    }

    void OnDestroy()
    {
        todos.Remove(this);
        if (ocupante == this) ocupante = null;
        PararClipParado();
    }
}