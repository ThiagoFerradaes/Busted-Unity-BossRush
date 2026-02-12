using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class SkipCutscene : MonoBehaviour
{
    bool estouEmCorrotina;
    [SerializeField] PlayableDirector timeline;
    [SerializeField] float tempoDoSkip;
    bool cutscenePulada;
    [SerializeField] float tempoApertandoOBotaoParaPularCutscene;
    float tempoApertandoOBotao;
    [SerializeField] Image fundoBotaoDeSkip;
    [SerializeField] Image dentroBotaoDeSkip;
    [SerializeField] TextMeshProUGUI textoBotaoDeSkip;
    [SerializeField] GameObject botaoDeSkip;
    [SerializeField] float tempoBotaoPisca;

    public void GetTimeline() {
        cutscenePulada = false;
    }
    void Update()
    {
        if(timeline.time < (tempoDoSkip - tempoApertandoOBotaoParaPularCutscene)) {
            ChecandoSeBotaoEstaSendoApertado();

            PreenchendoBotaoDePular();
        }

        else {
            DesligarBotaoDeSkip();
        }
    }
    void ChecandoSeBotaoEstaSendoApertado() {
        if (Input.GetKey(KeyCode.Escape) && !cutscenePulada) {
            StopAllCoroutines();
            TirarTransparenciaDoBotaoDeSkip();
            tempoApertandoOBotao += Time.deltaTime;
            if (tempoApertandoOBotao >= tempoApertandoOBotaoParaPularCutscene) {
                timeline.time = tempoDoSkip;
                cutscenePulada = true;
                DesligarBotaoDeSkip();
            }
        }
        else {
            if (tempoApertandoOBotao > 0) {
                tempoApertandoOBotao -= Time.deltaTime;
            }
            else {
                tempoApertandoOBotao = 0f;
                StartCoroutine(PiscandoBotaoDeSkip());
            }
        }
    }
    void PreenchendoBotaoDePular() {
        fundoBotaoDeSkip.fillAmount = tempoApertandoOBotao / tempoApertandoOBotaoParaPularCutscene;
    }
    void DesligarBotaoDeSkip() {
        botaoDeSkip.SetActive(false);
    }
    void TirarTransparenciaDoBotaoDeSkip() {
        estouEmCorrotina = false;
        fundoBotaoDeSkip.color = new Color(1, 1, 1, 1);
        dentroBotaoDeSkip.color = new Color(1, 1, 1, 1);
        textoBotaoDeSkip.color = new Color(1, 1, 1, 1);
    }
    IEnumerator PiscandoBotaoDeSkip() {
        if (!estouEmCorrotina) {
            estouEmCorrotina = true;
            for (float i = tempoBotaoPisca; i >= 0; i -= Time.deltaTime) {
                fundoBotaoDeSkip.color = new Color(1, 1, 1, i /tempoBotaoPisca);
                dentroBotaoDeSkip.color = new Color(1, 1, 1, i / tempoBotaoPisca);
                textoBotaoDeSkip.color = new Color(1, 1, 1, i / tempoBotaoPisca);
                yield return null;
            }

            for (float j = 0; j <= tempoBotaoPisca; j += Time.deltaTime) {
                fundoBotaoDeSkip.color = new Color(1, 1, 1, j / tempoBotaoPisca);
                dentroBotaoDeSkip.color = new Color(1, 1, 1, j / tempoBotaoPisca);
                textoBotaoDeSkip.color = new Color(1, 1, 1, j / tempoBotaoPisca);
                yield return null;
            }
            estouEmCorrotina = false;
            StartCoroutine(PiscandoBotaoDeSkip());
        }
    }
}
