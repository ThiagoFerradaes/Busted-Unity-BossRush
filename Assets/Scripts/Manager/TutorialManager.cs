using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] AudioManager audioManager;
    [SerializeField] GameObject tutorialPopUp;

    private void Start() {
        audioManager.LigarMusicaTutorial();
        Tutorial();
    }

    void Tutorial() {
        if (Global.entradaNoJogoPelaPrimeiraVez) {
            Time.timeScale = 0f;
            tutorialPopUp.SetActive(true);
            Global.JogadorPodeSeMover = false;
        }
    }

    public void FecharTutorialPelaPrimeiraVez() {
        Time.timeScale = 1f;
        Global.entradaNoJogoPelaPrimeiraVez = false;
        Global.JogadorPodeSeMover = true;
        tutorialPopUp.SetActive(false);
    }
}
