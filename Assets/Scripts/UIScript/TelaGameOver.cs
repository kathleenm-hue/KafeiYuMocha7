using JetBrains.Annotations;

using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TelaGameOver : MonoBehaviour
{

    
    public GameObject telaGameOver;
    public GameObject[] pontuacao;

    public Image estrelasMostradas;
    public TMP_Text TextoMotivo;
    public TMP_Text AperteE;

    public TMP_Text pontuacaoDemonstravel;
    public TMP_Text falador;

    public PontuaçãoFarsamentesTestaveis pontuacaoTesteV;

    public float tempoDoExpediente = 600f;
    private float tempoExpedienteContinuo = 0f;

    private static bool iniciarTempo = true;

    public Sprite[] estrelasPontuacao;
    public string[] frasesDoChefePosServico = {"Realmente a sua performance foi péssima, tente ser melhor no próximo dia.",
                                               "Não foi muito bem, mas, poderá melhorar.",
                                               "Ótimo dia, continue se esforçando.",
                                               "A tua agilidade está me impressionando, espero que não fique cansada.",
                                               "Os clientes, relatam sobre o local, você está fazendo o local ficar citado entre as falas das pessoas.",
                                               "Se continuar a aperfeiçoar sua atividade, você poderá colocar esse local nas estrelas!",
                                               "Você foi perfeitamente bem nesse dia, realmente você pois o patamar da perfeição ao seu dia." };

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        iniciarTempo = true;
        tempoExpedienteContinuo = 0f;

        // Serve para a tela não funcionar enquanto joga
        if (telaGameOver != null)
        { 
            telaGameOver.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (FindAnyObjectByType<DiaManager>() != null)
            return;

        // Terá que necessitar por a condição quando irá ocorrer a contagem do tempo.
        if(iniciarTempo && telaGameOver != null && !telaGameOver.activeInHierarchy)
        {
            tempoExpedienteContinuo += Time.deltaTime;
            Debug.Log("Tempo:" + tempoExpedienteContinuo);

        }
        if (tempoExpedienteContinuo >= tempoDoExpediente && !telaGameOver.activeInHierarchy)
        {
            // Este é somente o sistema de receber a pontuação que recebe.
            Debug.Log("Acabau o expediente");
            int  pontosRecebiveis = 0;
            int  palavraSelecionada = 0;

            if (pontuacaoTesteV != null)
            {
                pontosRecebiveis = pontuacaoTesteV.pontos;
                if (pontosRecebiveis >= 400)
                {
                    palavraSelecionada = 6;
                }
                else if (pontosRecebiveis >= 325)
                {
                    palavraSelecionada = 5;
                }
                else if (pontosRecebiveis >= 275)
                {
                    palavraSelecionada = 4;
                }
                else if (pontosRecebiveis >= 200)
                {
                    palavraSelecionada = 3;
                }
                else if (pontosRecebiveis >= 175)
                {
                    palavraSelecionada = 2;
                }
                else if (pontosRecebiveis >= 100)
                {
                    palavraSelecionada = 1;
                }
                else if (pontosRecebiveis <= 99)
                {
                    palavraSelecionada = 0;
                }

                string fraseEscolhida = frasesDoChefePosServico[palavraSelecionada];
                Sprite imagemEscolhida = null;

                if (estrelasPontuacao.Length > palavraSelecionada)
                {
                    imagemEscolhida = estrelasPontuacao[palavraSelecionada];
                }
                AtivarGameOver(fraseEscolhida, imagemEscolhida, pontosRecebiveis);
            }
        }
        // Este é a linha que serve para retirar ou sair da tela
        // Por algum motivo a cena está resetando ao clicar a tecla.
        // Se retirar o LoadScene ira parar de retornar a cena.
        if (telaGameOver.activeInHierarchy && Input.GetKeyDown(KeyCode.E))
        {
            // Serve para continuar o tempo real do jogo,
            // pois quando se inicia a tela o tempo do jogo para.
            // Não lembro se é o 1 ou 0 que para tempo.
            // Poderá retirar este codigo(Time.timeScale) se não for necessário,
            // as condições faladas acima.
            Time.timeScale = 1f;
            iniciarTempo = false;
            // É este código que faz resetar a cena mesmo se estiver na cena. Este código é problema de estar resetando a cena atual.
            // É responsável para não ficar preso na tela posta quando o tempo acaba.
            SceneManager.LoadScene("Cafeteria");
        }
        
        
    }
    // É para ativar a tela pondo textos correspondentes de acordo com a melhora do jogador.
    public void AtivarGameOver(string motivo, Sprite estrelaRecebida , int pontosRecebiveis)
    {
        
        if (telaGameOver != null)
        {
            telaGameOver.SetActive(true);

            if (falador != null)
            {
                falador.text = "Chefe";
            }
            if (TextoMotivo != null)
            {
                TextoMotivo.text = motivo;
                
            }
            if (estrelasMostradas != null && estrelaRecebida != null)
            {
                estrelasMostradas.sprite = estrelaRecebida;
            }
            if (pontuacaoDemonstravel != null)
            {
                pontuacaoDemonstravel.text = "Pontos:" + pontosRecebiveis.ToString();
            }
            if (AperteE != null)
            {
                Time.timeScale = 0f;
                AperteE.text = "Aperte E para ir ao proximo dia";
            }
            
        }
    }
    
   
}
