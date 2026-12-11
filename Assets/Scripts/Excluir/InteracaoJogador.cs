using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Coloque este script no Player.
// E perto do copo = pega o copo. E perto do cliente que espera o pedido = entrega.
public class InteracaoJogador : MonoBehaviour
{
    [Header("Copo")]
    public Transform copo;        // arraste aqui o copo que está na pia
    public Transform pontoMao;    // opcional: objeto vazio na mão do jogador

    [Header("Interação")]
    public float distanciaInteracao = 2f; // aumente se o balcão for largo

    private bool segurandoCopo = false;
    private bool avisouTeclado = false;

    // Onde o copo volta depois da entrega (a pia)
    private Transform paiOriginal;
    private Vector3 posOriginal;
    private Quaternion rotOriginal;

    void Start()
    {
        if (copo == null)
        {
            Debug.LogWarning("InteracaoJogador: arraste o copo para o campo 'Copo'.");
            return;
        }

        paiOriginal = copo.parent;
        posOriginal = copo.position;
        rotOriginal = copo.rotation;
    }

    void Update()
    {
        if (!TeclaEApertada()) return;

        Debug.Log("E apertado. Segurando o copo: " + segurandoCopo);

        if (!segurandoCopo) TentarPegarCopo();
        else TentarEntregarCopo();
    }

    // Funciona com o Input System novo e com o antigo
    bool TeclaEApertada()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null)
        {
            if (!avisouTeclado)
            {
                Debug.LogWarning("InteracaoJogador: nenhum teclado encontrado.");
                avisouTeclado = true;
            }
            return false;
        }
        return Keyboard.current.eKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.E);
#else
        return false;
#endif
    }

    void TentarPegarCopo()
    {
        if (copo == null) return;

        float d = Vector3.Distance(transform.position, copo.position);
        if (d > distanciaInteracao)
        {
            Debug.Log("Chegue mais perto do copo e aperte E. (distância: " + d.ToString("F1") + ")");
            return;
        }

        segurandoCopo = true;
        DefinirFisicaDoCopo(false);

        copo.SetParent(pontoMao != null ? pontoMao : transform);
        if (pontoMao != null)
        {
            copo.localPosition = Vector3.zero;
            copo.localRotation = Quaternion.identity;
        }
        else
        {
            copo.localPosition = new Vector3(0f, 1f, 0.5f); // à frente do jogador
        }

        Debug.Log("Pegou o copo.");
    }

    void TentarEntregarCopo()
    {
        NPCAndarEParar[] clientes = FindObjectsByType<NPCAndarEParar>();

        NPCAndarEParar maisPerto = null;
        float menor = distanciaInteracao;

        foreach (NPCAndarEParar c in clientes)
        {
            if (!c.AguardandoEntrega) continue;

            float d = Vector3.Distance(transform.position, c.transform.position);
            if (d <= menor)
            {
                menor = d;
                maisPerto = c;
            }
        }

        if (maisPerto == null)
        {
            Debug.Log("Nenhum cliente esperando por perto. Vá até ele e aperte E.");
            return;
        }

        maisPerto.ReceberItem();

        // Devolve o copo para a pia, pronto para o próximo cliente
        copo.SetParent(paiOriginal);
        copo.SetPositionAndRotation(posOriginal, rotOriginal);
        DefinirFisicaDoCopo(true);
        segurandoCopo = false;

        Debug.Log("Copo entregue.");
    }

    // Enquanto o copo está na mão, desliga colliders e física dele para não empurrar o jogador
    void DefinirFisicaDoCopo(bool ligada)
    {
        foreach (Collider col in copo.GetComponentsInChildren<Collider>())
            col.enabled = ligada;

        Rigidbody rbCopo = copo.GetComponent<Rigidbody>();
        if (rbCopo != null)
            rbCopo.isKinematic = !ligada;
    }
}