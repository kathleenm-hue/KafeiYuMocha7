using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;


public class DialogueManager : MonoBehaviour
{
    [Header("Referências de UI")]
    public GameObject dialogueBoxPanel;   // Painel geral da caixa de diálogo
    public TextMeshProUGUI nameText;      // Texto do Nome do NPC/Jogador
    public TextMeshProUGUI dialogueText;  // Texto da fala
    public float typingSpeed = 0.04f;


    [Header("Referências de Escolhas")]
    public GameObject choicesPanel;       // Painel que agrupa os botões de escolha
    public Button[] choiceButtons;        // Array com os botões de escolha (ex: 2 ou 3 botões)
    public TextMeshProUGUI[] choiceTexts; // Textos de dentro de cada botão


    private string[] currentLines;
    private string[] currentSpeakers;     // Nomes correspondentes a cada fala
    private int index;
    private bool isTyping = false;

    // Controle para saber se estamos esperando o jogador escolher uma opção
    private bool waitingForChoice = false;


    void Start()
    {
        if (dialogueBoxPanel != null)
            dialogueBoxPanel.SetActive(false);

        if (choicesPanel != null)
            choicesPanel.SetActive(false);
    }


    void Update()
    {
        // Se estiver esperando o jogador clicar em uma escolha, não deixa avançar pelo Espaço/Mouse
        if (waitingForChoice) return;


        // Pressionar Espaço ou Botão Esquerdo avança o diálogo se não estiver digitando
        if (dialogueBoxPanel.activeSelf && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            NextLine();
        }
    }


    // Inicia o diálogo recebendo tanto as falas quanto os nomes de quem fala
    public void StartDialogue(string[] lines, string[] speakers)
    {
        currentLines = lines;
        currentSpeakers = speakers;
        index = 0;

        dialogueBoxPanel.SetActive(true);
        choicesPanel.SetActive(false);

        StartCoroutine(TypeLine());
    }


    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.text = "";

        // Define o nome de quem está falando na linha atual
        if (nameText != null && currentSpeakers != null && index < currentSpeakers.Length)
        {
            nameText.text = currentSpeakers[index];
        }


        foreach (char letter in currentLines[index].ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }


        isTyping = false;
    }


    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = currentLines[index];
            isTyping = false;
            return;
        }


        if (index < currentLines.Length - 1)
        {
            index++;
            StartCoroutine(TypeLine());
        }
        else
        {
            // Fim do diálogo
            CloseDialogue();
        }
    }


    // --- SISTEMA DE ESCOLHAS ---


    // Chame este método quando quiser apresentar opções ao jogador
    public void ShowChoices(string[] options, System.Action[] onChoiceSelected)
    {
        waitingForChoice = true;
        dialogueBoxPanel.SetActive(false); // Oculta a caixa normal ou mantém se preferir
        choicesPanel.SetActive(true);


        // Configura cada botão com base nas opções passadas
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (i < options.Length)
            {
                choiceButtons[i].gameObject.SetActive(true);
                choiceTexts[i].text = options[i];


                // Limpa eventos antigos e adiciona o clique da escolha
                int optionIndex = i; // Necessário para capturar corretamente no lambda
                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() => {
                    onChoiceSelected[optionIndex]?.Invoke();
                    CloseChoices();
                });
            }
            else
            {
                // Esconde botões que não estão sendo usados
                choiceButtons[i].gameObject.SetActive(false);
            }
        }
    }


    void CloseChoices()
    {
        choicesPanel.SetActive(false);
        waitingForChoice = false;
    }


    void CloseDialogue()
    {
        dialogueBoxPanel.SetActive(false);
        if (nameText != null) nameText.text = "";
        if (dialogueText != null) dialogueText.text = "";
    }
}