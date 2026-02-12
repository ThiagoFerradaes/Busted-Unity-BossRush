using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SeletorDeSupremo : MonoBehaviour
{
    #region Variáveis
    [SerializeField] Image[] supremos;
    [SerializeField] Sprite[] supremosNaoSelecionados;
    [SerializeField] Sprite[] supremosSelecionados;
    [SerializeField] Controller controllerDoPersonagem;
    #endregion

    #region Métodos
    private void OnEnable() {
        CheckSupremo();
    }
    public void Foguete() {
        Global.supremo = Supremos.Foguete; 
        for (int i = 0; i < supremos.Length; i++) {
            supremos[i].sprite = supremosNaoSelecionados[i];
        }
        supremos[0].sprite = supremosSelecionados[0];
    }
    public void TiroMetralhadora() {
        Global.supremo = Supremos.TiroMetralhadora;
        for (int i = 0; i < supremos.Length; i++) {
            supremos[i].sprite = supremosNaoSelecionados[i];
        }
        supremos[1].sprite = supremosSelecionados[1];
    }
    public void RoboAuxiliar() {
        Global.supremo = Supremos.RoboAuxiliar;
        for (int i = 0; i < supremos.Length; i++) {
            supremos[i].sprite = supremosNaoSelecionados[i];
        }
        supremos[2].sprite = supremosSelecionados[2];
    }
    public void ChuvaSucata() {
        Global.supremo = Supremos.ChuvaDeSucata;
        for (int i = 0; i < supremos.Length; i++) {
            supremos[i].sprite = supremosNaoSelecionados[i];
        }
        supremos[3].sprite = supremosSelecionados[3];
    }
    public void CalorDeMatar() {
        Global.supremo = Supremos.CalorDeMatar;
        for (int i = 0; i < supremos.Length; i++) {
            supremos[i].sprite = supremosNaoSelecionados[i];
        }
        supremos[4].sprite = supremosSelecionados[4];
    }
    public void TempestadeEletrica() {
        Global.supremo = Supremos.TempestadeEletrica;
        for (int i = 0; i < supremos.Length; i++) {
            supremos[i].sprite = supremosNaoSelecionados[i];
        }
        supremos[5].sprite = supremosSelecionados[5];
    }
    void CheckSupremo() {
        switch (Global.supremo) {
            case Supremos.Foguete:
                Foguete();
                break;
            case Supremos.TiroMetralhadora:
                TiroMetralhadora();
                break;
            case Supremos.RoboAuxiliar:
                RoboAuxiliar();
                break;
            case Supremos.ChuvaDeSucata:
                ChuvaSucata();
                break;
            case Supremos.CalorDeMatar:
                CalorDeMatar();
                break;
            case Supremos.TempestadeEletrica:
                TempestadeEletrica();
                break;

        }
    }
    #endregion
}
