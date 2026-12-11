using UnityEngine;

public class PontuaçãoFarsamentesTestaveis : MonoBehaviour
{
    public int pontos = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Se propõe na adição de pontos, este código irá contar quando recebeu os pontos e conta-los em forma crescente.
        // No if coloque a condição de como ganhar a pontuação no Game.
        if (Input.GetKeyDown(KeyCode.Q))
        {
            // Código da adição de pontos
            AdicionarPontos(35);
        }
    }
    public void AdicionarPontos(int quantidade)
    {
        // Se inicia a ppontuação no número 0 e cresce infinidamente
        pontos += quantidade;
        // Texto que demonstra a quantidade de pontos já adquiridos pelo jogo.
        // Somente aparece esta informação no Console.
        Debug.Log("Pontos atuais: " + pontos);
    }
}
