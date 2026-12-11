using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; // Necessário para reiniciar o jogo se quiser

public class StressMeterController : MonoBehaviour
{
    [Header("Configurações do Medidor")]
    [Range(0f, 100f)]
    public float currentStress = 0f;
    public float maxStress = 100f;

    [Header("Referências Visuais")]
    public Image emojiDisplayImage;
    public Sprite[] emojiSprites;
    public int currentLevel = 1;

    [Header("Sistema de Aviso (Próximo do Limite)")]
    public float warningThreshold = 80f; // Acima de 80% avisa sobre o gato
    public GameObject warningPanel;      // Painel ou texto de aviso na UI (ex: "Procure o gato!")
    public TextMeshProUGUI warningText;

    [Header("Tela de Game Over (Desmaio)")]
    public GameObject gameOverPanel;     // Painel de Game Over escuro na tela
    private bool isGameOver = false;

    void Start()
    {
        if (SceneManager.GetActiveScene().name != "Cafeteria_Working_20261126")
        {
            enabled = false;
            return;
        }

        if (warningPanel != null) warningPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        UpdateStressLevel();
    }

    public void AddStress(float amount)
    {
        if (isGameOver || ExpedienteState.Encerrado) return;

        currentStress = Mathf.Clamp(currentStress + amount, 0f, maxStress);
        UpdateStressLevel();

        // Verifica se chegou ao limite máximo (Game Over)
        if (currentStress >= maxStress)
        {
            TriggerGameOver();
        }
    }

    public void RemoveStress(float amount)
    {
        if (isGameOver) return;

        currentStress = Mathf.Clamp(currentStress - amount, 0f, maxStress);
        UpdateStressLevel();

        // Se o estresse baixar do limite de aviso, esconde o alerta
        if (currentStress < warningThreshold && warningPanel != null)
        {
            warningPanel.SetActive(false);
        }
    }

    void UpdateStressLevel()
    {
        float percentage = currentStress / maxStress;

        if (percentage <= 0.2f) SetLevel(1);
        else if (percentage <= 0.4f) SetLevel(2);
        else if (percentage <= 0.6f) SetLevel(3);
        else if (percentage <= 0.8f) SetLevel(4);
        else SetLevel(5);

        // --- Checagem de Alerta (Próximo do Limite) ---
        if (currentStress >= warningThreshold && currentStress < maxStress)
        {
            ShowWarning();
        }
    }

    void SetLevel(int level)
    {
        currentLevel = level;

        if (emojiSprites != null && emojiSprites.Length >= 5)
        {
            if (emojiDisplayImage != null)
                emojiDisplayImage.sprite = emojiSprites[currentLevel - 1];
        }
    }

    // Exibe o aviso para o jogador recorrer ao gato
    void ShowWarning()
    {
        if (warningPanel != null)
        {
            warningPanel.SetActive(true);
            if (warningText != null)
            {
                warningText.text = "Ei! Se acalme um pouco, lembre-se que o Café está ai com você!";
            }
        }
        Debug.Log("AVISO: Estresse alto! Procure o gato para abaixar a barra.");
    }

    // Aciona a tela de Game Over quando a barra estoura
    // Aciona a tela de Game Over quando a barra estoura
    void TriggerGameOver()
    {
        isGameOver = true;
        ExpedienteState.AtivarGameOver();
        Debug.Log("GAME OVER: A barista desmaiou de tanto estresse!");

        // --- CORREÇÃO: Garante que o aviso some e o Game Over apareça limpo ---
        if (warningPanel != null)
        {
            warningPanel.SetActive(false); // Desliga o aviso para não tampar a tela
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Libera o cursor do mouse para o jogador conseguir clicar em reiniciar
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Pausa o tempo do jogo
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Restaura o tempo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}