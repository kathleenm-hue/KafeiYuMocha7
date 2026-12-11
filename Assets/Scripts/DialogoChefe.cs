
using UnityEngine;
using TMPro;
using System.Collections;

public class DialogoChefe : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private GameObject painelDialogo;
    [SerializeField] private TMP_Text nomePersonagem;
    [SerializeField] private TMP_Text textoDialogo;

    [Header("Controles da Meilin")]
    [SerializeField] private MonoBehaviour controladorMovimento;
    [SerializeField] private MonoBehaviour controladorCamera;

    [Header("Celular")]
    [SerializeField] private PegarCelular celularEmUso;
    [SerializeField] private AudioSource toqueCelular;
    [SerializeField] private GameObject telaLigacao;

    [Header("Dublagem do Dialogo")]
    [SerializeField] private AudioSource audioDialogo;
    [SerializeField] private AudioClip[] audiosFalas;

    [Header("Novo objetivo")]
    [SerializeField] private ObjetivoMochila objetivoMochila;

    private bool dialogoAtivo;
    private bool finalizando;
    private bool movimentoEstavaAtivo;
    private bool cameraEstavaAtiva;
    private int indiceFala;

    private readonly string[] personagens =
    {
        "Chefe Lóng",
        "Meilin",
        "Chefe Lóng",
        "Meilin",
        "Chefe Lóng",
        "Chefe Lóng",
        "Meilin",
        "Chefe Lóng",
        "Meilin",
        "Chefe Lóng"
    };

    private readonly string[] falas =
    {
        "Bom dia, Meilin! Aqui é o Lóng, da cafeteria Kafei Yu Mocha.",

        "Bom dia! Tudo bem?",

        "Bem, bem... não muito. Mas vim te avisar que você passou na entrevista e está contratada! Só que eu queria te perguntar uma coisa: você conseguiria começar hoje mesmo? Acordei com muitas dores pelo corpo e não vou conseguir abrir a cafeteria.",

        "Claro, consigo começar sim! Mas o senhor vai conseguir me orientar sobre o trabalho?",

        "Lá você vai encontrar as instruções de tudo o que precisará fazer. Perto da bancada vai estar meu livro de receitas, onde você poderá acompanhar o preparo dos pedidos. Mas não se preocupe, às segundas-feiras a cafeteria costuma ser bem tranquila. Você vai conseguir!",

        "Bom trabalho! Vou acompanhar seu desempenho pelas câmeras de segurança e, depois do seu expediente, vou te ligar para passar seu feedback.",

        "Tudo bem... Acho que consigo. Muito obrigada pela oportunidade!",

        "Outra coisa... Por acaso, você tem alergia a gatos?",

        "Não, eu gosto de gatos!",

        "Tudo bem, então! Agora vou ao médico cuidar de mim. Deixei a chave dentro do vaso de plantas. Bom trabalho, Meilin!"
    };

    private void Start()
    {
        if (painelDialogo != null)
            painelDialogo.SetActive(false);
    }

    private void Update()
    {
        if (dialogoAtivo && !finalizando &&
            Input.GetKeyDown(KeyCode.F))
        {
            ProximaFala();
        }
    }

    public void IniciarDialogo()
    {
        if (dialogoAtivo || finalizando)
            return;

        dialogoAtivo = true;
        indiceFala = 0;

        if (toqueCelular != null)
            toqueCelular.Stop();

        if (controladorMovimento != null)
        {
            movimentoEstavaAtivo = controladorMovimento.enabled;
            controladorMovimento.enabled = false;
        }

        if (controladorCamera != null)
        {
            cameraEstavaAtiva = controladorCamera.enabled;
            controladorCamera.enabled = false;
        }

        if (painelDialogo != null)
            painelDialogo.SetActive(true);

        MostrarFala();
    }

    private void MostrarFala()
    {
        if (indiceFala >= falas.Length)
            return;

        if (nomePersonagem != null)
            nomePersonagem.text = personagens[indiceFala];

        if (textoDialogo != null)
            textoDialogo.text = falas[indiceFala];

        // Toca a dublagem correspondente a fala atual
        if (audioDialogo != null)
        {
            audioDialogo.Stop();
            audioDialogo.clip = null;

            if (audiosFalas != null &&
                indiceFala < audiosFalas.Length &&
                audiosFalas[indiceFala] != null)
            {
                audioDialogo.clip = audiosFalas[indiceFala];
                audioDialogo.Play();
            }
        }
    }

    private void ProximaFala()
    {
        if (audioDialogo != null)
            audioDialogo.Stop();

        indiceFala++;

        if (indiceFala < falas.Length)
        {
            MostrarFala();
        }
        else
        {
            StartCoroutine(FinalizarDialogo());
        }
    }

    private IEnumerator FinalizarDialogo()
    {
        if (finalizando)
            yield break;

        finalizando = true;
        dialogoAtivo = false;

        if (audioDialogo != null)
            audioDialogo.Stop();

        if (painelDialogo != null)
            painelDialogo.SetActive(false);

        if (telaLigacao != null)
            telaLigacao.SetActive(false);

        // Aguarda o celular voltar a mesa
        if (celularEmUso != null)
        {
            yield return StartCoroutine(
                celularEmUso.DevolverCelular()
            );
        }
        else
        {
            Debug.LogWarning(
                "Dialogo do chefe: o celular em uso nao foi configurado."
            );
        }

        if (controladorMovimento != null)
            controladorMovimento.enabled = movimentoEstavaAtivo;

        if (controladorCamera != null)
            controladorCamera.enabled = cameraEstavaAtiva;

        if (objetivoMochila != null)
        {
            objetivoMochila.MostrarObjetivo();
        }
        else
        {
            Debug.LogWarning(
                "Dialogo do chefe: o objetivo da mochila nao foi configurado."
            );
        }

        finalizando = false;

        Debug.Log(
            "Dialogo encerrado. Objetivo da mochila liberado."
        );
    }
}
