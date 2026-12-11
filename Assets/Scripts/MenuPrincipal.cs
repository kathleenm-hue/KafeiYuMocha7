
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    [Header("Painéis dos menus")]
    public GameObject menuPrincipal;
    public GameObject menuOpcoes;
    public GameObject menuCreditos;

    [Header("Cena inicial do jogo")]
    public string nomeCenaJogo;

    [Header("Transição dos menus")]
    [Min(0f)]
    public float duracaoFade = 0.2f;

    [Header("Animação dos botões")]
    public float escalaHover = 1.05f;
    public float escalaClique = 0.97f;
    public float velocidadeHover = 15f;

    [Header("Cores dos botões")]
    public Color corNormal = Color.white;
    public Color corHover = new Color32(214, 228, 184, 255);
    public Color corClique = new Color32(165, 179, 138, 255);
    public float duracaoCor = 0.15f;

    [Header("Sons dos botões")]
    public AudioSource audioSource;
    public AudioClip somHover;
    public AudioClip somClique;

    private GameObject painelAtual;
    private bool emTransicao;

    private class EstadoBotao
    {
        public Vector3 escalaOriginal;
        public Vector3 escalaAlvo;
        public bool mouseSobre;
    }

    private Dictionary<Button, EstadoBotao> botoes =
        new Dictionary<Button, EstadoBotao>();

    private void Start()
    {
        ConfigurarPainel(menuPrincipal, true);
        ConfigurarPainel(menuOpcoes, false);
        ConfigurarPainel(menuCreditos, false);

        painelAtual = menuPrincipal;

        ConfigurarBotoes(menuPrincipal);
        ConfigurarBotoes(menuOpcoes);
        ConfigurarBotoes(menuCreditos);
    }

    private void Update()
    {
        foreach (var item in botoes)
        {
            Button botao = item.Key;
            EstadoBotao estado = item.Value;

            if (botao == null)
                continue;

            if (!botao.gameObject.activeInHierarchy ||
                !botao.IsInteractable() || emTransicao)
            {
                estado.mouseSobre = false;
                estado.escalaAlvo = estado.escalaOriginal;
                botao.transform.localScale =
                    estado.escalaOriginal;

                continue;
            }

            botao.transform.localScale = Vector3.Lerp(
                botao.transform.localScale,
                estado.escalaAlvo,
                1f - Mathf.Exp(
                    -velocidadeHover * Time.unscaledDeltaTime
                )
            );
        }
    }

    private void ConfigurarBotoes(GameObject painel)
    {
        if (painel == null)
            return;

        Button[] listaBotoes =
            painel.GetComponentsInChildren<Button>(true);

        foreach (Button botao in listaBotoes)
        {
            if (botoes.ContainsKey(botao))
                continue;

            EstadoBotao estado = new EstadoBotao();

            estado.escalaOriginal =
                botao.transform.localScale;

            estado.escalaAlvo = estado.escalaOriginal;

            botoes.Add(botao, estado);

            // Configuração das cores
            botao.transition = Selectable.Transition.ColorTint;

            ColorBlock cores = botao.colors;

            cores.normalColor = corNormal;
            cores.highlightedColor = corHover;
            cores.pressedColor = corClique;
            cores.selectedColor = corNormal;
            cores.fadeDuration = duracaoCor;

            botao.colors = cores;

            // Configuração dos eventos do mouse
            EventTrigger trigger =
                botao.GetComponent<EventTrigger>();

            if (trigger == null)
                trigger = botao.gameObject.AddComponent<EventTrigger>();

            AdicionarEvento(
                trigger,
                EventTriggerType.PointerEnter,
                () => EntrarBotao(botao)
            );

            AdicionarEvento(
                trigger,
                EventTriggerType.PointerExit,
                () => SairBotao(botao)
            );

            AdicionarEvento(
                trigger,
                EventTriggerType.PointerDown,
                () => PressionarBotao(botao)
            );

            AdicionarEvento(
                trigger,
                EventTriggerType.PointerUp,
                () => SoltarBotao(botao)
            );

            botao.onClick.AddListener(
                () => TocarSom(somClique)
            );
        }
    }

    private void AdicionarEvento(
        EventTrigger trigger,
        EventTriggerType tipo,
        System.Action acao)
    {
        EventTrigger.Entry evento =
            new EventTrigger.Entry();

        evento.eventID = tipo;

        evento.callback.AddListener(
            (dados) => acao()
        );

        trigger.triggers.Add(evento);
    }

    private void EntrarBotao(Button botao)
    {
        if (emTransicao || !botao.IsInteractable())
            return;

        EstadoBotao estado = botoes[botao];

        estado.mouseSobre = true;

        estado.escalaAlvo =
            estado.escalaOriginal * escalaHover;

        TocarSom(somHover);
    }

    private void SairBotao(Button botao)
    {
        EstadoBotao estado = botoes[botao];

        estado.mouseSobre = false;
        estado.escalaAlvo = estado.escalaOriginal;
    }

    private void PressionarBotao(Button botao)
    {
        if (emTransicao || !botao.IsInteractable())
            return;

        EstadoBotao estado = botoes[botao];

        estado.escalaAlvo =
            estado.escalaOriginal * escalaClique;
    }

    private void SoltarBotao(Button botao)
    {
        EstadoBotao estado = botoes[botao];

        estado.escalaAlvo = estado.mouseSobre
            ? estado.escalaOriginal * escalaHover
            : estado.escalaOriginal;
    }

    private void TocarSom(AudioClip som)
    {
        if (audioSource != null && som != null)
            audioSource.PlayOneShot(som);
    }

    private void ConfigurarPainel(
        GameObject painel, bool visivel)
    {
        if (painel == null)
            return;

        CanvasGroup grupo =
            painel.GetComponent<CanvasGroup>();

        if (grupo == null)
            grupo = painel.AddComponent<CanvasGroup>();

        grupo.alpha = visivel ? 1f : 0f;
        grupo.interactable = visivel;
        grupo.blocksRaycasts = visivel;

        painel.SetActive(visivel);
    }

    public void AbrirMenuPrincipal()
    {
        TrocarPainel(menuPrincipal);
    }

    public void AbrirOpcoes()
    {
        TrocarPainel(menuOpcoes);
    }

    public void AbrirCreditos()
    {
        TrocarPainel(menuCreditos);
    }

    private void TrocarPainel(GameObject novoPainel)
    {
        if (emTransicao || novoPainel == painelAtual)
            return;

        if (novoPainel == null || painelAtual == null)
        {
            Debug.LogError(
                "Painel não configurado no MenuManager."
            );

            return;
        }

        StartCoroutine(Transicao(novoPainel));
    }

    private IEnumerator Transicao(GameObject novoPainel)
    {
        emTransicao = true;

        CanvasGroup grupoAtual =
            painelAtual.GetComponent<CanvasGroup>();

        CanvasGroup novoGrupo =
            novoPainel.GetComponent<CanvasGroup>();

        grupoAtual.interactable = false;
        grupoAtual.blocksRaycasts = false;

        novoGrupo.alpha = 0f;
        novoGrupo.interactable = false;
        novoGrupo.blocksRaycasts = false;

        yield return StartCoroutine(
            Fade(grupoAtual, grupoAtual.alpha, 0f)
        );

        painelAtual.SetActive(false);
        novoPainel.SetActive(true);

        yield return StartCoroutine(
            Fade(novoGrupo, 0f, 1f)
        );

        novoGrupo.interactable = true;
        novoGrupo.blocksRaycasts = true;

        painelAtual = novoPainel;

        emTransicao = false;
    }

    private IEnumerator Fade(
        CanvasGroup grupo,
        float inicio,
        float fim)
    {
        float tempo = 0f;

        while (tempo < duracaoFade)
        {
            tempo += Time.unscaledDeltaTime;

            float progresso = Mathf.Clamp01(
                tempo / duracaoFade
            );

            grupo.alpha = Mathf.SmoothStep(
                inicio, fim, progresso
            );

            yield return null;
        }

        grupo.alpha = fim;
    }

    public void Jogar()
    {
        if (emTransicao)
            return;

        Time.timeScale = 1f;

        SceneManager.LoadScene(nomeCenaJogo);
    }

    public void Sair()
    {
        if (emTransicao)
            return;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
