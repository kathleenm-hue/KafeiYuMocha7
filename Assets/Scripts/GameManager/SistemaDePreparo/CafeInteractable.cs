
using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class CafeInteractable : MonoBehaviour
{
    [Header("Ação do objeto")]
    public DrinkAction action;

    [Header("Nome do ingrediente")]
    public string ingredientName;

    [Header("Tipo de recipiente")]
    public DrinkContainer container = DrinkContainer.Cup;

    [Header("Sistema de preparo")]
    public DrinkPreparation preparation;

    [Header("Indicador de interação")]
    public bool mostrarBolinha = true;
    public float distanciaIndicador = 3f;

    private GameObject interactionOrb;
    private Transform jogador;
    private bool interagindo;

    void Awake()
    {
        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeAll;

        if (!mostrarBolinha)
            return;

        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "IndicadorInteracao";
        orb.transform.SetParent(transform, false);
        orb.transform.localPosition = Vector3.up * 1.4f;
        orb.transform.localScale = Vector3.one * 0.12f;
        Collider orbCollider = orb.GetComponent<Collider>();
        if (orbCollider != null)
            Destroy(orbCollider);

        Renderer renderer = orb.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material material = new Material(Shader.Find("Sprites/Default"));
            material.color = new Color(0.95f, 0.72f, 0.28f, 1f);
            renderer.material = material;
        }

        CafeInteractionOrb animation = orb.AddComponent<CafeInteractionOrb>();
        animation.Initialize();
        interactionOrb = orb;
        jogador = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

public sealed class CafeInteractionOrb : MonoBehaviour
{
    public float rotationSpeed = 90f;
    public float floatAmplitude = 0.08f;
    public float floatSpeed = 2f;
    private Vector3 basePosition;
    private float phase;

    public void Initialize()
    {
        basePosition = transform.localPosition;
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.unscaledDeltaTime, Space.Self);
        Vector3 position = basePosition;
        position.y += Mathf.Sin((Time.unscaledTime + phase) * floatSpeed) * floatAmplitude;
        transform.localPosition = position;
    }
}

    void Update()
    {
        if (interactionOrb == null)
            return;

        if (jogador == null)
            jogador = GameObject.FindGameObjectWithTag("Player")?.transform;

        bool visivel = !ExpedienteState.Bloqueado && !interagindo && jogador != null &&
            Vector3.Distance(jogador.position, transform.position) <= distanciaIndicador;
        interactionOrb.SetActive(visivel);
    }

   
    // Executa a interação após o jogador completar os 2 seg de interação.
    public bool Interact()
    {
        if (ExpedienteState.Bloqueado || interagindo)
            return false;

        if (preparation == null)
        {
            Debug.LogWarning("DrinkPreparation não configurado:" + gameObject.name);
            return false;
        }

        // Somente Add precisa de um nome de igrediente.
        if (action == DrinkAction.Add && string.IsNullOrWhiteSpace(ingredientName))
        {
            Debug.LogWarning("Ingrediente sem nome!" );
            return false;
        }

        interagindo = true;
        bool result = preparation.ExecuteStep(action, ingredientName, container);
        interagindo = false;
        return result;
    }
}
  

   
