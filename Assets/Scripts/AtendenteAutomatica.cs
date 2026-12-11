using System.Collections;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Coloque este script no Player (objeto raiz).
// Quando um cliente faz o pedido, ela vai até o copo, pega, leva ao cliente,
// entrega e volta ao lugar onde começou. Tudo sozinha, sem teclado.
public class AtendenteAutomatica : MonoBehaviour
{
    [Header("Copo")]
    public Transform copo;      // arraste aqui o copo (soloCup)
    public Transform pontoMao;  // opcional: objeto vazio na mão dela

    // Desmarque para ela NÃO levar o copo na mão: o copo some da pia quando ela
    // o pega e aparece em cima do balcão (em "Ponto Copo No Balcao") quando ela chega.
    public bool levarNaMao = true;
    public Transform pontoCopoNoBalcao;   // um Empty em cima do balcão, onde o copo aparece
    public float tempoCopoNoBalcao = 2f;  // quanto tempo o copo fica no balcão antes de sumir/voltar à pia

    // Marcado: depois da entrega o copo SOME e só reaparece na pia no próximo pedido.
    // Desmarcado: o copo volta para a pia e continua visível (comportamento antigo).
    public bool copoSomeAposEntrega = true;

    // Tempo total do atendimento: do momento em que ela vê o cliente esperando até
    // colocar o copo no balcão. Use o mesmo valor (ou um pouco menor) do
    // "Tempo No Balcao" do cliente.
    public float tempoTotalAtendimento = 25f;

    [Header("Lugares (objetos vazios no chão)")]
    public Transform pontoCopo;     // onde ela fica para pegar o copo (perto da pia)
    public Transform pontoEntrega;  // onde ela fica para entregar (atrás do balcão, de frente para o cliente)

    [Header("Movimento")]
    public float velocidade = 3f;
    public float velocidadeGiro = 360f;   // graus por segundo
    public float distanciaChegada = 0.2f;
    // Se ela andar de lado ou de costas, teste 90, -90 ou 180 aqui.
    public float ajusteRotacaoY = 0f;
    public bool voltarAoLugarInicial = true;

    [Header("Tempos (segundos)")]
    public float tempoAntesDeIr = 1f;
    public float tempoNaPia = 10f;   // quanto tempo ela fica na pia preparando antes de pegar o copo
    public float tempoPegar = 0.5f;
    public float tempoEntregar = 0.5f;

    // Usada só se "Ponto Entrega" estiver vazio: ela para a esta distância do cliente.
    public float distanciaDoCliente = 1.5f;

    [Header("Animação")]
    public Animator animator;               // se vazio, procura nela mesma ou nos filhos
    public AnimationClip animacaoAndando;   // clip de andar (do arquivo da jogadora andando)
    public AnimationClip animacaoParado;    // clip de ficar parada (do arquivo da jogadora parada)

    private enum Anim { Nenhuma, Andando, Parado }
    private Anim animAtual = Anim.Nenhuma;
    private PlayableGraph graph;
    private AnimationClipPlayable clipPlayable;
    private AnimationClip clipAtual;

    private Vector3 posInicial;
    private Quaternion rotInicial;

    // Onde o copo volta depois da entrega (a pia)
    private Transform copoPaiOriginal;
    private Vector3 copoPosOriginal;
    private Quaternion copoRotOriginal;

    IEnumerator Start()
    {
        posInicial = transform.position;
        rotInicial = transform.rotation;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        // Quem move a personagem é o script, não a animação (evita andar torto e "voltar" no loop)
        if (animator != null)
            animator.applyRootMotion = false;

        // As animações são tocadas direto pelo script, então desliga o controller do Animator
        if (animator != null && (animacaoAndando != null || animacaoParado != null))
            animator.runtimeAnimatorController = null;

        Animar(Anim.Parado);

        if (copo == null || pontoCopo == null)
        {
            Debug.LogWarning("AtendenteAutomatica: preencha os campos 'Copo' e 'Ponto Copo'.");
            yield break;
        }

        copoPaiOriginal = copo.parent;
        copoPosOriginal = copo.position;
        copoRotOriginal = copo.rotation;

        while (true)
        {
            // Espera um cliente que já fez o pedido
            NPCAndarEParar cliente = AcharClienteEsperando();
            if (cliente == null)
            {
                yield return new WaitForSeconds(0.2f);
                continue;
            }

            // Garante que o copo está visível na pia para este pedido
            // (ele pode ter sumido depois da entrega anterior)
            copo.gameObject.SetActive(true);

            float inicioAtendimento = Time.time;

            // O cliente só vai embora depois da entrega (não pelo cronômetro dele).
            // Assim o copo sempre chega ao balcão antes de ele sair.
            cliente.esperarChamada = true;

            Debug.Log("[ATENDENTE] Cliente esperando o pedido. Indo buscar o copo.");
            yield return new WaitForSeconds(tempoAntesDeIr);

            // 1) Vai até a pia, fica um tempo preparando e pega o copo
            yield return IrAte(pontoCopo, distanciaChegada);
            yield return new WaitForSeconds(tempoNaPia);
            yield return new WaitForSeconds(tempoPegar);
            PegarCopo();

            // 2) Leva até o cliente
            if (pontoEntrega != null)
                yield return IrAte(pontoEntrega, distanciaChegada);
            else if (cliente != null)
                yield return IrAte(cliente.transform, distanciaDoCliente);
            yield return new WaitForSeconds(tempoEntregar);

            // 3) Fica no balcão até completar o tempo total do atendimento
            while (cliente != null && cliente.AguardandoEntrega
                   && Time.time - inicioAtendimento < tempoTotalAtendimento)
                yield return null;

            // 4) No final: coloca o copo no balcão, ele fica um instante, some,
            //    e só então o cliente recebe o pedido e vai embora
            ColocarCopoNoBalcao();
            yield return new WaitForSeconds(tempoCopoNoBalcao);

            // Se "copoSomeAposEntrega" estiver marcado, o copo volta para a pia escondido
            DevolverCopo(!copoSomeAposEntrega);

            if (cliente != null && cliente.AguardandoEntrega)
            {
                cliente.ReceberItem();
                Debug.Log("[ATENDENTE] Copo entregue.");
            }
            else
            {
                Debug.Log("[ATENDENTE] O cliente já foi embora antes da entrega.");
            }

            // 5) Volta para o lugar inicial
            if (voltarAoLugarInicial)
            {
                yield return IrAtePosicao(posInicial, 0.05f);

                while (Quaternion.Angle(transform.rotation, rotInicial) > 1f)
                {
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, rotInicial, velocidadeGiro * Time.deltaTime);
                    yield return null;
                }
            }
        }
    }

    NPCAndarEParar AcharClienteEsperando()
    {
        NPCAndarEParar[] clientes = FindObjectsByType<NPCAndarEParar>();
        NPCAndarEParar melhor = null;
        float menor = float.MaxValue;

        foreach (NPCAndarEParar c in clientes)
        {
            // AguardandoEntrega só fica true depois que o cliente parou no balcão e
            // fez o pedido (a mensagem [PEDIDO] no Console). Antes disso ela não sai do lugar.
            if (!c.AguardandoEntrega) continue;

            float d = Vector3.Distance(transform.position, c.transform.position);
            if (d < menor)
            {
                menor = d;
                melhor = c;
            }
        }
        return melhor;
    }

    IEnumerator IrAte(Transform alvo, float parada)
    {
        if (alvo == null) yield break;
        while (alvo != null && !Passo(alvo.position, parada))
            yield return null;
        Animar(Anim.Parado);
    }

    IEnumerator IrAtePosicao(Vector3 alvo, float parada)
    {
        while (!Passo(alvo, parada))
            yield return null;
        Animar(Anim.Parado);
    }

    // Dá um passo em direção ao alvo (na horizontal). Retorna true quando chegou.
    bool Passo(Vector3 alvo, float parada)
    {
        Vector3 d = alvo - transform.position;
        d.y = 0f; // mantém a altura dela
        float distancia = d.magnitude;

        if (distancia <= parada) return true;

        Animar(Anim.Andando);

        Vector3 dir = d / distancia;
        float passo = Mathf.Min(velocidade * Time.deltaTime, distancia);
        transform.position += dir * passo;

        Quaternion alvoRot = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, ajusteRotacaoY, 0f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, alvoRot, velocidadeGiro * Time.deltaTime);

        return false;
    }

    // Toca o clip de andar ou de ficar parada, direto, sem Animator Controller
    void Animar(Anim qual)
    {
        if (animator == null || qual == animAtual) return;

        AnimationClip clip = (qual == Anim.Andando) ? animacaoAndando : animacaoParado;
        if (clip == null) return; // clip não configurado: não faz nada

        animAtual = qual;
        clipAtual = clip;

        if (graph.IsValid())
            graph.Destroy();

        graph = PlayableGraph.Create("Atendente");
        graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

        AnimationPlayableOutput saida = AnimationPlayableOutput.Create(graph, "Anim", animator);
        clipPlayable = AnimationClipPlayable.Create(graph, clip);
        saida.SetSourcePlayable(clipPlayable);

        graph.Play();
    }

    // Mantém o clip repetindo (loop)
    void Update()
    {
        if (graph.IsValid() && clipAtual != null && clipPlayable.GetTime() >= clipAtual.length)
            clipPlayable.SetTime(0);
    }

    void OnDestroy()
    {
        if (graph.IsValid())
            graph.Destroy();
    }

    void PegarCopo()
    {
        // Sem levar na mão: o copo some da pia e reaparece no balcão na hora da entrega
        if (!levarNaMao)
        {
            // Desliga a física ANTES de desativar o objeto
            // (GetComponentsInChildren não encontra nada em objeto desativado)
            DefinirFisicaDoCopo(false);
            copo.gameObject.SetActive(false);
            Debug.Log("[ATENDENTE] Pegou o copo.");
            return;
        }

        DefinirFisicaDoCopo(false);

        copo.SetParent(pontoMao != null ? pontoMao : transform);
        if (pontoMao != null)
        {
            copo.localPosition = Vector3.zero;
            copo.localRotation = Quaternion.identity;
        }
        else
        {
            copo.localPosition = new Vector3(0f, 1f, 0.5f); // à frente dela
        }

        Debug.Log("[ATENDENTE] Pegou o copo.");
    }

    // Faz o copo aparecer em cima do balcão
    void ColocarCopoNoBalcao()
    {
        // Se estava na mão, solta o copo (a física continua desligada enquanto ele está no balcão)
        copo.SetParent(copoPaiOriginal);

        if (pontoCopoNoBalcao != null)
            copo.position = pontoCopoNoBalcao.position;
        else
            Debug.LogWarning("AtendenteAutomatica: preencha 'Ponto Copo No Balcao' para o copo aparecer no balcão.");

        copo.gameObject.SetActive(true);
    }

    // Devolve o copo para a pia. "visivel" define se ele fica aparecendo ou escondido
    // até o próximo pedido.
    void DevolverCopo(bool visivel)
    {
        copo.gameObject.SetActive(true); // precisa estar ativo para a física ser religada
        copo.SetParent(copoPaiOriginal);
        copo.SetPositionAndRotation(copoPosOriginal, copoRotOriginal);
        DefinirFisicaDoCopo(true);
        copo.gameObject.SetActive(visivel);
    }

    // Enquanto o copo está na mão (ou escondido), desliga colliders e física dele
    void DefinirFisicaDoCopo(bool ligada)
    {
        foreach (Collider col in copo.GetComponentsInChildren<Collider>(true))
            col.enabled = ligada;

        Rigidbody rbCopo = copo.GetComponent<Rigidbody>();
        if (rbCopo != null)
            rbCopo.isKinematic = !ligada;
    }
}