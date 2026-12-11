
using System.Collections;
using UnityEngine;

public class WakeUpIntro : MonoBehaviour
{
    [Header("Palpebras")]
    public RectTransform palpebraCima;
    public RectTransform palpebraBaixo;

    [Header("Telefone")]
    public AudioSource toqueCelular;

    [Header("Controle do Jogador")]
    public MonoBehaviour scriptMovimento;
    public MonoBehaviour scriptCamera;

    [Header("Tempo da Introducao")]
    public float esperaToque = 0.5f;
    public float esperaAcordar = 0.5f;
    public float tempoAbrirOlhos = 1f;

    private Vector2 cimaFechada;
    private Vector2 baixoFechada;

    private Vector2 cimaAberta;
    private Vector2 baixoAberta;

    private Player jogador;

    void Awake()
    {
        // Configura o bloqueio antes do primeiro Update
        if (scriptMovimento != null)
        {
            jogador = scriptMovimento as Player;

            if (jogador != null)
            {
                jogador.bloquearControles = true;
                jogador.enabled = true;
            }
            else
            {
                Debug.LogWarning(
                    "Script Movimento deve receber o componente Player!"
                );
            }
        }

        // Bloqueia o controle do mouse durante a abertura
        if (scriptCamera != null)
        {
            scriptCamera.enabled = false;
        }
    }

    IEnumerator Start()
    {
        if (palpebraCima == null || palpebraBaixo == null)
        {
            Debug.LogError(
                "Configure as palpebras no Inspector!"
            );

            LiberarControles();
            yield break;
        }

        // Atualiza o Canvas
        Canvas.ForceUpdateCanvases();

        cimaFechada = Vector2.zero;
        baixoFechada = Vector2.zero;

        cimaAberta = new Vector2(
            0f,
            palpebraCima.rect.height + 5f
        );

        baixoAberta = new Vector2(
            0f,
            -palpebraBaixo.rect.height - 5f
        );

        // Olhos inicialmente fechados
        palpebraCima.gameObject.SetActive(true);
        palpebraBaixo.gameObject.SetActive(true);

        palpebraCima.anchoredPosition = cimaFechada;
        palpebraBaixo.anchoredPosition = baixoFechada;

        // Aguarda o toque do celular
        yield return new WaitForSeconds(esperaToque);

        // Celular comeca a tocar
        if (toqueCelular != null)
        {
            toqueCelular.Play();
        }

        yield return new WaitForSeconds(esperaAcordar);

        // Abre os olhos lentamente
        yield return AnimarOlhos(
            cimaAberta,
            baixoAberta,
            tempoAbrirOlhos
        );

        yield return new WaitForSeconds(0.3f);

        // Meilin pisca
        yield return AnimarOlhos(
            cimaFechada,
            baixoFechada,
            0.15f
        );

        yield return new WaitForSeconds(0.1f);

        // Abre os olhos novamente
        yield return AnimarOlhos(
            cimaAberta,
            baixoAberta,
            0.4f
        );

        // Remove as palpebras da tela
        palpebraCima.gameObject.SetActive(false);
        palpebraBaixo.gameObject.SetActive(false);

        // Libera o jogador
        LiberarControles();
    }

    void LiberarControles()
    {
        if (jogador != null)
        {
            jogador.bloquearControles = false;
        }

        if (scriptCamera != null)
        {
            scriptCamera.enabled = true;
        }

        Debug.Log("Introducao finalizada!");
    }

    IEnumerator AnimarOlhos(
        Vector2 destinoCima,
        Vector2 destinoBaixo,
        float duracao)
    {
        Vector2 inicioCima =
            palpebraCima.anchoredPosition;

        Vector2 inicioBaixo =
            palpebraBaixo.anchoredPosition;

        float tempo = 0f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            float t = Mathf.Clamp01(tempo / duracao);

            t = Mathf.SmoothStep(0f, 1f, t);

            palpebraCima.anchoredPosition =
                Vector2.Lerp(
                    inicioCima,
                    destinoCima,
                    t
                );

            palpebraBaixo.anchoredPosition =
                Vector2.Lerp(
                    inicioBaixo,
                    destinoBaixo,
                    t
                );

            yield return null;
        }

        palpebraCima.anchoredPosition = destinoCima;
        palpebraBaixo.anchoredPosition = destinoBaixo;
    }
}
