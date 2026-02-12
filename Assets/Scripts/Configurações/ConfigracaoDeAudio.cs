using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class ConfigracaoDeAudio : MonoBehaviour
{
    #region Variáveis
    [SerializeField] Slider sliderMusica;
    [SerializeField] Slider sliderSFX;
    [SerializeField] Slider sliderGeral;

    [SerializeField] AudioManager aManager;
    #endregion

    #region Métodos
    private void Update() {
        sliderMusica.value = Global.volumeMusica;
        sliderGeral.value = Global.volumeGeral;
        sliderSFX.value = Global.volumeSFX;
    }
    public void MudarVolumeSFX(float volume) {
        Global.volumeSFX = volume;
    }
    public void MudarVolumeMusica(float volume) {
        Global.volumeMusica = volume;
    }
    public void MudarVolumeGeral(float volume) {
        Global.volumeGeral = volume;
    }

    public void MouseOverSound() {
        aManager.TocarSomDoJogo(aManager.somUIMouseOverButton);
    }
    public void MouseClickSound() {
        aManager.TocarSomDoJogo(aManager.somUIMouseClick);
    }
    #endregion
}
