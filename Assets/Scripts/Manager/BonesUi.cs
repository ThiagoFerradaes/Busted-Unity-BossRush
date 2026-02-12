using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BonesUi : MonoBehaviour {
    [SerializeField] Bones parent;
    [SerializeField] Image barraDeCorrosao;
    [SerializeField] Sprite barraDeCorrosaoCorrompida;
    [SerializeField] TextMeshProUGUI textoSentenca;
    [SerializeField] Image barraDeFuria;
    [SerializeField] Image iconeFuria;
    [SerializeField] GameObject[] objetosDaBarraDeFuria;
    [SerializeField] Sprite simboloFuria;
    [SerializeField] Sprite simboloEnfurecido;
    bool podeCrescer = true;
    bool podeDiminuir = false;

    private void Update() {
        TextosPassiva();
        TextoSentenca();
        TextoFuria();
    }
    void TextosPassiva() {
        barraDeCorrosao.fillAmount = parent.quantiaDeCorrosao / 10f;
    }
    void TextoSentenca() {
        if (parent.quantiaDeSentenca < 5) {
            textoSentenca.text = "x " + parent.quantiaDeSentenca;
        }
        else {
            textoSentenca.text = "";
            barraDeCorrosao.sprite = barraDeCorrosaoCorrompida;
            barraDeCorrosao.fillAmount = 1;
        }
    }
    void TextoFuria() {
        if (parent.estadoAtual == parent.estadoUm) {
            if (podeDiminuir) {
                podeDiminuir = false;
                iconeFuria.rectTransform.DOScale(1, 1);
            }

            iconeFuria.sprite = simboloFuria;
            barraDeFuria.color = Color.white;
            barraDeFuria.fillAmount = parent.quantiaDeFuria / 20;
            podeCrescer = true;
        }
        else if (parent.estadoAtual == parent.estadoDois){
            iconeFuria.sprite = simboloEnfurecido;
            barraDeFuria.color = Color.red;
            podeDiminuir = true;
            if (podeCrescer) {
                podeCrescer = false;
                iconeFuria.rectTransform.DOScale(1.8f, 1);
            }
        }
    }
}
