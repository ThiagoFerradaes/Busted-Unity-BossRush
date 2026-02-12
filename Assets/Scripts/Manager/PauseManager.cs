using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [SerializeField] GameObject[] abas;
    [SerializeField] AudioManager aManager;
    [SerializeField] GameObject[] botoes;
    [SerializeField] Color corDoBotao;

    private void OnEnable() {
        foreach (GameObject go in abas) {
            go.SetActive(false);
        }
    }

    private void OnDisable() {
        foreach (GameObject go in abas) {
            go.SetActive(false);
        }
    }

    public void MouseOverSound(int index) {
        aManager.TocarSomDoJogo(aManager.somUIMouseOverButtonPers);
        botoes[index].GetComponent<TextMeshProUGUI>().color = corDoBotao;
    }
    public void MouseExitColor(int index) {
        botoes[index].GetComponent<TextMeshProUGUI> ().color = Color.black;
    }

    public void MouseClickSound() {
        aManager.TocarSomDoJogo(aManager.somUIMouseClickPers);
    }
}
