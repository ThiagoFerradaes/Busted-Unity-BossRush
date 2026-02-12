using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssaltoBullseye : EstadosBullseye {
    #region Variáveis
    // Componentes
    Bullseye parent;
    bool passivaLigada;
    Controller jogador;
    bool estouDentroDeAlgumaCorrotina;
    bool podeAtacar = false;
    Coroutine tempoAndando;

    // Passiva
    Coroutine corrotinaPassiva;
    float tempoPassadoDaPassiva;

    // Ataque Pisada
    Coroutine corrotinaDaPisada;
    bool estouDentroDaCorrotinaPisada;

    // Ataque Chifrada
    Coroutine corrotinaDaChifrada;
    bool estouDentroDaCorrotinaChifrada;

    // Ataque Jogar Pedra
    Coroutine corrotinaJogarPedra;
    bool estouDentroDaCorrotinaJogarPedra;
    List<GameObject> listaDaPedra = new();

    // Ataque Salto
    Coroutine corrotinaSaltoSupremo;
    bool estouDentroDaCorrotinaSaltoSupremo;

    #endregion

    #region Métodos Básicos
    public override void EntrarNoEstado(Bullseye inimigo) {

        parent = inimigo;
        tempoPassadoDaPassiva = inimigo.tempoParaVaporLigarAssalto;
        jogador = parent.jogador;

        tempoAndando = parent.StartCoroutine(TempoAndando());
        parent.CriarPoolingPedra();
    }

    IEnumerator TempoAndando() {
        podeAtacar = false;
        yield return new WaitForSeconds(parent.tempoQueFicaAndandoAntesDeAtacar);
        podeAtacar = true;
    }

    public override void UpdateDoEstado() {

        // Vendo se a vida já chegou em 48% para troca de estado
        CheckLife();

        // Calculando o tempo para ativar a passiva
        PassivaVapor();

        // Determinando qual será a ação do Bullseye
        RitmoDeBatalha();

    }
    #endregion

    #region Métodos CheckLife
    void CheckLife() {
        if (parent.capituloUm == true) {
            if (parent.vidaDoBullseye.vidaAtual < (parent.vidaDoBullseye.vidaMaxima * 0.49f)) {
                parent.vidaDoBullseye.possoLevarDano = false;
                parent.vidaDoBullseye.vidaAtual = (parent.vidaDoBullseye.vidaMaxima * 0.48f);
                if (!estouDentroDeAlgumaCorrotina) {
                    TrocaDeEstado();
                }
            }
        }
    }
    public void TrocaDeEstado() {
        // Virando pra pular
        estouDentroDeAlgumaCorrotina = true;
        parent.anim.SetBool("Walking", true);
        Vector3 direcao = parent.posicaoDoEstadoUrro.position - parent.transform.position;
        float anguloDeRotacao = Mathf.Atan2(direcao.z, direcao.x) * Mathf.Rad2Deg;
        parent.transform.DORotate(new Vector3(0, -anguloDeRotacao, 0), 1f).OnComplete(() =>
        {
            // Pulando
            parent.anim.SetBool("Walking", false);
            parent.anim.SetTrigger("Jump");
            parent.transform.DOJump(parent.posicaoDoEstadoUrro.position, parent.forcaDoPuloInicialDoUrro, 1,
            parent.duracaoDoPuloInicialUrro).SetEase(Ease.Linear).OnComplete(() =>
            {

                // Rotacionando de novo
                parent.anim.SetBool("Walking", true);
                parent.transform.rotation = Quaternion.Euler(0, 90, 0);
                parent.TrocarDeEstados(parent.estadoDois);
            });
        });

    }
    #endregion

    #region Métodos Passiva Vapor
    void PassivaVapor() {
        if (parent.capituloUm) {
            if (!passivaLigada) {
                tempoPassadoDaPassiva -= Time.deltaTime;
                if (tempoPassadoDaPassiva <= 0 && !estouDentroDeAlgumaCorrotina) {
                    corrotinaPassiva = parent.StartCoroutine(CorrotinaPassivaVapor());
                }
            }
            else {
                tempoPassadoDaPassiva = 0;
                if (parent.vidaDoBullseye.escudoOn == false && !estouDentroDeAlgumaCorrotina) {
                    passivaLigada = false;
                    tempoPassadoDaPassiva = parent.tempoParaVaporLigarAssalto;
                }
            }
        }
    }
    IEnumerator CorrotinaPassivaVapor() {
        estouDentroDeAlgumaCorrotina = true;
        parent.anim.SetBool("Walking", false);

        parent.anim.SetTrigger("Urro");

        AnimatorStateInfo animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);

        while (!animInfo.IsName("Urro")) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        parent.aManager.TocarSomDoJogo(parent.aManager.somUrro);

        while (animInfo.normalizedTime < 1) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        parent.vidaDoBullseye.ReceberEscudo(parent.quantiaDeEscudoQueRecebe);
        passivaLigada = true;
        tempoAndando = parent.StartCoroutine(TempoAndando());
        estouDentroDeAlgumaCorrotina = false;
    }
    #endregion

    #region Métodos Ritmo de Batalha
    void RitmoDeBatalha() {
        if (!estouDentroDeAlgumaCorrotina) {
            if (podeAtacar) {
                EscolherUmAtaque();
            }
            else {
                AndarERotacionar();
            }
        }
    }

    void EscolherUmAtaque() {
        float distancia = DistanciaAteOJogador();

        if (!estouDentroDeAlgumaCorrotina) {
            if (distancia < parent.distanciaMuitoPerto) {
                AndarERotacionar();
            }
            else if (distancia <= parent.distanciaPerto) {
                TentarAtivarPisada();
            }
            else if (distancia <= parent.distanciaMedia && distancia > parent.distanciaPerto) {
                TentarAtivarChifrada();
            }
            else if (distancia <= parent.distanciaLonge && distancia > parent.distanciaMedia) {
                TentarAtivarAtaquesDistantes();
            }
            else {
                AndarERotacionar();
            }
        }
    }

    void TentarAtivarPisada() {
        if (!estouDentroDaCorrotinaPisada) {
            corrotinaDaPisada = parent.StartCoroutine(AtaquePisada());
        }
        else {
            AndarERotacionar();
        }
    }

    void TentarAtivarChifrada() {
        if (!estouDentroDaCorrotinaChifrada) {
            corrotinaDaChifrada = parent.StartCoroutine(AtaqueChifrada());
        }
        else {
            AndarERotacionar();
        }
    }

    void TentarAtivarAtaquesDistantes() {
        if (!estouDentroDaCorrotinaJogarPedra && !estouDentroDaCorrotinaSaltoSupremo) {
            int aux = Random.Range(0, 2);
            if (aux == 0) {
                corrotinaJogarPedra = parent.StartCoroutine(AtaqueJogarPedra());
            }
            else {
                corrotinaSaltoSupremo = parent.StartCoroutine(AtaqueSaltoSupremo());
            }
        }
        else {
            AndarERotacionar();
        }
    }

    void AndarERotacionar() {
        // Andar

        parent.anim.SetBool("Walking", true);
        parent.transform.position = Vector3.MoveTowards(parent.transform.position,
            PontoDaDistanciaPerto(), parent.velocidadeDeAndar * Time.deltaTime);

        

        // Rotacionar
        Vector3 direcaoDoJogador = jogador.transform.position - parent.transform.position;
        float angulo = Mathf.Atan2(direcaoDoJogador.z, direcaoDoJogador.x) * -Mathf.Rad2Deg;
        Quaternion anguloAlvo = Quaternion.Euler(0, angulo, 0);
        parent.transform.rotation = Quaternion.Slerp(parent.transform.rotation, anguloAlvo,  4 * Time.deltaTime);
    }
    float DistanciaAteOJogador() {
        float distancia = Vector3.Distance(parent.transform.position, jogador.transform.position);
        return distancia;
    }
    Vector3 PontoDaDistanciaPerto() {
        Vector3 newPos = jogador.transform.position;
        Ray ray = new(newPos, parent.transform.position);
        Vector3 posicaoNaReta = ray.GetPoint(parent.distanciaMuitoPerto);
        return new Vector3 (posicaoNaReta.x, parent.transform.position.y, posicaoNaReta.z);

    }
    IEnumerator AtaquePisada() {
        estouDentroDeAlgumaCorrotina = true;
        estouDentroDaCorrotinaPisada = true;
        parent.anim.SetBool("Walking", false);

        AnimatorStateInfo animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        parent.anim.SetTrigger("Punch");

        while (!animInfo.IsName("Punch")) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        while(animInfo.normalizedTime < 0.7f) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        parent.pisadaGameObject.GetComponent<DanoGenerico>().dano = parent.danoDaPisada;
        parent.aManager.TocarSomDoJogo(parent.aManager.somImpactoPisada);
        parent.pisadaGameObject.SetActive(true);

        yield return new WaitForSeconds(parent.tempoQueAPisadaGameObjectFicaLigada);
        parent.pisadaGameObject.SetActive(false);


        yield return new WaitForSeconds(parent.tempoEntreOsAtaques);
        tempoAndando = parent.StartCoroutine(TempoAndando());
        estouDentroDeAlgumaCorrotina = false;

        yield return new WaitForSeconds(parent.cooldownEntreAsPisadas);
        estouDentroDaCorrotinaPisada = false;

    } // concluido animações

    IEnumerator AtaqueChifrada() {
        estouDentroDeAlgumaCorrotina = true;
        estouDentroDaCorrotinaChifrada = true;
        parent.anim.SetBool("Walking", false);
        parent.anim.SetBool("Running", true);
        parent.aManager.TocarSomDoJogo(parent.aManager.somChifrada);

        Ray ray = new(jogador.transform.position, parent.transform.position);
        Vector3 alvo = ray.GetPoint(parent.distanciaEntreOJogadorEOFinalDaChifrada);

        
        parent.chifradaHitBox.GetComponent<DanoGenerico>().dano = parent.danoDaChifrada;
        parent.chifradaHitBox.SetActive(true);
        parent.transform.DOMove(new Vector3(alvo.x, parent.transform.position.y, alvo.z), parent.tempoDeDuracaoDoAtaqueChifrada).
            SetEase(Ease.Linear).OnComplete(() =>
        {
            // Desligar animacaoChifrada
            parent.chifradaHitBox.SetActive(false);
            parent.anim.SetBool("Running", false);
            parent.aManager.dicionarioSFX[parent.aManager.somChifrada].stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        });

        yield return new WaitForSeconds(parent.tempoDeDuracaoDoAtaqueChifrada + parent.tempoEntreOsAtaques);
        estouDentroDeAlgumaCorrotina = false;
        tempoAndando = parent.StartCoroutine(TempoAndando());

        yield return new WaitForSeconds(parent.cooldownEntreAsChifradas);
        estouDentroDaCorrotinaChifrada = false;
    } // animações prontas

    IEnumerator AtaqueJogarPedra() {
        estouDentroDeAlgumaCorrotina = true;
        estouDentroDaCorrotinaJogarPedra = true;
        parent.anim.SetBool("Walking", false);
        parent.listaPedra[0].GetComponent<PedraBullseye>().alvo = jogador.transform.position;

        AnimatorStateInfo animInfo = parent.anim.GetCurrentAnimatorStateInfo(1);

        parent.anim.SetTrigger("Throw");

        while (!animInfo.IsName("Throw")) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(1);
        }

        while (animInfo.normalizedTime < 0.5f) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(1);
        }

        parent.aManager.TocarSomDoJogo(parent.aManager.somJogandoAPedraBullseye);

        parent.listaPedra[0].transform.position = parent.posicaoInicialDaPedra.position;
        parent.listaPedra[0].GetComponent<DanoGenerico>().dano = parent.danoDaPedraAssalto;
        parent.listaPedra[0].gameObject.SetActive(true);       

        yield return new WaitForSeconds(parent.tempoEntreOsAtaques);
        tempoAndando = parent.StartCoroutine(TempoAndando());
        estouDentroDeAlgumaCorrotina = false;

        yield return new WaitForSeconds(parent.cooldownEntreAsPedras);
        estouDentroDaCorrotinaJogarPedra = false;
    } // animações prontas

    IEnumerator AtaqueSaltoSupremo() {
        estouDentroDeAlgumaCorrotina = true;
        estouDentroDaCorrotinaSaltoSupremo = true;
        parent.anim.SetBool("Walking", false);

        Ray ray = new(jogador.transform.position, parent.transform.position);
        Vector3 alvo = ray.GetPoint(parent.distanciaEntreOJogadorEOFinalDoSalto);

        parent.anim.SetTrigger("Jump");

        parent.aManager.TocarSomDoJogo(parent.aManager.somPuloBullseye);

        parent.transform.DOJump(alvo, parent.forcaDoSaltoSupremo, 1, parent.duracaoDoSaltoSupremo).SetEase(Ease.Linear).OnComplete(
            () =>
            {
                // Ligar AudioDoImpacto
                parent.impactoDoSaltoGameObject.GetComponent<DanoGenerico>().dano = parent.danoDoImpactoDoSaltoSupremo;
                parent.impactoDoSaltoGameObject.SetActive(true);
                parent.aManager.TocarSomDoJogo(parent.aManager.somImpactoDoPuloBullseye);
            });

        yield return new WaitForSeconds(parent.duracaoDoSaltoSupremo + parent.tempoQueOImpactoGameObjectFicaLigado);
        parent.impactoDoSaltoGameObject.SetActive(false);


        yield return new WaitForSeconds(parent.tempoEntreOsAtaques);
        tempoAndando = parent.StartCoroutine(TempoAndando());
        estouDentroDeAlgumaCorrotina = false;

        yield return new WaitForSeconds(parent.cooldownEntreOsSaltos);
        estouDentroDaCorrotinaSaltoSupremo = false;
    } // animações prontas


    #endregion
}
