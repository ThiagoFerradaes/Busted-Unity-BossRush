using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FugaBones : EstadosBones {

    Bones parent;
    bool estouEmCorrotina;
    bool possoEntrarNaCorrotinaMetralhadora = true;
    bool estouDentroDaCorrotinaMetralhadora;
    Coroutine corrotinaMetralhadora;
    Coroutine corrotinaCuspida;

    int indexDeBala;
    bool podeMetralhar;

    #region Métodos Básicos
    public override void EntrarNoEstado(Bones bones) {
        parent = bones;

        PularParaAPosicaoCerta();
    }
    void PularParaAPosicaoCerta() {
        if (parent.transform.position != parent.posicaoDoEstadoFuga) {
            parent.anim.SetTrigger("Jump");
            estouEmCorrotina = true;
            parent.transform.DOJump(parent.posicaoDoEstadoFuga, parent.forcaDoPuloDaEntradaFuga, 1,
                parent.duracaoDoPuloDaEntradaFuga).SetEase(Ease.Linear).OnComplete(() => {
                    possoEntrarNaCorrotinaMetralhadora = true;
                    estouEmCorrotina = false;
                });
        }
    }
    public override void UpdateDoEstado() {
        // Verificando se posso trocar de estado
        TrocarDeEstado();

        // Verificando o que fazere
        OrdemDosAtaques();

    }
    void TrocarDeEstado() {
        if (!parent.capituloTres) {
            if (parent.quantiaDeFuria >= 20) {
                parent.quantiaDeFuria = 20;
                parent.vidaBones.possoLevarDano = false;
            }
            if (!estouEmCorrotina) {
                if (parent.quantiaDeFuria == 20) {
                    parent.TrocarDeEstado(parent.estadoDois);
                }
            }
        }
    }
    #endregion

    #region Métodos Ordem dos Ataques
    void OrdemDosAtaques() {
        Atirar();
        if (parent.quantiaDeFuria < 20) {
            if (!estouEmCorrotina) {
                if (possoEntrarNaCorrotinaMetralhadora) {
                    foreach (GameObject aux in parent.metralhadoras) {
                        aux.SetActive(true);
                    }
                    corrotinaMetralhadora = parent.StartCoroutine(AtaqueMetralhadora());
                }
                else {
                    foreach (GameObject aux in parent.metralhadoras) {
                        aux.SetActive(false);
                    }
                    corrotinaCuspida = parent.StartCoroutine(AtaqueCuspidaEEscudo());
                }
            }
        }
    }
    #region Metralhadora
    IEnumerator AtaqueMetralhadora() {
        estouEmCorrotina = true;
        estouDentroDaCorrotinaMetralhadora = true;
        possoEntrarNaCorrotinaMetralhadora = false;
        indexDeBala = 0;
        parent.anim.SetBool("Shooting", true);
        parent.anim.SetBool("RotLeft", true);

        parent.transform.DORotate(parent.rotacaoInicialDaMetralhadora, parent.tempoParaVirarParaAPosicaoInicialMetralhadora).
            OnComplete(() =>
            {
                podeMetralhar = true;
                parent.aManager.TocarSomDoJogo(parent.aManager.somBonesTiroMetralhadora);
                parent.anim.SetBool("RotRight", true);
                parent.anim.SetBool("RotLeft", false);
                parent.transform.DORotate(parent.rotacaoFinalDaMetralhadora, parent.duracaoDaMetralhadora / 2).OnComplete(() =>
                {
                    parent.anim.SetBool("RotRight", false);
                    parent.anim.SetBool("RotLeft", true);
                    parent.transform.DORotate(parent.rotacaoInicialDaMetralhadora, parent.duracaoDaMetralhadora / 2);
                });

            });

        yield return new WaitForSeconds(parent.duracaoDaMetralhadora + parent.tempoParaVirarParaAPosicaoInicialMetralhadora);
        estouDentroDaCorrotinaMetralhadora = false;

        parent.aManager.dicionarioSFX[parent.aManager.somBonesTiroMetralhadora].stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        parent.anim.SetBool("Shooting", false);
        parent.anim.SetBool("RotRight", true);
        parent.anim.SetBool("RotLeft", false);
        parent.transform.DORotate(new Vector3(0, 90, 0), parent.tempoEntreAtaques).OnComplete(() =>
        {
            parent.anim.SetBool("RotRight", false);
            parent.anim.SetBool("RotLeft", false);
        });
        podeMetralhar = false;

        // Desligando as pocas q estiverem ligadas
        foreach (GameObject aux in parent.listaPoca) {
            aux.SetActive(false);
        }

        yield return new WaitForSeconds(parent.tempoEntreAtaques*2);
        podeMetralhar = false;
        estouEmCorrotina = false;
    }
    void Atirar() {
        if (estouDentroDaCorrotinaMetralhadora) {
            if (podeMetralhar) {
                parent.StartCoroutine(LigarMetralhadora());
            }
        }
    }
    IEnumerator LigarMetralhadora() {
        podeMetralhar = false;
        indexDeBala++;
        GameObject bala = ObjetoBalaMetralhadora();
        PosicaoInicialDaBala(indexDeBala, bala);
        bala.SetActive(true);
        //parent.aManager.TocarSomDoJogo(parent.aManager.somBonesTiroMetralhadora);

        yield return new WaitForSeconds(parent.tempoEntreCadaBalaMetralhadora);
        podeMetralhar = true;
    }
    GameObject ObjetoBalaMetralhadora() {
        for (int i = 1; i < (parent.listaMetralhadora.Count + 1); i++) {
            if (!parent.listaMetralhadora[i].activeInHierarchy) {
                return parent.listaMetralhadora[i];
            }
        }
        return null;
    }
    void PosicaoInicialDaBala(int indexDaBala, GameObject bala) {
        if (indexDaBala % 2 == 0) {
            bala.transform.SetPositionAndRotation(parent.posicoesDaMetralhadora[0].position,
                parent.posicoesDaMetralhadora[0].rotation);
        }
        else {
            bala.transform.SetPositionAndRotation(parent.posicoesDaMetralhadora[1].position,
                parent.posicoesDaMetralhadora[1].rotation);
        }
    }
    #endregion

    #region Cuspida
    IEnumerator AtaqueCuspidaEEscudo() {
        estouEmCorrotina = true;

        for (int i = 0; i < parent.listaCuspidas.Count; i++) {
            AnimatorStateInfo animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);

            while (animInfo.IsName("Throw")) {
                yield return null;
                animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
            }

            parent.anim.SetTrigger("Throw");
            
            while (!animInfo.IsName("Throw")) {
                yield return null;
                animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
            }

            while(animInfo.normalizedTime < 0.4f) {
                yield return null;
                animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
            }

            parent.listaCuspidas[i].transform.position = parent.direcoesDasCuspidas[i].position;
            parent.listaCuspidas[i].SetActive(true);
            parent.aManager.TocarSomDoJogo(parent.aManager.somCuspida);
            yield return new WaitForSeconds(parent.tempoEntreAsCuspidas);
        }

        yield return new WaitForSeconds(parent.tempoEntreAtaques);
        parent.anim.SetTrigger("Roar");
        parent.aManager.TocarSomDoJogo(parent.aManager.somBonesRecebendoEscudo);
        parent.paredeEscudo.SetActive(true);
        parent.quantiaDeBombasDaParedeAtual = parent.quantiaDeBombasDaParede;
        parent.GetComponent<Vida>().possoLevarDano = false;

        yield return new WaitForSeconds(parent.tempoEntreAtaques);
        possoEntrarNaCorrotinaMetralhadora = true;
        estouEmCorrotina = false;
    }
    #endregion
    #endregion
}
