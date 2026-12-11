
using UnityEngine;
using UnityEngine.UI;

public class GerenciadorOpcoes : MonoBehaviour
{
    [Header("Controles")]
    public Slider sliderBrilho;
    public Slider sliderVolume;

    [Header("Filtro de brilho")]
    public Image filtroBrilho;

    void Start()
    {
        sliderBrilho.value = PlayerPrefs.GetFloat("Brilho", 1f);
        sliderVolume.value = PlayerPrefs.GetFloat("Volume", 1f);

        AlterarBrilho(sliderBrilho.value);
        AlterarVolume(sliderVolume.value);
    }

    public void AlterarBrilho(float valor)
    {
        Color cor = filtroBrilho.color;
        cor.a = 1f - valor;
        filtroBrilho.color = cor;

        PlayerPrefs.SetFloat("Brilho", valor);
    }

    public void AlterarVolume(float valor)
    {
        AudioListener.volume = valor;

        PlayerPrefs.SetFloat("Volume", valor);
    }
}
