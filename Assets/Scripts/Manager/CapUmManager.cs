using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class CapUmManager : MonoBehaviour
{
    [SerializeField] AudioManager aManager;
    [SerializeField] PlayableDirector timeLineFinal;
    [SerializeField] GameObject telaDeDerrota;
    bool playerDead;

    public void ComecarMusica() {
        aManager.LigarMusica(aManager.musicaQuadrinhos);
    }

    public void TrocarMusica() {
        aManager.dicionarioMusica[aManager.musicaQuadrinhos].stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        aManager.LigarMusica(aManager.musicaCapUm);
    }

    private void OnEnable() {
        Bullseye.OnDeath += VitoriaDoCapitulo;
        Controller.OnDeath += Derrota;
        Controller.OnBeginDeath += PlayerDeath;
    }

    private void OnDisable() {
        Bullseye.OnDeath -= VitoriaDoCapitulo;
        Controller.OnDeath -= Derrota;
        Controller.OnBeginDeath -= PlayerDeath;
    }

    void VitoriaDoCapitulo() {
        if (!playerDead) {
            Global.JogadorPodeSeMover = false;

            if (Global.vitoriaDosCapitulosCountdown == 0) {
                Global.toqueCutscenePosCapituloConcluido = true;
            }

            timeLineFinal.Play();
        }

    }
    void PlayerDeath() {
        playerDead = true;
    }
    void Derrota() {
        Time.timeScale = 0f;

        telaDeDerrota.SetActive(true);
    }

    public void PageSound() {
        aManager.TocarSomDoJogo(aManager.somUIPaginaPassando);
    }

    public void EnterSound() {
        aManager.TocarSomDoJogo(aManager.somUIEnter);
    }
}
