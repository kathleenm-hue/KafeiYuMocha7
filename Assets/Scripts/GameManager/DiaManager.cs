
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DiaManager : MonoBehaviour
{
    [Header("Configuração do expediente")]
    public string proximaCena = "";
    public int horaInicial = 8;
    public float duracaoDoDia = 600f;
    public float horasDeExpediente = 10f;

    [Header("Interface")]
    public TMP_Text textoTempo;
    public bool mostrarMensagemInicial = true;
    public string mensagemInicial = "Mova-se ou aperte E para iniciar";
    public int tamanhoFonteMensagem = 30;

    [Header("Encerramento")]
    public string mensagemFinal = "FIM DO EXPEDIENTE\n\nVolte para casa.";
    public float duracaoTelaEncerramento = 4f;

    private float tempoRestante;
    private float tempoEncerramento;

    private bool diaAcabou;
    private bool transicaoExecutada;
    private bool expedienteIniciado;

    private int diaAtual;

    public static bool ExpedienteEncerrado =>
        ExpedienteState.Encerrado;

    // Informações do expediente
    public float TempoRestante => tempoRestante;
    public int DiaAtual => diaAtual;
    public bool DiaEncerrado => diaAcabou;
    public bool ExpedienteIniciado => expedienteIniciado;

    // Progresso do expediente: 0 até 1
    public float ProgressoDia =>
        Mathf.Clamp01(
            1f - tempoRestante / Mathf.Max(1f, duracaoDoDia)
        );

    // Horário virtual do jogo
    public float HoraAtual =>
        horaInicial + ProgressoDia * horasDeExpediente;

    public int HoraInteira =>
        Mathf.FloorToInt(HoraAtual);

    public int MinutoAtual =>
        Mathf.Clamp(
            Mathf.FloorToInt((HoraAtual % 1f) * 60f),
            0, 59
        );

    public string HorarioFormatado =>
        HoraInteira.ToString("00") + ":" +
        MinutoAtual.ToString("00");

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void GarantirControlador()
    {
        if (SceneManager.GetActiveScene().name !=
            "Cafeteria_Working_20261126")
            return;

        if (FindAnyObjectByType<DiaManager>() != null)
            return;

        GameObject controlador = new GameObject("DiaManager");
        controlador.AddComponent<DiaManager>();
    }

    void Start()
    {
        Time.timeScale = 1f;

        ExpedienteState.Resetar();

        duracaoDoDia = Mathf.Max(1f, duracaoDoDia);
        horasDeExpediente = Mathf.Max(0f, horasDeExpediente);

        tempoRestante = duracaoDoDia;
        tempoEncerramento = 0f;

        diaAcabou = false;
        transicaoExecutada = false;
        expedienteIniciado = false;

        diaAtual = Mathf.Clamp(
            PlayerPrefs.GetInt("KafeiDiaAtual", 1),
            1, 5
        );

        AtualizarRelogio();

        Debug.Log(
            "[DIA] Dia " + diaAtual +
            "/5 aguardando inicio do expediente."
        );
    }

    void Update()
    {
        if (diaAcabou)
        {
            AtualizarEncerramento();
            return;
        }

        if (ExpedienteState.Bloqueado)
            return;

        // Aguarda o jogador iniciar o expediente
        if (!expedienteIniciado)
        {
            if (Time.timeScale <= 0f)
                return;

            if (
                Input.GetKeyDown(KeyCode.E) ||
                Input.GetMouseButtonDown(0) ||
                Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0f ||
                Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0f
            )
            {
                IniciarExpediente();
            }

            return;
        }

        // Cronômetro não avança durante a pausa
        if (Time.timeScale > 0f)
        {
            tempoRestante = Mathf.Max(
                0f,
                tempoRestante - Time.unscaledDeltaTime
            );
        }

        AtualizarRelogio();

        if (tempoRestante <= 0f)
            EncerrarExpediente();
    }

    public void IniciarExpediente()
    {
        if (
            expedienteIniciado ||
            diaAcabou ||
            ExpedienteState.Bloqueado
        )
            return;

        expedienteIniciado = true;

        Debug.Log(
            "[DIA] Expediente iniciado: dia " +
            diaAtual + "/5, " +
            duracaoDoDia + " segundos reais."
        );
    }

    void AtualizarRelogio()
    {
        if (textoTempo != null)
        {
            int total = Mathf.CeilToInt(tempoRestante);
            int min = total / 60;
            int seg = total % 60;

            textoTempo.text =
                min.ToString("00") + ":" +
                seg.ToString("00");
        }
    }

    void EncerrarExpediente()
    {
        if (diaAcabou)
            return;

        diaAcabou = true;

        tempoRestante = 0f;
        tempoEncerramento = 0f;

        AtualizarRelogio();

        ExpedienteState.Encerrar();

        Debug.Log(
            "[DIA] Dia " + diaAtual +
            "/5 encerrado; preparando a proxima etapa."
        );

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void AtualizarEncerramento()
    {
        if (transicaoExecutada)
            return;

        tempoEncerramento += Time.unscaledDeltaTime;

        if (tempoEncerramento >= duracaoTelaEncerramento)
        {
            transicaoExecutada = true;
            AvancarDia();
        }
    }

    void OnGUI()
    {
        // Mensagem inicial
        if (
            mostrarMensagemInicial &&
            !expedienteIniciado &&
            !diaAcabou
        )
        {
            GUIStyle hudStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = Mathf.Max(
                    tamanhoFonteMensagem,
                    Screen.height / 36
                ),
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };

            hudStyle.normal.textColor = Color.white;

            GUI.Label(
                new Rect(
                    24f,
                    20f,
                    Screen.width - 48f,
                    hudStyle.fontSize * 3f
                ),
                mensagemInicial,
                hudStyle
            );
        }

        if (!diaAcabou)
            return;

        // Tela de encerramento
        GUIStyle endStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Max(22, Screen.height / 24),
            fontStyle = FontStyle.Bold
        };

        endStyle.normal.textColor = Color.white;

        GUI.Box(
            new Rect(0, 0, Screen.width, Screen.height),
            GUIContent.none
        );

        string mensagem = diaAtual >= 5
            ? "FIM DO EXPEDIENTE\n\nVolte para casa.\n\nENCERRAMENTO FINAL"
            : mensagemFinal;

        GUI.Label(
            new Rect(
                Screen.width * 0.1f,
                Screen.height * 0.3f,
                Screen.width * 0.8f,
                Screen.height * 0.25f
            ),
            mensagem,
            endStyle
        );
    }

    void AvancarDia()
    {
        Time.timeScale = 1f;

        if (diaAtual >= 5)
        {
            PlayerPrefs.SetInt("KafeiDiaAtual", 1);
            PlayerPrefs.Save();

            ExpedienteState.AtivarGameOver();

            Debug.Log(
                "[DIA] Quinto dia concluido. " +
                "Expediente encerrado definitivamente."
            );

            return;
        }

        PlayerPrefs.SetInt(
            "KafeiDiaAtual",
            diaAtual + 1
        );

        PlayerPrefs.Save();

        Debug.Log(
            "[DIA] Avancando para o dia " +
            (diaAtual + 1) + "/5."
        );

        SceneManager.LoadScene(
            string.IsNullOrWhiteSpace(proximaCena)
                ? "Cafeteria_Working_20261126"
                : proximaCena
        );
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        ExpedienteState.Resetar();
    }
}

public static class ExpedienteState
{
    public static bool Encerrado { get; private set; }

    public static bool GameOver { get; private set; }

    public static bool Bloqueado =>
        Encerrado || GameOver;

    public static void Resetar()
    {
        Encerrado = false;
        GameOver = false;
    }

    public static void Encerrar()
    {
        Encerrado = true;
    }

    public static void AtivarGameOver()
    {
        GameOver = true;
    }
}
