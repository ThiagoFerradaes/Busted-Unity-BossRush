using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SeletorDeArmas : MonoBehaviour
{
    #region Variáveis
    [SerializeField] Image[] armasBotoes;
    [SerializeField] AudioManager aManager;
    #endregion

    #region Métodos
    private void OnEnable() {
        CheckArma();
    }

    public void BotaoPistola() {
        foreach(Image image in armasBotoes) {
            image.color = Color.white;
        }
        Global.ArmaBase = TipoDeArmas.Pistola;
        armasBotoes[0].color = Color.red;
        aManager.TocarSomDoJogo(aManager.pistolaSelecionada);
    }

    public void BotaoRifle() {
        foreach (Image image in armasBotoes) {
            image.color = Color.white;
        }
        Global.ArmaBase = TipoDeArmas.Rifle;
        armasBotoes[1].color = Color.red;
        aManager.TocarSomDoJogo(aManager.rifleSelecionado);
    }

    public void BotaoEspingarda() {
        foreach (Image image in armasBotoes) {
            image.color = Color.white;
        }
        Global.ArmaBase = TipoDeArmas.Espingarda;
        armasBotoes[2].color = Color.red;
        aManager.TocarSomDoJogo(aManager.escopetaSelecionada);
    }

    public void CheckArma() {
        switch (Global.ArmaBase) {
            case TipoDeArmas.Pistola:
                BotaoPistola();
                break;
            case TipoDeArmas.Rifle:
                BotaoRifle();
                break;
            case TipoDeArmas.Espingarda:
                BotaoEspingarda();
                break;
        }
    }
    #endregion
}
