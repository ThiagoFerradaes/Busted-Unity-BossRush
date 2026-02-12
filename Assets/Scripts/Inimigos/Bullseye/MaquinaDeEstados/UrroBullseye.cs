using DG.Tweening;
using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class UrroBullseye : EstadosBullseye {

    #region Variáveis
    // Personagens
    private Bullseye parent;
    private Controller jogador;

    // Relacionado a passiva
    Coroutine corrotinaPassiva;
    Coroutine corrotinaSobrecarga;
    bool ligarPassiva;
    bool primeiraPassiva;
    bool segundaPassiva;
    bool estouSobreCarregado;
    bool entreNaSobreCarga = true;

    // Relacionado a ordem dos urros
    bool estouEmAlgumaCorrotina;
    bool podeUrrarVermelho;

    // Corrotinas Urros
    Coroutine corrotinaUrroVermelho;
    Coroutine corrotinaUrroAzul;
    Coroutine corrotinaUrroAmarelo;
    Coroutine corrotinaUrroRoxo;
    #endregion

    #region Métodos Básicos
    public override void EntrarNoEstado(Bullseye inimigo) {

        DefinindoPersonagens(inimigo);

        CriarPoolings();

        ligarPassiva = true;
    }
    void DefinindoPersonagens(Bullseye inimigo) {
        parent = inimigo;
        jogador = parent.jogador;
        parent.anim.SetBool("Walking", false);
    }
    void CriarPoolings() {
        parent.CriarPoolingPedraAvalanche();
        parent.CriarPoolingSaqueadores();
    }
    public override void UpdateDoEstado() {
        // Checando a vida
        CheckLife();

        // Definindo o ritmo de ações do Bullseye
        RitmoDeBatalha();
    }
    #endregion

    #region Métodos CheckLife

    void CheckLife() {
        if (parent.vidaDoBullseye.vidaAtual <= (parent.vidaDoBullseye.vidaMaxima * 0.32f) && !primeiraPassiva) {
            parent.vidaDoBullseye.vidaAtual = parent.vidaDoBullseye.vidaMaxima * 0.32f;
            parent.vidaDoBullseye.possoLevarDano = false;
            primeiraPassiva = true;
            ligarPassiva = true;
        }
        else if (parent.vidaDoBullseye.vidaAtual <= (parent.vidaDoBullseye.vidaMaxima * 0.16f) && !segundaPassiva) {
            parent.vidaDoBullseye.vidaAtual = parent.vidaDoBullseye.vidaMaxima * 0.16f;
            parent.vidaDoBullseye.possoLevarDano = false;
            segundaPassiva = true;
            ligarPassiva = true;
        }
        else if (parent.vidaDoBullseye.vidaAtual <= 0) {
            // Morte
        }
    }
    #endregion

    #region Métodos RitmoDeBatalha
    void RitmoDeBatalha() {
        if (!estouEmAlgumaCorrotina) {
            if (ligarPassiva) {
                corrotinaPassiva = parent.StartCoroutine(PassivaVapor());
            }
            else {
                if (estouSobreCarregado) {
                    corrotinaSobrecarga = parent.StartCoroutine(SobreCarga());
                }
                else {
                    EscolherUmUrro();
                }
            }
        }
    }
    IEnumerator PassivaVapor() {
        estouEmAlgumaCorrotina = true;
        ligarPassiva = false;

        parent.anim.SetBool("Dizzy", false);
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
        estouEmAlgumaCorrotina = false;
        podeUrrarVermelho = true;
        parent.vidaDoBullseye.possoLevarDano = true;
    }
    IEnumerator SobreCarga() {
        if (entreNaSobreCarga) {
            entreNaSobreCarga = false;
            parent.anim.SetBool("Dizzy", true);
            yield return new WaitForSeconds(parent.tempoDeSobreCargaUrro);
            parent.anim.SetBool("Dizzy", false);
            estouSobreCarregado = false;
            entreNaSobreCarga = true;
        }
    }
    void EscolherUmUrro() {
        if (podeUrrarVermelho) {
            corrotinaUrroVermelho = parent.StartCoroutine(UrroVermelho());
            podeUrrarVermelho = false;
        }
        else {
            int aux = Random.Range(0, 3);
            switch (aux) {
                case 0:
                    corrotinaUrroAzul = parent.StartCoroutine(UrroAzul());
                    break;
                case 1:
                    corrotinaUrroAmarelo = parent.StartCoroutine(UrroAmarelo());
                    break;
                case 2:
                    corrotinaUrroRoxo = parent.StartCoroutine(UrroRoxo());
                    break;
            }
        }
    }
    IEnumerator UrroVermelho() {
        estouEmAlgumaCorrotina = true;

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

        parent.anim.SetBool("Charge", true);

        while (!animInfo.IsName("Charge")) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        for (int i = 0; i < parent.listaSaqueadores.Count; i++) {
            if (i % 2 == 0) {
                parent.listaSaqueadores[i].transform.position = PosicaoAleatoriaNaDireita();
            }
            else {
                parent.listaSaqueadores[i].transform.position = PosicaoAleatoriaNaEsquerda();
            }
            parent.listaSaqueadores[i].SetActive(true);
            yield return new WaitForSeconds(parent.tempoEntreCadaSaqueador - (i / 10));
        }

        parent.anim.SetBool("Charge", false);

        estouEmAlgumaCorrotina = false;
        estouSobreCarregado = true;

    }
    Vector3 PosicaoAleatoriaNaDireita() {
        float z = Random.Range(parent.limiteEmZSaqueadoresBaixo, parent.limiteEmZSaqueadoresCima);
        return new Vector3(parent.xDaParedeDireita, parent.alturaYDosSaqueadores, z);
    }
    Vector3 PosicaoAleatoriaNaEsquerda() {
        float z = Random.Range(parent.limiteEmZSaqueadoresBaixo, parent.limiteEmZSaqueadoresCima);
        return new Vector3(parent.xDaParedeEsquerda, parent.alturaYDosSaqueadores, z);
    }
    IEnumerator UrroAzul() {
        estouEmAlgumaCorrotina = true;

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

        for (int i = 0; i < parent.listaDePedrasAvalanche.Count; i++) {

            parent.anim.SetTrigger("Avalanche");

            do {
                yield return null;
                animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
            } while (!animInfo.IsName("Avalanche"));

            while (animInfo.normalizedTime < 0.8f) {
                yield return null;
                animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
            }
            parent.listaDePedrasAvalanche[i].transform.position = LugarAleatorioDeQuedaPedraAvalancheUrroAzul();
            parent.listaDePedrasAvalanche[i].transform.localScale = Vector3.zero;
            parent.listaDePedrasAvalanche[i].SetActive(true);
            parent.aManager.TocarSomDoJogo(parent.aManager.somAvalancheCaindo);
            yield return new WaitForSeconds(parent.tempoEntreCadaPedraAvalanche);
        }

        estouEmAlgumaCorrotina = false;
        estouSobreCarregado = true;
    }
    Vector3 LugarAleatorioDeQuedaPedraAvalancheUrroAzul() {
        float x = Random.Range(parent.limiteEmXAvalancheEsquerda, parent.limiteEmXAvalancheDireita);
        float z = Random.Range(parent.limiteEmZAvalancheBaixo, parent.limiteEmZAvalancheCima);
        return new Vector3(x, parent.alturaYAvalanche, z);
    }
    IEnumerator UrroAmarelo() {
        estouEmAlgumaCorrotina = true;

        parent.anim.SetTrigger("Urro");
        AnimatorStateInfo animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);

        while (!animInfo.IsName("Urro")) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        parent.aManager.TocarSomDoJogo(parent.aManager.somUrro);

        while (animInfo.normalizedTime < 1f) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        for (int i = 0; i < parent.ondasDeTerremoto.Length; i++) {

            parent.anim.SetTrigger("Terremoto");

            do {
                yield return null;
                animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
            } while (!animInfo.IsName("Terremoto"));

            while (animInfo.normalizedTime < 0.5f) {
                yield return null;
                animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
            }

            parent.anim.SetTrigger("BackFromTerremoto");

            parent.ondasDeTerremoto[i].transform.localScale = parent.scaleOriginalDaOndaDeTerremoto;
            parent.ondasDeTerremoto[i].SetActive(true);
            parent.aManager.TocarSomDoJogo(parent.aManager.somOndaTerremoto);
            yield return new WaitForSeconds(parent.tempoEntreCadaOndaDeTerremoto);
        }
        estouEmAlgumaCorrotina = false;
        estouSobreCarregado = true;
    }
    IEnumerator UrroRoxo() {
        estouEmAlgumaCorrotina = true;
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

        parent.anim.SetBool("Laser", true);

        while (!animInfo.IsName("BeginLaser")) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        while (animInfo.normalizedTime < 0.35f) {
            yield return null;
            animInfo = parent.anim.GetCurrentAnimatorStateInfo(0);
        }

        parent.laserUrroRoxoGameObject.SetActive(true);
        parent.aManager.TocarSomDoJogo(parent.aManager.somLaser);

        yield return new WaitForSeconds(parent.tempoDeDuracaoDoUrroRoxo);

        parent.aManager.dicionarioSFX[parent.aManager.somLaser].stop(STOP_MODE.ALLOWFADEOUT);
        parent.anim.SetBool("Laser", false);
        parent.laserUrroRoxoGameObject.SetActive(false);
        estouEmAlgumaCorrotina = false;
        estouSobreCarregado = true;
    }
    #endregion
}


