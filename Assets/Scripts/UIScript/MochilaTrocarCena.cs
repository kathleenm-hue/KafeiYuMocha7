
using UnityEngine;
using UnityEngine.SceneManagement;

public class MochilaTrocarCena : MonoBehaviour
{
    [Header("Interação")]
    [SerializeField] private Camera cameraJogador;
    [SerializeField] private float distanciaInteracao = 4f;
    [SerializeField] private bool usarCentroDaTela = true;

    [Header("Próxima cena")]
    [SerializeField] private string nomeProximaCena = "Cafeteria_Working_20261126";

    [Header("Objetivo")]
    [SerializeField] private ObjetivoMochila objetivoMochila;

    private void Start()
    {
        if (cameraJogador == null)
            cameraJogador = Camera.main;
    }

    private void Update()
    {
        if (objetivoMochila == null ||
            !objetivoMochila.MochilaLiberada)
            return;

        if (cameraJogador == null ||
            !Input.GetMouseButtonDown(0))
            return;

        Ray raio = usarCentroDaTela
            ? cameraJogador.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f)
            )
            : cameraJogador.ScreenPointToRay(
                Input.mousePosition
            );

        if (!Physics.Raycast(
            raio,
            out RaycastHit acerto,
            distanciaInteracao))
            return;

        Transform objetoAtingido = acerto.collider.transform;

        if (objetoAtingido != transform &&
            !objetoAtingido.IsChildOf(transform))
            return;

        if (!Application.CanStreamedLevelBeLoaded("Cafeteria_Working_20261126"))
        {
            Debug.LogError(
                "Cena não encontrada na lista de cenas do projeto: "
                + "Cafeteria_Working_20261126"
            );
            return;
        }

        objetivoMochila.ConcluirObjetivo();

        SceneManager.LoadScene("Cafeteria_Working_20261126");
    }
}
