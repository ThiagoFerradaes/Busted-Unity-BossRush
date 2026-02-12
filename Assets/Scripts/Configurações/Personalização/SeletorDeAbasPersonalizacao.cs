using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SeletorDeAbasPersonalizacao : MonoBehaviour
{
    #region Variáveis
    [SerializeField] Image[] abas;
    [SerializeField] GameObject[] conteudoDasAbas;
    [SerializeField] AudioManager aManager;
    #endregion

    #region Métodos
    private void OnEnable() {
        AbaArma();
    }
    public void AbaStatus() {
        foreach (Image image in abas) {
            image.color = Color.white;
        }
        abas[0].color = Color.red;
        foreach(GameObject aux in conteudoDasAbas) {
            aux.SetActive(false);
        }
        conteudoDasAbas[0].SetActive(true);
    }
    public void AbaHabilidades() {
        foreach (Image image in abas) {
            image.color = Color.white;
        }
        abas[1].color = Color.red;
        foreach (GameObject aux in conteudoDasAbas) {
            aux.SetActive(false);
        }
        conteudoDasAbas[1].SetActive(true);
    }
    public void AbaSupremo() {
        foreach (Image image in abas) {
            image.color = Color.white;
        }
        abas[2].color = Color.red;
        foreach (GameObject aux in conteudoDasAbas) {
            aux.SetActive(false);
        }
        conteudoDasAbas[2].SetActive(true);
    }
    public void AbaArma() {
        foreach (Image image in abas) {
            image.color = Color.white;
        }
        abas[3].color = Color.red;
        foreach (GameObject aux in conteudoDasAbas) {
            aux.SetActive(false);
        }
        conteudoDasAbas[3].SetActive(true);
    }
    private void OnDisable() {
        AbaStatus();
    }

    public void MouseOverSound() {
        aManager.TocarSomDoJogo(aManager.somUIMouseOverButtonPers);
    }

    public void MouseClickSound() {
        aManager.TocarSomDoJogo(aManager.somUIMouseClickPers);
    }
    public void MouseOverSoundHab() {
        aManager.TocarSomDoJogo(aManager.somUIMouseOverButtonHab);
    }
    public void MouseClickSoundHab() {
        aManager.TocarSomDoJogo(aManager.somUIMouseClickHab);
    }
    #endregion
}
