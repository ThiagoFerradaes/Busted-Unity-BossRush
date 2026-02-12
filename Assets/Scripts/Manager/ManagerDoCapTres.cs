using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class ManagerDoCapTres : MonoBehaviour {
    [SerializeField] PlayableDirector timeLineFinal;
    [SerializeField] GameObject telaDeDerrota;
    [SerializeField] AudioManager aManager;
    int deadEnemiesCount = 0;
    bool allEnemiesDead = false;
    bool playerDead;

    private void OnEnable() {
        Bullseye.OnDeath += UpCount;
        Bones.OnDeath += UpCount;
        Controller.OnDeath += Derrota;
        Controller.OnBeginDeath += PlayerDeath;
    }

    private void OnDisable() {
        Bullseye.OnDeath -= UpCount;
        Bones.OnDeath -= UpCount;
        Controller.OnDeath -= Derrota;
        Controller.OnBeginDeath -= PlayerDeath;
    }
    void PlayerDeath() {
        playerDead = true;
    }
    public void LigarMusica() {
        aManager.LigarMusica(aManager.musicaQuadrinhos);
    }

    public void TrocarMusica() {
        aManager.dicionarioMusica[aManager.musicaQuadrinhos].stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        aManager.LigarMusica(aManager.mudicaCapTres);
    }

    void UpCount() {
        deadEnemiesCount++;
    }

    private void Update() {
        if (deadEnemiesCount >= 2 && !allEnemiesDead) {
            allEnemiesDead = true;
            VitoriaDoCapitulo();
        }
    }

    void VitoriaDoCapitulo() {
        if (!playerDead) {
            Global.JogadorPodeSeMover = false;

            if (Global.vitoriaDosCapitulosCountdown == 2) {
                Global.toqueCutscenePosCapituloConcluido = true;
            }

            timeLineFinal.Play();
        }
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
