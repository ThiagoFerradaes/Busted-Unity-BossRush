using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System;

public class Vida : MonoBehaviour {
    #region Variáveis
    [Header("Tipo de objeto")]
    public TipoDeObjetoComVida tipoDoObjeto;

    [Header("Atributos")]
    [SerializeField] float vidaBase;
    [SerializeField] float danoExtraCalor;
    [SerializeField] bool capituloTres;

    [Header("Componentes")]
    [SerializeField] AudioManager aManager;
    [SerializeField] SkinnedMeshRenderer characterMeshRenderer;
    bool estouNaCorrotinaPersonagemPiscando;

    public static event Action OnPlayerDamage;

    [Header("Escudo e Debuff")]
    [SerializeField] GameObject[] objetosDoEscudo;
    [SerializeField] GameObject[] objetosDebuff;
    [SerializeField] MeshRenderer[] materiaisDosEscudos;
    [SerializeField] Material materialDaPiscada;
    [SerializeField] float tempoEntreAsPiscadas;
    [SerializeField] float quantidadeDeVezesQuePisca;
    Coroutine corrotinaDoTempoDoEscudo;
    bool estouNaCorrotinaEscudoPiscando;

    // Vida
    [HideInInspector] public float vidaAtual;
    [HideInInspector] public float vidaMaxima;
    [HideInInspector] public float escudoAtual;

    // condições
    [HideInInspector] public bool debuff;
    [HideInInspector] public bool escudoOn;
    [HideInInspector] public float tamanhoDoEscudo;
    [HideInInspector] public bool possoLevarDano = true;
    #endregion

    #region Métodos Públicos
    public void ReceberEscudo(float quantidade) {
        escudoOn = true;
        tamanhoDoEscudo += quantidade;
        escudoAtual += quantidade;
        aManager?.TocarSomDoJogo(aManager.somDoJogadorRecebendoEscudo);
    }
    public void ZerarEscudo() {
        escudoAtual = 0;
        tamanhoDoEscudo = 0;
        aManager?.TocarSomDoJogo(aManager.somDoJogadorQuebrandoOEscudo);

        if (corrotinaDoTempoDoEscudo != null) {
            StopCoroutine(corrotinaDoTempoDoEscudo);
        }
    }
    public void ReceberDano(float dano) {
        if (!possoLevarDano) return;

        if (escudoOn) {
            float excedenteDeDano = dano - escudoAtual;
            if (dano >= escudoAtual) {
                ZerarEscudo();
                ChecandoDebuffProDano(false, excedenteDeDano);
            }
            else {
                if (tipoDoObjeto == TipoDeObjetoComVida.Bullseye || tipoDoObjeto == TipoDeObjetoComVida.Bones) {
                    aManager?.TocarSomDoJogo(aManager.somDoInimigoLevandoDanoNoEscudo);
                }
                else {
                    aManager?.TocarSomDoJogo(aManager.somDoJogadorLevandoDanoNoEscudo);
                }
                ChecandoDebuffProDano(true, dano);
                if (!estouNaCorrotinaEscudoPiscando) {
                    StartCoroutine(EscudoPiscando());
                }
            }
        }
        else {
            if (tipoDoObjeto == TipoDeObjetoComVida.Bullseye || tipoDoObjeto == TipoDeObjetoComVida.Bones) {
                aManager?.TocarSomDoJogo(aManager.somDoInimigoLevandoDanoNaVida);
            }
            else {
                aManager?.TocarSomDoJogo(aManager.somDoJogadorLevandoDanoNaVida);
            }
            ChecandoDebuffProDano(false, dano);

            if (tipoDoObjeto == TipoDeObjetoComVida.Bullseye || tipoDoObjeto == TipoDeObjetoComVida.Bones) {
                if (!estouNaCorrotinaPersonagemPiscando) {
                    StartCoroutine(PersonagemPiscado());
                }
            }

            else if (tipoDoObjeto == TipoDeObjetoComVida.Jogador) {
                OnPlayerDamage?.Invoke();
            }

        }
        if (!capituloTres && tipoDoObjeto == TipoDeObjetoComVida.Bones) {
            Bones parent = GetComponent<Bones>();
            if (parent.estadoAtual == parent.estadoUm) {
                parent.quantiaDeFuria++;
            }
        }
    }
    public void CurarVida(float cura) {
        aManager?.TocarSomDoJogo(aManager.somDeCura);
        vidaAtual += cura;
    }
    public void TemporizadorDoEscudo(float tempoDoEscudo) {

        if (corrotinaDoTempoDoEscudo != null) {
            StopCoroutine(corrotinaDoTempoDoEscudo);
        }

        corrotinaDoTempoDoEscudo = StartCoroutine(EscudoTempo(tempoDoEscudo));
    }

    #endregion

    #region Métodos de Início
    private void Start() {
        if (tipoDoObjeto == TipoDeObjetoComVida.Jogador) {
            SetarVidaJogador();
        }
        else {
            SetarVidaInimigo();
        }
    }
    private void OnEnable() {
        if (tipoDoObjeto == TipoDeObjetoComVida.Invocacao) {
            SetarVidaInimigo();
        }
    }
    public void SetarVidaJogador() {
        vidaMaxima = vidaBase + (Global.VidaMaxima * Global.VidaBase);
        vidaAtual = vidaMaxima;
    }
    public void SetarVidaInimigo() {
        vidaMaxima = vidaBase;
        vidaAtual = vidaMaxima;
    }

    #endregion

    #region Métodos do Update
    private void Update() {
        // Garantindo que a vida atual não passe da vida máxima caso se cure
        LimiteDaVida();

        // Coordenando a vida do escudo com a booleana de escudo ativo ou não
        ChecandoEscudo();

        // Trocando material caso esteja em debuff
        EstouEmDebuff();

        // Se vida < 0 = morte
        Morte();

    }
    void LimiteDaVida() {
        //vidaAtual = Mathf.Min(vidaAtual, vidaMaxima);
        vidaAtual = Mathf.Clamp(vidaAtual, 0, vidaMaxima);
    }
    private void ChecandoEscudo() {
        escudoOn = escudoAtual > 0;
        escudoAtual = Mathf.Max(escudoAtual, 0);
        tamanhoDoEscudo = escudoOn ? tamanhoDoEscudo : 0;

        if (tipoDoObjeto == TipoDeObjetoComVida.Jogador || tipoDoObjeto == TipoDeObjetoComVida.Bullseye) {
            foreach (GameObject escudo in objetosDoEscudo) {
                escudo.SetActive(escudoOn);
            }
        }
    }
    void EstouEmDebuff() {

        foreach (GameObject debuffObject in objetosDebuff) {
            debuffObject.SetActive(debuff);
        }

    }
    void Morte() {
        if (vidaAtual <= 0 && tipoDoObjeto == TipoDeObjetoComVida.Invocacao) {
            transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBounce).OnComplete(() => gameObject.SetActive(false));
        }
    }
    #endregion

    #region Métodos Privados
    IEnumerator EscudoTempo(float tempoDoEscudo) {
        yield return new WaitForSeconds(tempoDoEscudo);
        ZerarEscudo();
    }
    void ChecandoDebuffProDano(bool usandoEscudo, float danoAReceber) {
        if (debuff) {
            if (usandoEscudo) {
                escudoAtual -= (danoAReceber * danoExtraCalor);
            }
            else {
                vidaAtual -= (danoAReceber * danoExtraCalor);
            }
        }
        else {
            if (usandoEscudo) {
                escudoAtual -= (danoAReceber);
            }
            else {  
                vidaAtual -= (danoAReceber);
            }
        }
    }

    IEnumerator EscudoPiscando() {
        estouNaCorrotinaEscudoPiscando = true;
        Material materialOriginalDoEscudo = materiaisDosEscudos[0].material;

        for (int i = 0; i < quantidadeDeVezesQuePisca; i++) {
            foreach(MeshRenderer mesh in materiaisDosEscudos) {
                mesh.material = materialDaPiscada;
            }

            yield return new WaitForSeconds(tempoEntreAsPiscadas);

            foreach (MeshRenderer mesh in materiaisDosEscudos) {
                mesh.material = materialOriginalDoEscudo;
            }

            yield return new WaitForSeconds(tempoEntreAsPiscadas);
        }

        estouNaCorrotinaEscudoPiscando = false;
    }

    IEnumerator PersonagemPiscado() {
        estouNaCorrotinaPersonagemPiscando = true;
        Material materialOriginalDoEscudo = characterMeshRenderer.material;

        for (int i = 0; i < quantidadeDeVezesQuePisca; i++) {
            characterMeshRenderer.material = materialDaPiscada;

            yield return new WaitForSeconds(tempoEntreAsPiscadas);

            characterMeshRenderer.material = materialOriginalDoEscudo;

            yield return new WaitForSeconds(tempoEntreAsPiscadas);
        }

        estouNaCorrotinaPersonagemPiscando = false;
    }

    #endregion

}
