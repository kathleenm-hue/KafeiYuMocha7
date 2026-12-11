
using UnityEngine;

public class SkyboxManager : MonoBehaviour
{
    [Header("Sistema de tempo")]
    public DiaManager diaManager;

    [Header("Materiais do Skybox")]
    public Material skyboxDia;
    public Material skyboxNoite;

    [Header("Horario da noite")]
    public float inicioNoite = 17f;

    void Start()
    {
        if (diaManager == null)
            diaManager = FindAnyObjectByType<DiaManager>();
    }

    void LateUpdate()
    {
        if (diaManager == null)
            return;

        bool noite = diaManager.HoraAtual >= inicioNoite;

        Material skyboxAtual = noite
            ? skyboxNoite
            : skyboxDia;

        if (skyboxAtual != null &&
            RenderSettings.skybox != skyboxAtual)
        {
            RenderSettings.skybox = skyboxAtual;

            DynamicGI.UpdateEnvironment();
        }
    }
}
