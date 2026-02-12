using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PerseguicaoBones : EstadosBones {
    #region Variáveis
    Bones parent;
    Controller jogador;
    int quantasVezesEscavou;
    bool estouEmCorrotina = true;
    bool possoEscavar = true;
    int indexDoAtaque;

    #endregion
    public override void EntrarNoEstado(Bones inimigo) {

        parent = inimigo;
        jogador = GameObject.FindAnyObjectByType<Controller>();

        ResetarRotacao();

        LimparHabilidadesDaFuga();

    }
    void ResetarRotacao() {
        parent.transform.DOKill();
        parent.transform.DORotate(new Vector3(0, 90, 0), 1).OnComplete(() =>
        {
            quantasVezesEscavou = 0;
            indexDoAtaque = 0;
            parent.StartCoroutine(Escavar());
        });
    }
    void LimparHabilidadesDaFuga() {
        // Limpando poças
        foreach (GameObject aux in parent.listaPoca) {
            aux.SetActive(false);
        }

        // Limpando escudo
        parent.paredeEscudo.SetActive(false);
        parent.vidaBones.possoLevarDano = false;

    }
    public override void UpdateDoEstado() {
        OrdemDeAtaque();
    }
    void TrocarDeEstados() {
        parent.quantiaDeFuria = 0;
        parent.TrocarDeEstado(parent.estadoUm);
    }
    IEnumerator Escavar() {
        quantasVezesEscavou++;
        estouEmCorrotina = true;
        parent.vidaBones.possoLevarDano = false;
        possoEscavar = false;

        AnimatorStateInfo animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);

        parent.anim.SetTrigger("Dig");
        
        
        while (!animInfo.IsName("StartDigging")) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        while(animInfo.normalizedTime < 1) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        parent.anim.applyRootMotion = true;
        parent.anim.SetBool("Digging", true);
        parent.aManager.TocarSomDoJogo(parent.aManager.somEntrandoNaTerra);

        parent.particulaEscavar.transform.localPosition = new Vector3(0, 0.2f, 0);
        parent.particulaEscavar.SetActive(true);

        parent.particulaEscavar.transform.DOMoveY(-parent.alturaDeBaixoDaTerra, parent.tempoParaEscavar).OnComplete(() =>
        {
            parent.particulaEscavar.SetActive(false);
        });

        parent.transform.DOMoveY(parent.alturaDeBaixoDaTerra, parent.tempoParaEscavar).OnComplete(() =>
        {
            parent.chifreBones.SetActive(true);
            parent.anim.applyRootMotion = false;
            parent.anim.SetBool("Digging", false);
            estouEmCorrotina = false;
            parent.anim.transform.SetLocalPositionAndRotation(new Vector3(0, -0.26f, 0), Quaternion.Euler(0, 90, 0));
        });
    }

    void OrdemDeAtaque() {
        if (!estouEmCorrotina) {
            if (possoEscavar) {
                parent.StartCoroutine(Escavar());
            }
            else {
                if (indexDoAtaque < 2) {
                    int x = Random.Range(0, 3);
                    switch (x) {
                        case 0:
                            parent.StartCoroutine(AtaqueTrianguloDaMorte());
                            break;
                        case 1:
                            parent.StartCoroutine(AtaqueEspeto());
                            break;

                        case 2:
                            parent.StartCoroutine(AtaqueLinhaDePerigo());
                            break;
                    }
                }
                else {
                    parent.StartCoroutine(PuloDaTerra());
                }
            }
        }
    }

    IEnumerator AtaqueTrianguloDaMorte() {
        estouEmCorrotina = true;
        indexDoAtaque++;

        // Rotacionando pro canto da tela
        int x = Random.Range(0, parent.posicoesDoTrianguloDaMorte.Length);
        Vector3 direcaoDaPosicao = parent.posicoesDoTrianguloDaMorte[x] - parent.transform.position;
        float anguloDaDirecaoDaPosicao = Mathf.Atan2(direcaoDaPosicao.z, direcaoDaPosicao.x) * Mathf.Rad2Deg;
        parent.transform.DORotate(new Vector3(0, -anguloDaDirecaoDaPosicao, 0), parent.tempoParaVirarParaAPosicaoTrianguloDaMorte);
        yield return new WaitForSeconds(parent.tempoParaVirarParaAPosicaoTrianguloDaMorte);

        // Indo para o canto da tela
        parent.transform.DOMove(parent.posicoesDoTrianguloDaMorte[x], parent.tempoParaChegarNaPosicaoDoTrianguloDaMorte);
        yield return new WaitForSeconds(parent.tempoParaChegarNaPosicaoDoTrianguloDaMorte);

        // Virando para o jogador
        Vector3 direcao = jogador.transform.position - parent.transform.position;
        float anguloDoAlvo = Mathf.Atan2(direcao.z, direcao.x) * Mathf.Rad2Deg;
        parent.transform.DORotate(new Vector3(0, -anguloDoAlvo, 0), parent.tempoParaVirarProJogadorTrianguloDaMorte);

        yield return new WaitForSeconds(parent.tempoParaVirarProJogadorTrianguloDaMorte);

        // Avisando de forma visual onde vai ser a área de ataque
        for (int i = 0; i < parent.quantasVezesOTrianguloPisca; i++) {
            parent.avisoDoTriangulo.SetActive(true);
            parent.aManager.TocarSomDoJogo(parent.aManager.somAviso);
            yield return new WaitForSeconds(parent.tempoEntreAsPiscadas);
            parent.avisoDoTriangulo.SetActive(false);
            yield return new WaitForSeconds(parent.tempoEntreAsPiscadas);
        }

        // Ligando o triangulo varias vezes
        for (int i = 0; i < parent.quantasVezesOTriganuloAparece; i++) {
            parent.trianguloDaMorteGameObject.SetActive(true);
            parent.aManager.TocarSomDoJogo(parent.aManager.somTerremoto);
            yield return new WaitForSeconds(parent.tempoQueOTrianguloFicaLigado);
            parent.trianguloDaMorteGameObject.SetActive(false);
            yield return new WaitForSeconds(parent.tempoEntreOsTriangulos);
        }

        yield return new WaitForSeconds(parent.tempoEntreAtaques);
        estouEmCorrotina = false;
    }

    IEnumerator AtaqueEspeto() {
        estouEmCorrotina = true;
        indexDoAtaque++;

        // Escavando ainda mais
        parent.transform.DOMoveY(parent.alturaEnterradoEspeto, parent.tempoParaEnterrarEspeto);
        yield return new WaitForSeconds(parent.tempoParaEnterrarEspeto);

        // Indo até jogador, avisando e atacando
        for (int i = 0; i < parent.quantasVezesBonesFazOAtaqueEspeto; i++) {
            // Indo até o jogador
            Vector3 direcao = jogador.transform.position - parent.transform.position;
            float anguloDoAlvo = Mathf.Atan2(direcao.z, direcao.x) * Mathf.Rad2Deg;
            parent.transform.rotation = Quaternion.Euler(0, -anguloDoAlvo, 0);
            parent.transform.DOMove(new Vector3(jogador.transform.position.x, parent.transform.position.y, jogador.transform.position.z),
                parent.tempoParaChegarNoJogadorEspeto);
            yield return new WaitForSeconds(parent.tempoParaChegarNoJogadorEspeto);

            // Avisando sobre o ataque
            for (int j = 0; j < parent.quantasVezesOAvisoEspetoPisca; j++) {
                parent.avisoEspeto.SetActive(true);
                parent.aManager.TocarSomDoJogo(parent.aManager.somAviso);
                yield return new WaitForSeconds(parent.tempoEntreAsPiscadasAvisoEspeto);
                parent.avisoEspeto.SetActive(false);
                yield return new WaitForSeconds(parent.tempoEntreAsPiscadasAvisoEspeto);
            }
            yield return new WaitForSeconds(parent.tempoEntreOAvisoEspetoEOEspeto);

            // Atacando
            parent.listaEspeto[i].transform.position = new Vector3(parent.transform.position.x, 0 ,parent.transform.position.z);
            parent.listaEspeto[i].SetActive(true);
            parent.aManager.TocarSomDoJogo(parent.aManager.somEspeto);
            yield return new WaitForSeconds(parent.tempoEntreOsEspetos);
        }

        // Desenterrando
        parent.transform.DOMoveY(parent.alturaDeBaixoDaTerra, parent.tempoParaEnterrarEspeto);
        yield return new WaitForSeconds(parent.tempoParaEnterrarEspeto + parent.tempoEntreAtaques);
        estouEmCorrotina = false;
    }

    IEnumerator AtaqueLinhaDePerigo() {
        estouEmCorrotina = true;
        indexDoAtaque++;

        //Rotacionando para a posicao certa
        int x = Random.Range(0, parent.posicoesDoBonesDuranteLinhaDePerigo.Length);
        Vector3 direcaoDaPosicao = parent.posicoesDoBonesDuranteLinhaDePerigo[x] - parent.transform.position;
        float anguloDaDirecaoDaPosicao = Mathf.Atan2(direcaoDaPosicao.z, direcaoDaPosicao.x) * Mathf.Rad2Deg;
        parent.transform.DORotate(new Vector3(0, -anguloDaDirecaoDaPosicao, 0), parent.tempoParaVirarParaAPosicaoLinhaDePerigo);
        yield return new WaitForSeconds(parent.tempoParaVirarParaAPosicaoLinhaDePerigo);

        // Indo para a posicao certa
        parent.transform.DOMove(parent.posicoesDoBonesDuranteLinhaDePerigo[x], parent.tempoParaChegarAteAPosicaoLinhaDePerigo);
        yield return new WaitForSeconds(parent.tempoParaChegarAteAPosicaoLinhaDePerigo);

        // Ligando a linha varias vezes
        for (int i = 0; i < parent.quantidadeDeVezesDaLinhaDePerigo; i++) {

            // Rotacionando para o jogador
            Vector3 direcao = jogador.transform.position - parent.transform.position;
            float anguloDoAlvo = Mathf.Atan2(direcao.z, direcao.x) * Mathf.Rad2Deg;
            parent.transform.DORotate(new Vector3(0, -anguloDoAlvo, 0), parent.tempoParaVirarProJogadorLinhaDePerigo);
            yield return new WaitForSeconds(parent.tempoParaVirarProJogadorLinhaDePerigo);

            // Ligando o aviso
            for (int j = 0; j < parent.vezesQueOAvisoLinhaDePerigoPisca; j++) {
                parent.avisoLinhaDePerigo.SetActive(true);
                parent.aManager.TocarSomDoJogo(parent.aManager.somAviso);
                yield return new WaitForSeconds(parent.tempoQueOAvisoLinhaFicaLigado);
                parent.avisoLinhaDePerigo.SetActive(false);
                yield return new WaitForSeconds(parent.tempoQueOAvisoLinhaFicaLigado);
            }
            yield return new WaitForSeconds(parent.tempoEntreOAvisoEOAtaqueLinha);

            // Atacando
            parent.listaObjetosLinhaDePerigo[i].transform.localScale = parent.scaleOriginicalDoObjetoLinhaDePerigo;
            parent.listaObjetosLinhaDePerigo[i].transform.SetPositionAndRotation
                (parent.posicaoOriginalDoObjetoLinhaDePerigo.position, parent.posicaoOriginalDoObjetoLinhaDePerigo.rotation);
            parent.listaObjetosLinhaDePerigo[i].SetActive(true);
            parent.aManager.TocarSomDoJogo(parent.aManager.somAtirarPedra);
            yield return new WaitForSeconds(parent.tempoEntreOsAtaquesLinhaDePerigo);
        }

        yield return new WaitForSeconds(parent.tempoEntreAtaques);
        estouEmCorrotina = false;
    }

    IEnumerator PuloDaTerra() {
        parent.chifreBones.SetActive(false);      
        estouEmCorrotina = true;
        parent.transform.DOMoveY(parent.alturaForaDaTerra, parent.tempoDoPuloDaTerra);
        parent.anim.SetTrigger("Jump");
        parent.aManager.TocarSomDoJogo(parent.aManager.somSaindoDaTerra);
        parent.anim.SetBool("Stunned", true);
        yield return new WaitForSeconds(parent.tempoDoPuloDaTerra);
        parent.aManager.TocarSomDoJogo(parent.aManager.somAtordoado);

        parent.vidaBones.possoLevarDano = true;

        yield return new WaitForSeconds(parent.tempoDoPuloDaTerra + parent.tempoAtordoadoPuloDaTerra);

        parent.anim.SetBool("Stunned", false);
        parent.aManager.dicionarioSFX[parent.aManager.somAtordoado].stop(FMOD.Studio.STOP_MODE.IMMEDIATE);

        if (quantasVezesEscavou == 2) {
            
            TrocarDeEstados();
        }
        else {
            possoEscavar = true;
            indexDoAtaque = 0;
            estouEmCorrotina = false;
        }
    }
}
