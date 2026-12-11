using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Créditos : MonoBehaviour
{
    public GameObject telaCredito;

   

    public TMP_Text participantes;
    public TMP_Text alexya;
    public TMP_Text artur;
    public TMP_Text carlos;
    public TMP_Text guilherme;
    public TMP_Text kathleen;
    public TMP_Text murilo;
    public TMP_Text agradecimento;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IniciarCrédito();
    }

    // Update is called once per frame
    void Update()
    {
        // Neste código, ao clicar a tecla irá ir para cena do menu,
        // a cena créditos no menu é ativada por meio de um botão.
        if (Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene("SampleScene");
        }
        // Aqui trata-se da condição caso complete os 5 dias de trabalho.
        // O código abaixo é uma outra ação que poderá situacionar os créditos.
        else if (Input.GetKeyDown(KeyCode.S)) // Irei mudar.
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    void IniciarCrédito()
    {
        // A telaCredito for verdadeira ou for ativa(não sei o que significa null)
        // irá ativar o que está dentro do parênteses.
        if (telaCredito != null)
        {
            

            // Á TMP_Text correspondente for ativa íra ocasionar o que está no parênteses.
            if(participantes != null)
            {
                participantes.text = "Programadores no projeto";
            }
            if(agradecimento != null)
            {
                agradecimento.text = "Prezado jogador, agradeço por jogar nosso projeto Kafei Yu Mocha, esperamos que tua experiência tenha sido divertida e reconfortante. Muito obrigado por jogar Kafei Yu mocha.";
            }
            if(alexya != null)
            {
                alexya.text = "Alexya";
            }
            if(artur != null)
            {
                artur.text = "Artur";
            }
            if(carlos != null)
            {
                carlos.text = "Carlos";
            }
            if(guilherme != null)
            {
                guilherme.text = "Guilherme";
            }
            if(kathleen != null)
            {
                kathleen.text = "kathleen";
            }
            if(murilo != null)
            {
                murilo.text = "Murilo";
            }
        }
    }
}
