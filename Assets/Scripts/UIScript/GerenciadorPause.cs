
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GerenciadorPause : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject painelPause;
    public GameObject painelOpcoes;

    [Header("Animações")]
    public CanvasGroup grupoPause;
    public CanvasGroup grupoOpcoes;
    public CanvasGroup overlayPauseGroup;

    [Header("Configuração")]
    public string nomeCenaMenu = "MenuInicial";
    public float duracaoTransicao = 0.4f;

    private bool pausado = false;
    private bool transicionando = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (painelPause != null) painelPause.SetActive(false);
        if (painelOpcoes != null) painelOpcoes.SetActive(false);
        if (overlayPauseGroup != null) overlayPauseGroup.gameObject.SetActive(false);

        if (grupoPause != null) grupoPause.alpha = 0f;
        if (grupoOpcoes != null) grupoOpcoes.alpha = 0f;
        if (overlayPauseGroup != null) overlayPauseGroup.alpha = 0f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P) && !transicionando)
        {
            if (pausado)
            {
                Continuar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Pausar()
    {
        if (transicionando || pausado || ExpedienteState.Bloqueado)
            return;

        StartCoroutine(AbrirPauseAnimado());
    }

    IEnumerator AbrirPauseAnimado()
    {
        transicionando = true;
        pausado = true;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        overlayPauseGroup.gameObject.SetActive(true);
        painelPause.SetActive(true);
        painelOpcoes.SetActive(false);

        overlayPauseGroup.alpha = 0f;
        grupoPause.alpha = 0f;

        grupoPause.interactable = false;
        grupoPause.blocksRaycasts = false;

        yield return StartCoroutine(
            FadeGroups(overlayPauseGroup, 1f, grupoPause, 1f)
        );

        grupoPause.interactable = true;
        grupoPause.blocksRaycasts = true;

        transicionando = false;
    }

    public void AbrirOpcoes()
    {
        if (transicionando)
            return;

        StartCoroutine(AbrirOpcoesAnimado());
    }

    IEnumerator AbrirOpcoesAnimado()
    {
        transicionando = true;

        grupoPause.interactable = false;
        grupoPause.blocksRaycasts = false;

        yield return StartCoroutine(
            FadeGroups(grupoPause, 0f, null, 0f)
        );

        painelPause.SetActive(false);

        painelOpcoes.SetActive(true);
        grupoOpcoes.alpha = 0f;

        yield return StartCoroutine(
            FadeGroups(grupoOpcoes, 1f, null, 0f)
        );

        grupoOpcoes.interactable = true;
        grupoOpcoes.blocksRaycasts = true;

        transicionando = false;
    }

    public void VoltarPause()
    {
        if (transicionando)
            return;

        StartCoroutine(VoltarPauseAnimado());
    }

    IEnumerator VoltarPauseAnimado()
    {
        transicionando = true;

        grupoOpcoes.interactable = false;
        grupoOpcoes.blocksRaycasts = false;

        yield return StartCoroutine(
            FadeGroups(grupoOpcoes, 0f, null, 0f)
        );

        painelOpcoes.SetActive(false);

        painelPause.SetActive(true);
        grupoPause.alpha = 0f;

        yield return StartCoroutine(
            FadeGroups(grupoPause, 1f, null, 0f)
        );

        grupoPause.interactable = true;
        grupoPause.blocksRaycasts = true;

        transicionando = false;
    }

    public void Continuar()
    {
        if (transicionando || !pausado)
            return;

        StartCoroutine(FecharPauseAnimado());
    }

    IEnumerator FecharPauseAnimado()
    {
        transicionando = true;

        CanvasGroup telaAtual = painelOpcoes.activeSelf
            ? grupoOpcoes
            : grupoPause;

        telaAtual.interactable = false;
        telaAtual.blocksRaycasts = false;

        yield return StartCoroutine(
            FadeGroups(telaAtual, 0f, overlayPauseGroup, 0f)
        );

        painelPause.SetActive(false);
        painelOpcoes.SetActive(false);
        overlayPauseGroup.gameObject.SetActive(false);

        Time.timeScale = 1f;
        pausado = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        transicionando = false;
    }

    public void VoltarMenu()
    {
        if (transicionando)
            return;

        StartCoroutine(VoltarMenuAnimado());
    }

    IEnumerator VoltarMenuAnimado()
    {
        transicionando = true;

        CanvasGroup telaAtual = painelOpcoes.activeSelf
            ? grupoOpcoes
            : grupoPause;

        telaAtual.interactable = false;
        telaAtual.blocksRaycasts = false;

        yield return StartCoroutine(
            FadeGroups(telaAtual, 0f, overlayPauseGroup, 0f)
        );

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(nomeCenaMenu);
    }

    public void SairJogo()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }

    IEnumerator FadeGroups(
        CanvasGroup primeiro,
        float destinoPrimeiro,
        CanvasGroup segundo,
        float destinoSegundo)
    {
        float inicioPrimeiro = primeiro.alpha;
        float inicioSegundo = segundo != null ? segundo.alpha : 0f;

        float tempo = 0f;

        while (tempo < duracaoTransicao)
        {
            tempo += Time.unscaledDeltaTime;

            float progresso = Mathf.Clamp01(
                tempo / duracaoTransicao
            );

            primeiro.alpha = Mathf.Lerp(
                inicioPrimeiro,
                destinoPrimeiro,
                progresso
            );

            if (segundo != null)
            {
                segundo.alpha = Mathf.Lerp(
                    inicioSegundo,
                    destinoSegundo,
                    progresso
                );
            }

            yield return null;
        }

        primeiro.alpha = destinoPrimeiro;

        if (segundo != null)
            segundo.alpha = destinoSegundo;
    }
}
    