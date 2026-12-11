
using UnityEngine;
using TMPro;

public class ObjetivoMochila : MonoBehaviour
{
    [Header("Texto mostrado após o diálogo")]
    [SerializeField] private TMP_Text textoObjetivo;

    public bool MochilaLiberada { get; private set; }

    private void Awake()
    {
        MochilaLiberada = false;

        if (textoObjetivo != null)
            textoObjetivo.gameObject.SetActive(false);
    }

    public void MostrarObjetivo()
    {
        MochilaLiberada = true;

        if (textoObjetivo != null)
        {
            textoObjetivo.text =
                "Vá até sua mochila e clique nela para ir ao trabalho.";

            textoObjetivo.gameObject.SetActive(true);
        }

        Debug.Log(
            "Novo objetivo liberado: ir até a mochila."
        );
    }

    public void ConcluirObjetivo()
    {
        MochilaLiberada = false;

        if (textoObjetivo != null)
            textoObjetivo.gameObject.SetActive(false);
    }
}
