using DG.Tweening;
using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class HabilidadesDescricao : MonoBehaviour {
    #region Variaveis

    [Header("Atributos Gerais")]
    public Controller controllerDoJogador;
    public Transform[] posicoes;
    [SerializeField] Vida vidaJogador;
    [SerializeField] UIdeCombate uiCombate;
    [HideInInspector] public float cooldownDaHabilidadeUmAtual;
    [HideInInspector] public float cooldownHabilidadeUm;
    [HideInInspector] public float cooldownDaHabilidadeDoisAtual;
    [HideInInspector] public float cooldownHabilidadeDois;
    [HideInInspector] public bool habilidadeUmAtiva;
    [HideInInspector] public bool habilidadeDoisAtiva;

    [Header("Chapeu Boomerang")]
    [SerializeField] GameObject chapeuReal;
    [SerializeField] GameObject chapeuPreFab;
    public float danoCausadoPrimeiroContatoChapeu;
    public float danoCausadoChapeuParado;
    public float energiaGeradaChapeu;
    public float tempoEntreOsDanosChapeuParado;
    [SerializeField] float cooldownChapeu;
    public float distanciaQueOChapeuVai;
    public float velocidadeDoChapeu;
    public float tempoQueOChapeuRodaParado;
    public float voltasDoChapeuParado;
    readonly List<GameObject> listaDoChapeu = new();

    [Header("Taxinhas")]
    [SerializeField] GameObject taxinhaPreFab;
    public float danoDeCadaTaxinha;
    public float energiaDeCadaTaxinha;
    [SerializeField] float cooldownTaxinha;
    [SerializeField] int maximoDeTaxinhasNoCampo;
    [SerializeField] float distanciaMaximaDasTaxinhas;
    [SerializeField] float forcaDoPuloTaxinha;
    [SerializeField] float duracaoDoPuloTaxinha;
    [SerializeField] float alturaDasTaxinhas;
    public float tempoDeVidaDasTaxinhas;
    [SerializeField] Vector3[] posicoesDasTaxinhasFilhas;
    readonly List<GameObject> listaDeTaxinhas = new();

    [Header("Bomba Desarme")]
    [SerializeField] GameObject bombaDesarmePreFab;
    public float danoDoDesarme;
    public float energiaGeradaDesarme;
    [SerializeField] float cooldownBombaDesarme;
    [SerializeField] float distanciaMaximaBombaDesarme;
    [SerializeField] float forcaDoPuloBomba;
    [SerializeField] float duracaoPuloBomba;
    [SerializeField] float tempoDaExplosao;
    [SerializeField] float tamanhoDaExplosaoBomba;
    readonly List<GameObject> listaBombaDesarme = new();

    [Header("Posto de Cura")]
    [SerializeField] GameObject postoPrefab;
    [SerializeField] float cooldownPostoDeCura;
    public float duracaoDoPostoDeCura;
    public float intervaloDasCurasPoste;
    public float curaDoPoste;
    readonly List<GameObject> listaPosto = new();

    [Header("Escudo")]
    [SerializeField] float cooldownEscudo;
    [SerializeField] float duracaoEscudo;
    public float velocidadeDeRotacaoDoEscudo;
    public float quantiaDeEscudo;

    [Header("Parede")]
    [SerializeField] GameObject paredePrefab;
    [SerializeField] float cooldownParede;
    public float duracaoDaParede;
    readonly List<GameObject> listaParede = new();

    [Header("Boost")]
    [SerializeField] GameObject boostPreFab;
    [SerializeField] float cooldownBoost;
    [SerializeField] float duracaoDoBoost;
    [SerializeField] float aumentoDeVelocidadeDeAtaqueBoost;
    public float rotacaoDoBoost;
    [HideInInspector] public bool boostLigado;
    [HideInInspector] public float modificacaoDaVelocidadeDeAtaque;
    readonly List<GameObject> listaBoost = new();

    [Header("Distância Maxima")]
    [SerializeField] GameObject distanciaMaximaPreFab;
    [SerializeField] float cooldownDistanciaMaxima;
    [SerializeField] float duracaoDistanciaMaxima;
    [SerializeField] float aumentoDoRangeDistanciaMaxima;
    public float rotacaoDaDistancia;
    [HideInInspector] public bool distanciaMaximaLigada;
    readonly List<GameObject> listaDistanciaMaxima = new();

    [Header("Drone")]
    [SerializeField] DroneHabilidade drone;
    public float velocidadeProDroneChegarNoInimigo;
    [SerializeField] float cooldownDrone;
    [SerializeField] float duracaoDrone;
    [SerializeField] float reducaoDaVida;
    public float velocidadeDoDrone;
    public float tempoDeVolta;
    public float rotacaoDasHelicesDoDrone;

    [Header("Bomba do Drone")]
    [SerializeField] GameObject bombaDronePreFab;
    public float danoDaExplosaoBombaDrone;
    public float energiaRecuperadaBombaDrone;
    public float numeroDeBombas;
    public float cooldownEntreAsBombasDoDrone;
    public float tempoEntreCadaBombaDrone;
    public float alturaDeQuedaDaBombaDrone;
    public float tempoDaQuedaDaBombaDrone;
    public float tempoDaExplosaoDaBombaDrone;
    public float tamanhoDaExplosaoDaBombaDrone;
    public List<GameObject> listaBombaDrone = new();
    #endregion

    #region Métodos
    private void Start() {
        CriarPooling(Global.HabilidadeUm);
        CriarPooling(Global.HabilidadeDois);
        cooldownHabilidadeUm = DefinirCooldown(Global.HabilidadeUm);
        cooldownHabilidadeDois = DefinirCooldown(Global.HabilidadeDois);
    }
    private void Update() {
        cooldownDaHabilidadeUmAtual -= Time.deltaTime;
        cooldownDaHabilidadeDoisAtual -= Time.deltaTime;

        if (cooldownDaHabilidadeUmAtual <= 0) {
            cooldownDaHabilidadeUmAtual = 0;
        }
        if (cooldownDaHabilidadeDoisAtual <= 0) {
            cooldownDaHabilidadeDoisAtual = 0;
        }

    }
    private void JogadorPode(bool permissao) {
        Global.JogadorPodeAtirar = permissao;
        Global.JogadorPodeUsarHabilidade = permissao;
        Global.JogadorPodeUsarSupremo = permissao;
    }
    public void UsarHabilidadeUm() {
        UsarHabilidade(Global.HabilidadeUm, 1);
    }
    public void UsarHabilidadeDois() {
        UsarHabilidade(Global.HabilidadeDois, 2);
    }
    void UsarHabilidade(HabilidadesBasicas habilidade, int index) {
        switch (habilidade) {
            case HabilidadesBasicas.Boomerang:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0) {
                    
                    HabilidadeBoomerang();
                    cooldownDaHabilidadeUmAtual = cooldownChapeu;

                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0) {

                    HabilidadeBoomerang();
                    cooldownDaHabilidadeDoisAtual = cooldownChapeu;

                }
                break;
            case HabilidadesBasicas.Bomba_Eletrica:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0) {
                    HabilidadeBombaDesarme();
                    cooldownDaHabilidadeUmAtual = cooldownBombaDesarme;
                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0) {
                    HabilidadeBombaDesarme();
                    cooldownDaHabilidadeDoisAtual = cooldownBombaDesarme;
                }
                break;
            case HabilidadesBasicas.Tachinhas:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0) {
                    HabilidadeTaxinhas();
                    cooldownDaHabilidadeUmAtual = cooldownTaxinha;
                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0) {
                    HabilidadeTaxinhas();
                    cooldownDaHabilidadeDoisAtual = cooldownTaxinha;
                }
                break;
            case HabilidadesBasicas.Boost:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0 && !boostLigado) {
                    HabilidadeBoost();
                    habilidadeUmAtiva = true;
                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0 && !boostLigado) {
                    HabilidadeBoost();
                    habilidadeDoisAtiva = true;
                }
                break;
            case HabilidadesBasicas.Distancia_Aumentada:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0 && !distanciaMaximaLigada) {
                    HabilidadeDistanciaMaxima();
                    habilidadeUmAtiva = true;
                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0 && !distanciaMaximaLigada) {
                    HabilidadeDistanciaMaxima();
                    habilidadeDoisAtiva = true;
                }
                break;
            case HabilidadesBasicas.Drone:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0 && !habilidadeUmAtiva) {
                    HabilidadeDrone();
                    habilidadeUmAtiva = true;
                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0 && !habilidadeDoisAtiva) {
                    HabilidadeDrone();
                    habilidadeDoisAtiva = true;
                }
                break;
            case HabilidadesBasicas.PostoDeCura:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0 && !habilidadeUmAtiva) {
                    HabilidadePostoDeCura();
                    habilidadeUmAtiva = true;
                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0 && !habilidadeDoisAtiva) {
                    HabilidadePostoDeCura();
                    habilidadeDoisAtiva = true;
                }
                break;
            case HabilidadesBasicas.Escudo:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0 && !habilidadeUmAtiva) {
                    HabilidadeEscudo();
                    cooldownDaHabilidadeUmAtual = cooldownEscudo;
                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0 && !habilidadeDoisAtiva) {
                    HabilidadeEscudo();
                    cooldownDaHabilidadeDoisAtual = cooldownEscudo;
                }
                break;
            case HabilidadesBasicas.ConstrucaoDeParede:
                if (index == 1 && cooldownDaHabilidadeUmAtual == 0 && !habilidadeUmAtiva) {
                    HabilidadeParede();
                    habilidadeUmAtiva = true;
                }
                else if (index == 2 && cooldownDaHabilidadeDoisAtual == 0 && !habilidadeDoisAtiva) {
                    HabilidadeParede();
                    habilidadeDoisAtiva = true;
                }
                break;
        }
    }
    public void DefinirHabilidade(int index, HabilidadesBasicas habilidadeAntigaUm, HabilidadesBasicas habilidadeAntigaDois) {
        switch (index) {
            case 0:
                LimparHabilidadesDoCampo(habilidadeAntigaUm);
                CriarPooling(Global.HabilidadeUm);
                cooldownHabilidadeUm = DefinirCooldown(Global.HabilidadeUm);
                cooldownDaHabilidadeUmAtual = 0f;
                habilidadeUmAtiva = false;
                uiCombate.TrocarImagemHabilidadeUm();
                break;
            case 1:
                LimparHabilidadesDoCampo(habilidadeAntigaDois);
                CriarPooling(Global.HabilidadeDois);
                cooldownHabilidadeDois = DefinirCooldown(Global.HabilidadeDois);
                cooldownDaHabilidadeDoisAtual = 0f;
                habilidadeDoisAtiva = false;
                uiCombate.TrocarImagemHabilidadeDois();
                break;
            case 2:
                LimparHabilidadesDoCampo(habilidadeAntigaUm);
                LimparHabilidadesDoCampo(habilidadeAntigaDois);
                CriarPooling(Global.HabilidadeUm);
                CriarPooling(Global.HabilidadeDois);
                cooldownHabilidadeUm = DefinirCooldown(Global.HabilidadeUm);
                cooldownHabilidadeDois = DefinirCooldown(Global.HabilidadeDois);
                cooldownDaHabilidadeUmAtual = 0f;
                cooldownDaHabilidadeDoisAtual = 0f;
                habilidadeUmAtiva = false;
                habilidadeDoisAtiva = false;
                uiCombate.TrocarImagemHabilidadeUm();
                uiCombate.TrocarImagemHabilidadeDois();
                break;
        }

    }
    public void LimparHabilidadesDoCampo(HabilidadesBasicas habilidadeASerLimpada) {
        if (controllerDoJogador.tutorial) {
            switch (habilidadeASerLimpada) {
                case (HabilidadesBasicas.Boomerang):
                    HabilidadeChapeu chapeu = FindObjectOfType<HabilidadeChapeu>(true);
                    listaDoChapeu.Clear();
                    chapeu?.transform.DOKill();
                    chapeu?.Destruir();
                    LigarChapeu();
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somChapeuDano)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somChapeuDano].stop(STOP_MODE.IMMEDIATE);
                    }
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somChapeuIndo)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somChapeuIndo].stop(STOP_MODE.IMMEDIATE);
                    }
                    break;
                case (HabilidadesBasicas.Tachinhas):
                    HabilidadeTaxinha[] taxinhas = FindObjectsOfType<HabilidadeTaxinha>(true);
                    listaDeTaxinhas.Clear();
                    foreach (HabilidadeTaxinha taxinha in taxinhas) {
                        taxinha?.transform.DOKill();
                        taxinha?.Destruir();
                    }
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDeAlgoCaindo)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDeAlgoCaindo].stop(STOP_MODE.IMMEDIATE);
                    }
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDasTachinhas)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDasTachinhas].stop(STOP_MODE.IMMEDIATE);
                    }
                    break;
                case (HabilidadesBasicas.Bomba_Eletrica):
                    HabilidadeBombaDesarne bomba = FindObjectOfType<HabilidadeBombaDesarne>(true);
                    listaBombaDesarme.Clear();
                    bomba?.transform.DOKill();
                    bomba?.Destruir();
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDeAlgoCaindo)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDeAlgoCaindo].stop(STOP_MODE.IMMEDIATE);
                    }
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDaExplosaoDesarme)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDaExplosaoDesarme].stop(STOP_MODE.IMMEDIATE);
                    }
                    break;
                case (HabilidadesBasicas.Boost):
                    if (boostLigado) {
                        StopCoroutine("TempoDeVidaDoBoost");
                        BuffBoost(false);
                    }
                    BoostHabilidade boost = FindObjectOfType<BoostHabilidade>(true);
                    listaBoost.Clear();
                    boost?.transform.DOKill();
                    boost?.Destruir();
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDaHabilidadeBoostVelocidade)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDaHabilidadeBoostVelocidade].stop(STOP_MODE.IMMEDIATE);
                    }
                    break;
                case (HabilidadesBasicas.Distancia_Aumentada):
                    StopCoroutine("TempoDistanciaMaxima");
                    BuffDistanciaMaxima(false);
                    DistanciaMaximaHabilidade dist = FindObjectOfType<DistanciaMaximaHabilidade>(true);
                    listaDistanciaMaxima.Clear();
                    dist?.Destruir();
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDaHabilidadeDistanciaMaxima)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDaHabilidadeDistanciaMaxima].stop(STOP_MODE.IMMEDIATE);
                    }
                    break;
                case (HabilidadesBasicas.PostoDeCura):
                    StopCoroutine("TempoDeVidaPostoDeCura");
                    PostoDeCuraHabilidade posto = FindObjectOfType<PostoDeCuraHabilidade>(true);
                    listaPosto.Clear();
                    posto?.Destruir();
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDoPosteSendoColocado)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDeAlgoCaindo].stop(STOP_MODE.IMMEDIATE);
                    }
                    controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDoPosteSendoColocado].stop(STOP_MODE.IMMEDIATE);
                    break;
                case (HabilidadesBasicas.Escudo):
                    vidaJogador.ZerarEscudo();
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDoJogadorRecebendoEscudo)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDoJogadorRecebendoEscudo].stop(STOP_MODE.IMMEDIATE);
                    }
                    break;
                case (HabilidadesBasicas.ConstrucaoDeParede):
                    StopCoroutine("TempoDeVidaDaParede");
                    ParedeHabilidade parede = FindObjectOfType<ParedeHabilidade>(true);
                    listaParede.Clear();
                    parede?.Destruir();
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDaParedeSendoColocada)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDaParedeSendoColocada].stop(STOP_MODE.IMMEDIATE);
                    }
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDaParedeQuebrando)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDaParedeQuebrando].stop(STOP_MODE.IMMEDIATE);
                    }
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDoDanoNaParede)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDoDanoNaParede].stop(STOP_MODE.IMMEDIATE);
                    }
                    break;
                case (HabilidadesBasicas.Drone):
                    drone.InterromperAtaqueDrone();
                    StopCoroutine("TempoDeVidaDrone");
                    DroneDesativo();
                    BombaDroneHabilidade[] bombasDrone = FindObjectsOfType<BombaDroneHabilidade>(true);
                    listaBombaDrone.Clear();
                    foreach (BombaDroneHabilidade b in bombasDrone) {
                        b?.transform.DOKill();
                        b?.Destruir();
                    }
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDeAlgoCaindo)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDeAlgoCaindo].stop(STOP_MODE.IMMEDIATE);
                    }
                    if (controllerDoJogador.audio.dicionarioSFX.ContainsKey(controllerDoJogador.audio.somDaBombaDroneExplodindo)) {
                        controllerDoJogador.audio.dicionarioSFX[controllerDoJogador.audio.somDaBombaDroneExplodindo].stop(STOP_MODE.IMMEDIATE);
                    }
                    break;
            }
        }
    }
    void CriarPooling(HabilidadesBasicas habilidade) {
        switch (habilidade) {
            case HabilidadesBasicas.Boomerang:
                GameObject chapeu = Instantiate(chapeuPreFab);
                chapeu.SetActive(false);
                listaDoChapeu.Add(chapeu);
                break;
            case HabilidadesBasicas.Tachinhas:
                for (int i = 0; i < maximoDeTaxinhasNoCampo * 13; i++) {
                    GameObject taxinha = Instantiate(taxinhaPreFab);
                    taxinha.SetActive(false);
                    listaDeTaxinhas.Add(taxinha);
                }
                break;
            case HabilidadesBasicas.Bomba_Eletrica:
                GameObject bomba = Instantiate(bombaDesarmePreFab);
                bomba.SetActive(false);
                listaBombaDesarme.Add(bomba);
                break;
            case HabilidadesBasicas.Boost:
                GameObject boost = Instantiate(boostPreFab);
                boost.SetActive(false);
                listaBoost.Add(boost);
                break;
            case HabilidadesBasicas.Distancia_Aumentada:
                GameObject dist = Instantiate(distanciaMaximaPreFab);
                dist.SetActive(false);
                listaDistanciaMaxima.Add(dist);
                break;
            case HabilidadesBasicas.Drone:
                for (int i = 0; i < numeroDeBombas; i++) {
                    GameObject aux = Instantiate(bombaDronePreFab);
                    aux.SetActive(false);
                    listaBombaDrone.Add(aux);
                }
                break;
            case HabilidadesBasicas.PostoDeCura:
                GameObject posto = Instantiate(postoPrefab);
                posto.SetActive(false);
                listaPosto.Add(posto);
                break;
            case HabilidadesBasicas.Escudo:
                break;
            case HabilidadesBasicas.ConstrucaoDeParede:
                GameObject parede = Instantiate(paredePrefab);
                parede.SetActive(false);
                listaParede.Add(parede);
                break;
        }
    }
    float DefinirCooldown(HabilidadesBasicas basicas) {
        switch (basicas) {
            case (HabilidadesBasicas.Boomerang):
                return cooldownChapeu;
            case (HabilidadesBasicas.Bomba_Eletrica):
                return cooldownBombaDesarme;
            case (HabilidadesBasicas.Tachinhas):
                return cooldownTaxinha;
            case (HabilidadesBasicas.Boost):
                return cooldownBoost;
            case (HabilidadesBasicas.Distancia_Aumentada):
                return cooldownDistanciaMaxima;
            case (HabilidadesBasicas.Drone):
                return cooldownDrone;
            case (HabilidadesBasicas.PostoDeCura):
                return cooldownPostoDeCura;
            case (HabilidadesBasicas.Escudo):
                return cooldownEscudo;
            case (HabilidadesBasicas.ConstrucaoDeParede):
                return cooldownParede;
            default:
                break;
        }
        return 0f;
    }
    #endregion

    #region Habilidades
    #region Chapéu Boomerang
    void HabilidadeBoomerang() {
        StartCoroutine(EsperarAnimacaoDoChapeu());
    }
    IEnumerator EsperarAnimacaoDoChapeu() {

        controllerDoJogador.anim.SetTrigger("Arremesso");
        AnimatorStateInfo animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);

        while (!animInfo.IsName("Arremesso")) {
            yield return null;
            animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);
        }

        while (animInfo.normalizedTime < 0.55f) {
            yield return null;
            animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);
            JogadorPode(false);
        }

        JogadorPode(true);
        GameObject chapeu = listaDoChapeu[0];
        chapeu.GetComponent<HabilidadeChapeu>().estouEmAtaque = true;
        chapeuReal.SetActive(false);
        chapeu.SetActive(true);
    }
    public void LigarChapeu() {
        chapeuReal.SetActive(true);
    }
    #endregion

    #region Taxinhas
    void HabilidadeTaxinhas() {
        StartCoroutine(CorrotinaDasTaxinhas());
    }

    IEnumerator CorrotinaDasTaxinhas() {
        controllerDoJogador.anim.SetTrigger("Throw");
        AnimatorStateInfo animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);
        Vector3 posicaoFinal = PosicaoFinalTaxinha();


        while (!animInfo.IsName("Throw")) {
            yield return null;
            animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);
        }

        while (animInfo.normalizedTime < 0.4f) {
            yield return null;
            animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);
            JogadorPode(false);
        }

        GameObject aux = ObjetoTaxinha();
        aux.transform.SetPositionAndRotation(transform.position, controllerDoJogador.rotacionador.transform.rotation);
        aux.GetComponent<HabilidadeTaxinha>().tempoDeVida = tempoDeVidaDasTaxinhas;
        aux.GetComponent<Collider>().enabled = false;
        aux.SetActive(true);

        controllerDoJogador.audio.TocarSomDoJogo(controllerDoJogador.audio.somDeAlgoCaindo);
        aux.transform.DOJump(new Vector3(posicaoFinal.x, alturaDasTaxinhas, posicaoFinal.z), forcaDoPuloTaxinha, 1, duracaoDoPuloTaxinha).
            OnComplete(() =>
            {
                PuloDasTaxinhasFilhas(aux);
                controllerDoJogador.audio.TocarSomDoJogo(controllerDoJogador.audio.somDasTachinhas);
            });
        JogadorPode(true);
    }
    void PuloDasTaxinhasFilhas(GameObject parent) {
        for (int i = 0; i < 12; i++) {
            GameObject aux = ObjetoTaxinha();
            aux.transform.position = parent.transform.position;
            aux.GetComponent<HabilidadeTaxinha>().tempoDeVida = (tempoDeVidaDasTaxinhas - duracaoDoPuloTaxinha);
            aux.GetComponent<Collider>().enabled = false;
            aux.SetActive(true);
            aux.GetComponent<HabilidadeTaxinha>().tempoDeVida = tempoDeVidaDasTaxinhas;
            aux.transform.DOJump((aux.transform.position + posicoesDasTaxinhasFilhas[i]), (forcaDoPuloTaxinha / 2), 1,
                (duracaoDoPuloTaxinha / 2)).OnComplete(() =>
                {
                    aux.GetComponent<Collider>().enabled = true;
                });
        }
        parent.GetComponent<Collider>().enabled = true;
    }
    GameObject ObjetoTaxinha() {
        for (int i = 0; i < listaDeTaxinhas.Count; i++) {
            if (!listaDeTaxinhas[i].activeInHierarchy) {
                return listaDeTaxinhas[i];
            }
        }
        return null;
    }
    Vector3 PosicaoFinalTaxinha() {
        Vector3 posicaoDoMouse = controllerDoJogador.mouseDirection;
        Vector3 direcao = posicaoDoMouse - transform.position;

        if (Vector3.Distance(posicaoDoMouse, transform.position) > distanciaMaximaDasTaxinhas) {
            Ray linhaEntreOJogadorEOMouse = new(transform.position, direcao);
            Vector3 posicaoMaxima = linhaEntreOJogadorEOMouse.GetPoint(distanciaMaximaDasTaxinhas);
            return posicaoMaxima;
        }
        else {
            return posicaoDoMouse;
        }
    }


    #endregion

    #region Bomba Desarme
    void HabilidadeBombaDesarme() {
        StartCoroutine(CorrotinaBombaDesarme());
    }

    IEnumerator CorrotinaBombaDesarme() {
        controllerDoJogador.anim.SetTrigger("Throw");
        AnimatorStateInfo animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);

        while (!animInfo.IsName("Throw")) {
            yield return null;
            animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);
        }

        while (animInfo.normalizedTime < 0.4f) {
            yield return null;
            animInfo = controllerDoJogador.anim.GetCurrentAnimatorStateInfo(1);
            JogadorPode(false);
        }

        JogadorPode(true);

        GameObject bomba = listaBombaDesarme[0];
        bomba.transform.SetLocalPositionAndRotation(transform.position, controllerDoJogador.rotacionador.transform.rotation);
        bomba.SetActive(true);
        controllerDoJogador.audio.TocarSomDoJogo(controllerDoJogador.audio.somDeAlgoCaindo);
        bomba.transform.DOJump(PosicaoFinalBombaDesarme(), forcaDoPuloBomba, 1, duracaoPuloBomba).SetEase(Ease.Linear).
            OnComplete(() =>
            {
                controllerDoJogador.audio.TocarSomDoJogo(controllerDoJogador.audio.somDaExplosaoDesarme);
                HabilidadeBombaDesarne script = bomba.GetComponent<HabilidadeBombaDesarne>();
                script.tempoDaExplosao = tempoDaExplosao;
                script.tamanhoDaExplosao = tamanhoDaExplosaoBomba;
                script.Explodir();
            });
    }
    Vector3 PosicaoFinalBombaDesarme() {
        Vector3 posicaoDoMouse = controllerDoJogador.mouseDirection;
        Vector3 direcao = posicaoDoMouse - transform.position;

        if (Vector3.Distance(posicaoDoMouse, transform.position) > distanciaMaximaBombaDesarme) {
            Ray linhaEntreOJogadorEOMouse = new(transform.position, direcao);
            Vector3 posicaoMaxima = linhaEntreOJogadorEOMouse.GetPoint(distanciaMaximaBombaDesarme);
            return posicaoMaxima;
        }
        else {
            return posicaoDoMouse;
        }
    }
    #endregion

    #region Boost
    void HabilidadeBoost() {
        StartCoroutine("TempoDeVidaDoBoost");
        controllerDoJogador.audio.TocarSomDoJogo(controllerDoJogador.audio.somDaHabilidadeBoostVelocidade);
    }
    IEnumerator TempoDeVidaDoBoost() {
        BuffBoost(true);
        yield return new WaitForSeconds(duracaoDoBoost);
        BuffBoost(false);
    }
    void BuffBoost(bool ligarOuDesligar) {
        modificacaoDaVelocidadeDeAtaque = 0.1f + aumentoDeVelocidadeDeAtaqueBoost;
        if (ligarOuDesligar == true) {
            boostLigado = true;
            listaBoost[0].SetActive(true);
            Global.VelocidadeDeAtaque += aumentoDeVelocidadeDeAtaqueBoost;
            controllerDoJogador.cooldownDoTiroBase /= (modificacaoDaVelocidadeDeAtaque * Global.VelocidadeDeAtaqueBase);
        }
        else {
            DesligarBoost();
            boostLigado = false;
            controllerDoJogador.cooldownDoTiroBase *= (modificacaoDaVelocidadeDeAtaque * Global.VelocidadeDeAtaqueBase);
            Global.VelocidadeDeAtaque -= aumentoDeVelocidadeDeAtaqueBoost;
        }
    }
    public void DesligarBoost() {
        listaBoost[0].SetActive(false);
        if (Global.HabilidadeUm == HabilidadesBasicas.Boost) {
            cooldownDaHabilidadeUmAtual = cooldownBoost;
            habilidadeUmAtiva = false;
        }
        if (Global.HabilidadeDois == HabilidadesBasicas.Boost) {
            cooldownDaHabilidadeDoisAtual = cooldownBoost;
            habilidadeDoisAtiva = false;
        }
    }

    #endregion

    #region Drone
    void HabilidadeDrone() {
        StartCoroutine(nameof(TempoDeVidaDrone));
    }
    IEnumerator TempoDeVidaDrone() {
        DroneAtivo();
        yield return new WaitForSeconds(duracaoDrone);
        DroneDesativo();
    }
    void DroneAtivo() {
        drone.sigaOJogador = false;
        vidaJogador.vidaAtual -= reducaoDaVida;
    }
    void DroneDesativo() {
        drone.volteParaOJogador = true;
        if (habilidadeUmAtiva) {
            if (Global.HabilidadeUm == HabilidadesBasicas.Drone) {
                cooldownDaHabilidadeUmAtual = cooldownDrone;
                habilidadeUmAtiva = false;
            }
        }
        if (habilidadeDoisAtiva) {
            if (Global.HabilidadeDois == HabilidadesBasicas.Drone) {
                cooldownDaHabilidadeDoisAtual = cooldownDrone;
                habilidadeDoisAtiva = false;
            }
        }
    }
    #endregion

    #region Distância Máxima
    void HabilidadeDistanciaMaxima() {
        StartCoroutine("TempoDistanciaMaxima");
        controllerDoJogador.audio.TocarSomDoJogo(controllerDoJogador.audio.somDaHabilidadeDistanciaMaxima);
    }
    IEnumerator TempoDistanciaMaxima() {
        BuffDistanciaMaxima(true);
        yield return new WaitForSeconds(duracaoDistanciaMaxima);
        BuffDistanciaMaxima(false);

    }
    void BuffDistanciaMaxima(bool ligado) {
        if (ligado) {
            distanciaMaximaLigada = true;
            listaDistanciaMaxima[0].SetActive(true);
            TiroBase[] balas = FindObjectsOfType<TiroBase>(true);
            foreach (TiroBase t in balas) {
                t.distancia *= aumentoDoRangeDistanciaMaxima;
            }
        }
        else {
            DesligarDistanciaMaxima();
            distanciaMaximaLigada = false;
            TiroBase[] balas = FindObjectsOfType<TiroBase>(true);
            foreach (TiroBase t in balas) {
                t.distancia /= aumentoDoRangeDistanciaMaxima;
            }
        }
    }
    public void DesligarDistanciaMaxima() {
        listaDistanciaMaxima[0].SetActive(false);
        if (Global.HabilidadeUm == HabilidadesBasicas.Distancia_Aumentada) {
            cooldownDaHabilidadeUmAtual = cooldownDistanciaMaxima;
            habilidadeUmAtiva = false;
        }
        if (Global.HabilidadeDois == HabilidadesBasicas.Distancia_Aumentada) {
            cooldownDaHabilidadeDoisAtual = cooldownDistanciaMaxima;
            habilidadeDoisAtiva = false;
        }
    }
    #endregion

    #region Posto de Cura
    void HabilidadePostoDeCura() {
        GameObject posto = listaPosto[0];
        posto.transform.SetPositionAndRotation(new Vector3(posicoes[1].position.x, posicoes[1].position.y - 2f, posicoes[1].position.z), 
            controllerDoJogador.rotacionador.transform.rotation);
        posto.SetActive(true);
        LigarSomPoste();
        StartCoroutine(nameof(TempoDeVidaPostoDeCura));
    }
    void LigarSomPoste() {
        controllerDoJogador.audio.TocarSomDoJogo(controllerDoJogador.audio.somDoPosteSendoColocado);
    }
    public IEnumerator TempoDeVidaPostoDeCura() {
        yield return new WaitForSeconds(duracaoDoPostoDeCura);
        listaPosto[0].transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBounce).OnComplete(() => listaPosto[0].SetActive(false));
        ResetarCooldownPosto();
    }
    public void ResetarCooldownPosto() {
        if (Global.HabilidadeUm == HabilidadesBasicas.PostoDeCura) {
            cooldownDaHabilidadeUmAtual = cooldownPostoDeCura;
            habilidadeUmAtiva = false;
        }
        if (Global.HabilidadeDois == HabilidadesBasicas.PostoDeCura) {
            cooldownDaHabilidadeDoisAtual = cooldownPostoDeCura;
            habilidadeDoisAtiva = false;
        }
    }
    #endregion

    #region Escudo
    void HabilidadeEscudo() {
        vidaJogador.ReceberEscudo(quantiaDeEscudo);
        vidaJogador.TemporizadorDoEscudo(duracaoEscudo);
    }
    #endregion

    #region Construção de Parede
    void HabilidadeParede() {
        GameObject parede = listaParede[0];
        parede.transform.SetLocalPositionAndRotation(posicoes[0].position, controllerDoJogador.rotacionador.transform.rotation);
        parede.SetActive(true);
        controllerDoJogador.audio.TocarSomDoJogo(controllerDoJogador.audio.somDaParedeSendoColocada);
        StartCoroutine(nameof(TempoDeVidaDaParede));
    }
    IEnumerator TempoDeVidaDaParede() {
        yield return new WaitForSeconds(duracaoDaParede);
        listaParede[0].SetActive(false);
        ResetarCooldownParede();
    }
    public void ResetarCooldownParede() {
        if (Global.HabilidadeUm == HabilidadesBasicas.ConstrucaoDeParede) {
            cooldownDaHabilidadeUmAtual = cooldownParede;
            habilidadeUmAtiva = false;
        }
        if (Global.HabilidadeDois == HabilidadesBasicas.ConstrucaoDeParede) {
            cooldownDaHabilidadeDoisAtual = cooldownParede;
            habilidadeDoisAtiva = false;
        }
    }
    #endregion
    #endregion
}
