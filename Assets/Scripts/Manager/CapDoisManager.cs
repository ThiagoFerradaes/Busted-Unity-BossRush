using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class CapDoisManager : MonoBehaviour
{
    [SerializeField] PlayableDirector cutsceneFadeOut;
    [SerializeField] GameObject telaDeDerrota;
    [SerializeField] AudioManager aManager;
    bool playerDead;

    public void ComecarMusica() {
        aManager.LigarMusica(aManager.musicaQuadrinhos);
    }

    public void TrocarMusica() {
        aManager.dicionarioMusica[aManager.musicaQuadrinhos].stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        aManager.LigarMusica(aManager.musicaCapDois);
    }
    private void OnEnable() {
        Bones.OnDeath += VitoriaDoCapitulo;
        Controller.OnDeath += Derrota;
        Controller.OnBeginDeath += PlayerDeath;
    }

    private void OnDisable() {
        Bones.OnDeath -= VitoriaDoCapitulo;
        Controller.OnDeath -= Derrota;
        Controller.OnBeginDeath -= PlayerDeath;
    }
    void VitoriaDoCapitulo() {

        if (!playerDead) {
            Global.JogadorPodeSeMover = false;

            if (Global.vitoriaDosCapitulosCountdown == 1) {
                Global.toqueCutscenePosCapituloConcluido = true;
            }

            cutsceneFadeOut.Play();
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
