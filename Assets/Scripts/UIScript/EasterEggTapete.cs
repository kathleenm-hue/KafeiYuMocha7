using System.Collections;
using UnityEngine;
using TMPro;


public class EasterEggTapete : MonoBehaviour
{
    [Header("Objetos")]
    [SerializeField] private Camera cameraJogador;
    [SerializeField] private Transform tapete;
    [SerializeField] private Collider colliderTapete;
    [SerializeField] private Collider colliderCarta;


    [Header("Interface")]
    [SerializeField] private TMP_Text mensagemTapete;
    [SerializeField] private GameObject painelCarta;
    [SerializeField] private TMP_Text textoCarta;


    [Header("Distância de interação")]
    [SerializeField] private float distanciaAtivacao = 2.5f;
    [SerializeField] private float distanciaSaida = 3f;


    [Header("Movimento do tapete")]
    [SerializeField]
    private Vector3 deslocamentoTapete =
        new Vector3(0.8f, 0f, 0f);


    [SerializeField] private float duracaoAnimacao = 0.5f;


    private Vector3 posicaoInicial;
    private bool tapeteAberto;
    private bool animando;
    private bool lendoCarta;
    private bool pertoTapete;
    private bool pertoCarta;


    void Start()
    {
        if (cameraJogador == null)
            cameraJogador = Camera.main;


        if (tapete != null)
            posicaoInicial = tapete.localPosition;


        if (colliderTapete == null && tapete != null)
            colliderTapete = tapete.GetComponent<Collider>();


        if (painelCarta != null)
            painelCarta.SetActive(false);


        if (mensagemTapete != null)
            mensagemTapete.gameObject.SetActive(false);


        if (textoCarta != null)
        {
            textoCarta.text =
                "AVISO IMPORTANTE\n\n" +
                "Você realmente levantou o tapete procurando um segredo?\n\n" +
                "Parabéns! Você encontrou absolutamente nada de útil.\n\n" +
                "Agora vai trabalhar, Meilin. O Chefe Lóng não vai esperar para sempre.\n\n" +
                "— Equipe de Desenvolvimento Studios Faísca\n\n" +
                "Aperte E ou Esc para fechar.";
        }
    }


    void Update()
    {
        // Fecha a carta ao apertar E ou Esc.
        if (lendoCarta)
        {
            if (Input.GetKeyDown(KeyCode.E) ||
                Input.GetKeyDown(KeyCode.Escape))
            {
                FecharCarta();
            }


            return;
        }


        if (cameraJogador == null || animando)
        {
            EsconderMensagem();
            return;
        }


        // Detecta a proximidade do jogador.
        pertoTapete = VerificarProximidade(
            colliderTapete, pertoTapete
        );


        pertoCarta = VerificarProximidade(
            colliderCarta, pertoCarta
        );


        bool mostrarTapete = !tapeteAberto && pertoTapete;
        bool mostrarCarta = tapeteAberto && pertoCarta;


        // Exibe a mensagem de interação.
        if (mensagemTapete != null)
        {
            mensagemTapete.gameObject.SetActive(
                mostrarTapete || mostrarCarta
            );


            if (mostrarTapete)
            {
                mensagemTapete.text =
                    "Aperte E para afastar o tapete.";
            }
            else if (mostrarCarta)
            {
                mensagemTapete.text =
                    "Aperte E para ler a carta.";
            }
        }


        // Interação com o tapete e a carta.
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (mostrarTapete)
            {
                StartCoroutine(AfastarTapete());
            }
            else if (mostrarCarta)
            {
                AbrirCarta();
            }
        }
    }


    bool VerificarProximidade(Collider col, bool estavaPerto)
    {
        if (col == null || cameraJogador == null)
            return false;


        Vector3 pontoProximo = col.ClosestPoint(
            cameraJogador.transform.position
        );


        float distancia = Vector3.Distance(
            cameraJogador.transform.position,
            pontoProximo
        );


        // Margem para a mensagem não ficar piscando.
        float limite = estavaPerto
            ? Mathf.Max(distanciaAtivacao, distanciaSaida)
            : distanciaAtivacao;


        return distancia <= limite;
    }


    IEnumerator AfastarTapete()
    {
        if (tapete == null)
            yield break;


        animando = true;
        EsconderMensagem();


        Vector3 inicio = tapete.localPosition;
        Vector3 destino =
            posicaoInicial + deslocamentoTapete;


        float tempo = 0f;
        float duracao = Mathf.Max(0.01f, duracaoAnimacao);


        // Anima o tapete para revelar a carta.
        while (tempo < duracao)
        {
            tempo += Time.deltaTime;


            float progresso = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01(tempo / duracao)
            );


            tapete.localPosition = Vector3.Lerp(
                inicio,
                destino,
                progresso
            );


            yield return null;
        }


        tapete.localPosition = destino;


        tapeteAberto = true;
        animando = false;


        Debug.Log("Tapete afastado! Carta encontrada.");
    }


    void AbrirCarta()
    {
        if (painelCarta == null)
            return;


        lendoCarta = true;
        EsconderMensagem();


        painelCarta.SetActive(true);


        Debug.Log("Carta secreta aberta!");
    }


    void FecharCarta()
    {
        lendoCarta = false;


        if (painelCarta != null)
            painelCarta.SetActive(false);
    }


    void EsconderMensagem()
    {
        if (mensagemTapete != null)
            mensagemTapete.gameObject.SetActive(false);
    }
}