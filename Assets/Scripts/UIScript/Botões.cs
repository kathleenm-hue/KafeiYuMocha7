using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Botões : MonoBehaviour
{
    public Button botaoCredito;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Código do botão de crédito, não sei explicar a lógica.
        if(botaoCredito != null)
        {
            // Ao botão ser clicado na HUD do game,
            // Irá acionar a ação do código que está entre parênteses.
            botaoCredito.onClick.AddListener(IrParaCredito);
        }
    }
    void IrParaCredito()
    {
        // Teleporte a cena "Créditos" ou como queira chamar.
        SceneManager.LoadScene("Créditos");
    }
}
