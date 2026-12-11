
using UnityEngine;

public class PortaDuplaInterativa : MonoBehaviour
{
    [Header("Jogador")]
    public Transform jogador;

    [Header("Portas")]
    public Transform pivotEsquerda;
    public Transform pivotDireita;

    [Header("Configuracoes")]
    public float distanciaInteracao = 3f;
    public float anguloAbertura = 90f;
    public float velocidade = 120f;

    private bool aberta = false;

    private Quaternion esquerdaFechada;
    private Quaternion direitaFechada;

    private Quaternion esquerdaAberta;
    private Quaternion direitaAberta;

    void Start()
    {
        // Exige pelo menos um pivot.
        if (pivotEsquerda == null && pivotDireita == null)
        {
            Debug.LogError("Configure pelo menos um pivot!");
            enabled = false;
            return;
        }

        // Configura a porta esquerda, caso exista.
        if (pivotEsquerda != null)
        {
            esquerdaFechada = pivotEsquerda.localRotation;

            esquerdaAberta = esquerdaFechada *
                Quaternion.Euler(0, -anguloAbertura, 0);
        }

        // Configura a porta direita, caso exista.
        if (pivotDireita != null)
        {
            direitaFechada = pivotDireita.localRotation;

            direitaAberta = direitaFechada *
                Quaternion.Euler(0, anguloAbertura, 0);
        }
    }

    void Update()
    {
        if (jogador == null) return;

        Vector3 centro;

        // Porta dupla.
        if (pivotEsquerda != null && pivotDireita != null)
        {
            centro = (
                pivotEsquerda.position +
                pivotDireita.position
            ) / 2f;
        }
        // Porta unica esquerda.
        else if (pivotEsquerda != null)
        {
            centro = pivotEsquerda.position;
        }
        // Porta unica direita.
        else if (pivotDireita != null)
        {
            centro = pivotDireita.position;
        }
        else
        {
            return;
        }

        float distancia = Vector3.Distance(
            jogador.position,
            centro
        );

        // Abre ou fecha ao pressionar E.
        if (distancia <= distanciaInteracao &&
            Input.GetKeyDown(KeyCode.E))
        {
            aberta = !aberta;
        }

        // Movimenta a porta esquerda, caso exista.
        if (pivotEsquerda != null)
        {
            Quaternion destinoEsquerda = aberta
                ? esquerdaAberta
                : esquerdaFechada;

            pivotEsquerda.localRotation =
                Quaternion.RotateTowards(
                    pivotEsquerda.localRotation,
                    destinoEsquerda,
                    velocidade * Time.deltaTime
                );
        }

        // Movimenta a porta direita, caso exista.
        if (pivotDireita != null)
        {
            Quaternion destinoDireita = aberta
                ? direitaAberta
                : direitaFechada;

            pivotDireita.localRotation =
                Quaternion.RotateTowards(
                    pivotDireita.localRotation,
                    destinoDireita,
                    velocidade * Time.deltaTime
                );
        }
    }
}
