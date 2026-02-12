using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ControleDosCapitulos : MonoBehaviour {
    #region Variáveis
    [SerializeField] AudioManager audioManager;
    [SerializeField] GameObject[] capitulosGameObjects;
    [SerializeField] float tempoDaMovimentacaoDeIda;
    [SerializeField] float tempoDaMovimentacaoDeVolta;
    [SerializeField] float posicaoFinal;

    [SerializeField] GameObject popUpCerteza;
    [SerializeField] TextMeshProUGUI textoPopUpCerteza;
    [SerializeField] Botoes botoes;

    [SerializeField] Image medalhaCapituloUm;
    [SerializeField] Image medalhaCapituloDois;
    [SerializeField] Image medalhaCapituloTres;
    [SerializeField] float rotationCount;
    [SerializeField] float duration;
    [SerializeField] float targetScale;
    [SerializeField] Image cadeadoCapitulo2;
    [SerializeField] Image cadeadoCapitulo3;
    [SerializeField] Button capituloDoisBotao;
    [SerializeField] Button capituloTresBotao;

    [SerializeField] TextMeshProUGUI tentativasCapUm;
    [SerializeField] TextMeshProUGUI tentativasCapDois;
    [SerializeField] TextMeshProUGUI tentativasCapTres;

    [SerializeField] Color colorOnSelected;
    #endregion

    #region Métodos
    private void OnEnable() {
        foreach (GameObject aux in capitulosGameObjects) {
            aux.transform.DOKill();
        }
        ChecarSeCapituloFoiConcluido();
        ContagemDeTentativas();

    }
    public void ComecarCorrotinaDeMovimentacao() {
        StartCoroutine(MovimentacaoDosObjetosComOTempo());
    }

    IEnumerator MovimentacaoDosObjetosComOTempo() {
        capitulosGameObjects[0].transform.DOMoveX(0, tempoDaMovimentacaoDeIda);
        audioManager.TocarSomDoJogo(audioManager.somUIDosCapitulos);
        yield return new WaitForSecondsRealtime(tempoDaMovimentacaoDeIda / 2);
        capitulosGameObjects[1].transform.DOMoveX(0, tempoDaMovimentacaoDeIda);
        audioManager.TocarSomDoJogo(audioManager.somUIDosCapitulos);
        yield return new WaitForSecondsRealtime(tempoDaMovimentacaoDeIda / 2);
        capitulosGameObjects[2].transform.DOMoveX(0, tempoDaMovimentacaoDeIda);
        audioManager.TocarSomDoJogo(audioManager.somUIDosCapitulos);
    }
    public void RetornoAPosicaoOriginal() {
        StartCoroutine(RetornDosObjetosComOTempo());
    }
    IEnumerator RetornDosObjetosComOTempo() {
        capitulosGameObjects[0].transform.DOMoveX(-posicaoFinal, tempoDaMovimentacaoDeVolta);
        audioManager.TocarSomDoJogo(audioManager.somUIDosCapitulos);
        yield return new WaitForSecondsRealtime(tempoDaMovimentacaoDeVolta / 2);
        capitulosGameObjects[1].transform.DOMoveX(posicaoFinal, tempoDaMovimentacaoDeVolta);
        audioManager.TocarSomDoJogo(audioManager.somUIDosCapitulos);
        yield return new WaitForSecondsRealtime(tempoDaMovimentacaoDeVolta / 2);
        capitulosGameObjects[2].transform.DOMoveX(-posicaoFinal, tempoDaMovimentacaoDeVolta);
        audioManager.TocarSomDoJogo(audioManager.somUIDosCapitulos);
        yield return new WaitForSecondsRealtime((tempoDaMovimentacaoDeVolta + 0.1f));
    }
    void ChecarSeCapituloFoiConcluido() {
        switch (Global.vitoriaDosCapitulosCountdown) {
            case 0:
                capituloDoisBotao.enabled = false;
                capituloTresBotao.enabled = false;

                break;
            case 1:
                medalhaCapituloUm.gameObject.SetActive(true);
                medalhaCapituloUm.transform.localScale = Vector3.one;

                cadeadoCapitulo2.gameObject.SetActive(false);

                capituloDoisBotao.enabled = true;

                capituloTresBotao.enabled = false;
                break;
            case 2:
                medalhaCapituloUm.gameObject.SetActive(true);
                medalhaCapituloUm.transform.localScale = Vector3.one;

                medalhaCapituloDois.gameObject.SetActive(true);
                medalhaCapituloDois.transform.localScale = Vector3.one;

                cadeadoCapitulo2.gameObject.SetActive(false);

                cadeadoCapitulo3.gameObject.SetActive(false);

                capituloDoisBotao.enabled = true;
                capituloTresBotao.enabled = true;

                break;
            case 3:
                medalhaCapituloUm.gameObject.SetActive(true);
                medalhaCapituloUm.transform.localScale = Vector3.one;

                medalhaCapituloDois.gameObject.SetActive(true);
                medalhaCapituloDois.transform.localScale = Vector3.one;

                medalhaCapituloTres.gameObject.SetActive(true);
                medalhaCapituloTres.transform.localScale = Vector3.one;

                cadeadoCapitulo2.gameObject.SetActive(false);

                cadeadoCapitulo3.gameObject.SetActive(false);

                capituloDoisBotao.enabled = true;
                capituloTresBotao.enabled = true;
                break;
        }
    }

    public void ClicouCapitulos(int index) {
        popUpCerteza.SetActive(true);
        botoes.capituloIndex = index;
        textoPopUpCerteza.text = $"Começar capítulo {index}?";
    }
    void ContagemDeTentativas() {
        tentativasCapUm.text = "Tentativas: " + Global.tentativasCapituloUm;
        tentativasCapDois.text = "Tentativas: " + Global.tentativasCapituloDois;
        tentativasCapTres.text = "Tentativas: " + Global.tentativasCapituloTres;
    }
    public void RotacaoMedalha() {
        if (Global.vitoriaDosCapitulosCountdown == 2) {
            Debug.Log("Animacao Do cap 3");
            StartCoroutine(CorrotinaDaMedalha(medalhaCapituloTres, null));
        }
        else if (Global.vitoriaDosCapitulosCountdown == 1) {
            Debug.Log("Animacao Do cap 2");
            StartCoroutine(CorrotinaDaMedalha(medalhaCapituloDois, cadeadoCapitulo3));
        }
        else {
            Debug.Log("Animacao Do cap 1");
            StartCoroutine(CorrotinaDaMedalha(medalhaCapituloUm, cadeadoCapitulo2));
        }
    }
    IEnumerator CorrotinaDaMedalha(Image medalha, Image cadeado) {

        yield return null;
        audioManager.TocarSomDoJogo(audioManager.somMedalhaRodando);
        medalha.gameObject.SetActive(true);


        medalha.transform.DORotate(new Vector3(0, 0, 360f * rotationCount), duration, RotateMode.FastBeyond360);
        medalha.transform.DOScale(targetScale, duration).OnComplete(() =>
        {
            StartCoroutine(AcaoAposEscala(cadeado));
        });

        if (cadeado != null) {
            AnimatorStateInfo animInfo = cadeado.gameObject.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);

            while (!animInfo.IsName("CadeadoUm")) {
                yield return null;
                animInfo = cadeado.gameObject.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
            }

            yield return null;
            audioManager.TocarSomDoJogo(audioManager.somCadeadoAbrindo);

            while (animInfo.normalizedTime < 1) {
                yield return null;
                animInfo = cadeado.gameObject.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
            }

            cadeado.transform.DOMoveY(-1000, 2).OnComplete(() =>
            {
                cadeado.gameObject.SetActive(false);
                Global.toqueCutscenePosCapituloConcluido = false;
                Global.vitoriaDosCapitulosCountdown++;

                ChecarSeCapituloFoiConcluido();
            });
        }
    }

    IEnumerator AcaoAposEscala(Image cadeado) {
        yield return null;
        audioManager.dicionarioSFX[audioManager.somMedalhaRodando].stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        yield return null;
        audioManager.TocarSomDoJogo(audioManager.somMedalhaImpacto);


        yield return new WaitForSeconds(1f);
        if (cadeado != null) {
            cadeado.gameObject.GetComponent<Animator>().SetTrigger("Animate");
        }
        else {
            Global.toqueCutscenePosCapituloConcluido = false;
            Global.vitoriaDosCapitulosCountdown++;

            ChecarSeCapituloFoiConcluido();
        }
    }


    public void ChangeColorOnSelection(int imageIndex) {
        switch (imageIndex) {
            case 0:
                capitulosGameObjects[imageIndex].GetComponent<Image>().color = colorOnSelected;
                audioManager.TocarSomDoJogo(audioManager.somUIMouseOverButtonPers);
                break;
            case 1:
                if (Global.vitoriaDosCapitulosCountdown >= 1) {
                    audioManager.TocarSomDoJogo(audioManager.somUIMouseOverButtonPers);
                    capitulosGameObjects[imageIndex].GetComponent<Image>().color = colorOnSelected;
                }
                break;
            case 2:
                if (Global.vitoriaDosCapitulosCountdown >= 2) {
                    audioManager.TocarSomDoJogo(audioManager.somUIMouseOverButtonPers);
                    capitulosGameObjects[imageIndex].GetComponent<Image>().color = colorOnSelected;
                }
                break;

        }
    }
    public void ClickOnChapterSound(int index) {
        switch (index) {
            case 0:
                audioManager.TocarSomDoJogo(audioManager.somUIMouseClick);
                capitulosGameObjects[index].GetComponent<Image>().color = Color.white;
                break;
            case 1:
                if (Global.vitoriaDosCapitulosCountdown >= 1) {
                    audioManager.TocarSomDoJogo(audioManager.somUIMouseClick);
                    capitulosGameObjects[index].GetComponent<Image>().color = Color.white;
                }
                break;
            case 2:
                if (Global.vitoriaDosCapitulosCountdown >= 2) {
                    audioManager.TocarSomDoJogo(audioManager.somUIMouseClick);
                    capitulosGameObjects[index].GetComponent<Image>().color = Color.white;
                }
                break;

        }
    }

    public void ChangeColorToOriginal(int imageIndex) {
        capitulosGameObjects[imageIndex].GetComponent<Image>().color = Color.white;
    }
    #endregion
}
