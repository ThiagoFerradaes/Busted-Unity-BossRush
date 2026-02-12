using DG.Tweening;
using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SupremosDescricao : MonoBehaviour {
    #region Variaveis

    [Header("Componente")]
    public Controller controlerDoJogador;
    [SerializeField] Vida scriptVidaJogador;
    [HideInInspector] public float cooldownDoSupremoAtual;
    [HideInInspector] public float cooldownDoSupremo;
    [HideInInspector] public float custoDeEnergiaDoSupremo;

    [Header("Foguete")]
    public float custoEnergeticoFoguete;
    [SerializeField] GameObject foguetePreFab;
    [SerializeField] float cooldownFoguete;
    public float danoDoFoguete;
    public float velocidadeDeMovimento;
    public float tempoDeVida;
    readonly List<GameObject> listaDoFoguete = new();

    [Header("Robô Auxliar")]
    public float custoEnergeticoRobo;
    [SerializeField] GameObject roboAuxliarPreFab;
    [SerializeField] float cooldownRoboAuxiliar;
    public float curaDoRobo;
    public float danoDoTiroDoRobo;
    public float tempoEntreOsTirosDoRobo;
    public float tempoEntreOsPacotesDeCura;
    readonly List<GameObject> listaDoRobo = new();

    [Header("Aura Elétrica")]
    public float custoEnergeticoTempestade;
    [SerializeField] GameObject auraEletricaPreFab;
    [SerializeField] float cooldownAuraEletrica;
    public float tempoDeDuracaoDaAura;
    public float danoDaTempestade;
    public float intervaloEntreOsDanosDaTempestade;
    public float escudoGeradoNaTempestade;
    public float duracaoEscudoTempestadeEletrica;
    readonly List<GameObject> listaDaAura = new();

    [Header("Tiro Metralhadora")]
    public float custoEnergeticoMetralhadora;
    [SerializeField] GameObject tiroMetralhadoraPreFab;
    [SerializeField] float cooldownTiroMetralhadora;
    [SerializeField] float tempoEntreCadaTiroMetralhadora;
    [SerializeField] int quantiaDeBalasMetralhadora;
    [SerializeField] Transform spawnMetralhadoraUm;
    [SerializeField] Transform spawnMetralhadoraDois;
    public float danoDoTiroMetralhadora;
    readonly List<GameObject> listaMetralhadora = new();

    [Header("Chuva de Sucata")]
    public float custoEnergeticoSucata;
    [SerializeField] GameObject[] sucatasPreFabs;
    [SerializeField] float cooldownChuvaDeSucata;
    [SerializeField] float tempoEntreCadaSucata;
    [SerializeField] int quantiaDeSucatas;
    [SerializeField] float limiteDoSpawnEmXPositivo;
    [SerializeField] float limiteDoSpawnEmXNegativo;
    [SerializeField] float limiteDoSpawnEmZPositivo;
    [SerializeField] float limiteDoSpawnEmZNegativo;
    [SerializeField] float alturaY;
    public float danoDaSucataQueCaiDoCeu;
    public float tempoDaExplosaoSucata;
    readonly List<GameObject> listaSucatas = new();

    [Header("Calor de Matar")]
    public float custoEnergeticoCalor;
    [SerializeField] GameObject particulaCalorDeMatar;
    [SerializeField] GameObject radiadorePreFab;
    [SerializeField] Vector3[] radiadoresPosicoes;
    [SerializeField] float alturaDaQuedaRadiadores;
    [SerializeField] float tempoDeQuedaDosRadiadores;
    public float tempoDeDuracaoDoCalor;
    [SerializeField] float cooldownCalorDeMatar;
    public float buffVelocidadeDeAtaqueCalor;
    [SerializeField] float buffVelocidadeDeMovimentoCalor;
    readonly List<GameObject> listaDeRadiadores = new();
    [HideInInspector] public bool calorLigado = false;

    #endregion

    #region Métodos
    private void Start() {
        DefinirSupremo();
    }
    private void Update() {
        if (cooldownDoSupremoAtual > 0) {
            cooldownDoSupremoAtual -= Time.deltaTime;
        }
        else {
            cooldownDoSupremoAtual = 0;
        }
    }
    public void DefinirSupremo() {
        cooldownDoSupremoAtual = 0;
        StopAllCoroutines();
        controlerDoJogador.uiCombate.TrocarImagemDoSupremo();
        if (calorLigado) {
            ResetBuffsCalorDeMatar();
        }
        switch (Global.supremo) {
            case Supremos.Foguete:
                custoDeEnergiaDoSupremo = custoEnergeticoFoguete;
                cooldownDoSupremo = cooldownFoguete;
                LimparListas();
                LimparOutrosSupremos();
                GameObject aux = Instantiate(foguetePreFab);
                aux.SetActive(false);
                listaDoFoguete.Add(aux);
                break;
            case Supremos.RoboAuxiliar:
                custoDeEnergiaDoSupremo = custoEnergeticoRobo;
                cooldownDoSupremo = cooldownRoboAuxiliar;
                LimparListas();
                LimparOutrosSupremos();
                GameObject auxRobo = Instantiate(roboAuxliarPreFab);
                auxRobo.SetActive(false);
                listaDoRobo.Add(auxRobo);
                break;
            case Supremos.TempestadeEletrica:
                custoDeEnergiaDoSupremo = custoEnergeticoTempestade;
                cooldownDoSupremo = cooldownAuraEletrica;
                LimparListas();
                LimparOutrosSupremos();
                GameObject auxEletrico = Instantiate(auraEletricaPreFab);
                auxEletrico.SetActive(false);
                listaDaAura.Add(auxEletrico);
                break;
            case Supremos.TiroMetralhadora:
                custoDeEnergiaDoSupremo = custoEnergeticoMetralhadora;
                cooldownDoSupremo = cooldownTiroMetralhadora;
                LimparListas();
                LimparOutrosSupremos();
                CriarPoolingMetralhadora();
                break;
            case Supremos.ChuvaDeSucata:
                custoDeEnergiaDoSupremo = custoEnergeticoSucata;
                cooldownDoSupremo = cooldownChuvaDeSucata;
                LimparListas();
                LimparOutrosSupremos();
                CriarPoolingChuvaDeSucata();
                break;
            case Supremos.CalorDeMatar:
                custoDeEnergiaDoSupremo = custoEnergeticoCalor;
                cooldownDoSupremo = cooldownCalorDeMatar;
                if (calorLigado) {
                    StopCoroutine(nameof(BuffsAndDebuffs));
                    ResetBuffsCalorDeMatar();
                }
                LimparListas();
                LimparOutrosSupremos();
                CriarPoolingRadiadores();
                break;
        }
    }
    void LimparListas() {
        listaDoFoguete.Clear();
        listaDaAura.Clear();
        listaDoRobo.Clear();
        listaMetralhadora.Clear();
        listaSucatas.Clear();
        listaDeRadiadores.Clear();
    }
    void LimparOutrosSupremos() {
        if (controlerDoJogador.tutorial) {
            SupremoFoguete foguete = FindObjectOfType<SupremoFoguete>(true);
            SupremoRobo robo = FindObjectOfType<SupremoRobo>(true);
            TiroRobo[] tirosRobo = FindObjectsOfType<TiroRobo>(true);
            CuraRobo[] curasRobo = FindObjectsOfType<CuraRobo>(true);
            SupremoTempestadeEletrica aura = FindObjectOfType<SupremoTempestadeEletrica>(true);
            TiroMetralhadora[] tiros = FindObjectsOfType<TiroMetralhadora>(true);
            Sucata[] sucatas = FindObjectsOfType<Sucata>(true);
            Radiador[] radiadores = FindObjectsOfType<Radiador>(true);

            aura?.Destruir();
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somTempestadeEletrica)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somTempestadeEletrica].stop(STOP_MODE.IMMEDIATE);
            }
            foguete?.Destruir(); 
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somDeIdaDoFoguete)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somDeIdaDoFoguete].stop(STOP_MODE.IMMEDIATE);
            }
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somDoFogueteExplodindo)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somDoFogueteExplodindo].stop(STOP_MODE.IMMEDIATE);
            }
            robo?.Destruir();
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somColocandoRobo)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somColocandoRobo].stop(STOP_MODE.IMMEDIATE);
            }
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somTiroRobo)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somTiroRobo].stop(STOP_MODE.IMMEDIATE);
            }
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somDeCura)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somDeCura].stop(STOP_MODE.IMMEDIATE);
            }
            foreach (CuraRobo cura in curasRobo) {
                cura?.Destruir();
            }
            foreach (TiroRobo tiro in tirosRobo) {
                tiro?.Destruir();
            }
            foreach (TiroMetralhadora tiro in tiros) {
                tiro?.Destruir();
            }
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somDoTiroMetralha)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somDoTiroMetralha].stop(STOP_MODE.IMMEDIATE);
            }
            foreach (Sucata sucata in sucatas) {
                sucata?.Destruir();
            }

            foreach (Radiador radiador in radiadores) {
                radiador?.Destruir();
            }
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somDoRadiadorCaindo)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somDoRadiadorCaindo].stop(STOP_MODE.IMMEDIATE);
            }
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somDoRadiadorFincandoNoChao)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somDoRadiadorFincandoNoChao].stop(STOP_MODE.IMMEDIATE);
            }
            if (controlerDoJogador.audio.dicionarioSFX.ContainsKey(controlerDoJogador.audio.somDoCalor)) {
                controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somDoCalor].stop(STOP_MODE.IMMEDIATE);
            }
            Global.JogadorPodeRodar = true;
        }
    }
    public void UsarSupremo() {
        switch (Global.supremo) {
            case Supremos.Foguete:
                if (Global.energia == custoDeEnergiaDoSupremo) {
                    SupremoFoguete();
                }
                break;
            case Supremos.RoboAuxiliar:
                if (Global.energia == custoDeEnergiaDoSupremo) {
                    SupremoRoboAuxiliar();
                }
                break;
            case Supremos.TempestadeEletrica:
                if (Global.energia == custoDeEnergiaDoSupremo) {
                    SupremoAuraEletrica();
                }
                break;
            case Supremos.TiroMetralhadora:
                if (Global.energia == custoDeEnergiaDoSupremo) {
                    SupremoMetralhadora();
                }
                break;
            case Supremos.ChuvaDeSucata:
                if (Global.energia == custoDeEnergiaDoSupremo) {
                    SupremoChuvaDeSucata();
                }
                break;
            case Supremos.CalorDeMatar:
                if (Global.energia == custoDeEnergiaDoSupremo) {
                    SupremoCalorDeMatar();
                }
                break;
        }
    }
    #endregion

    #region Funções dos Supremos

    #region Foguete
    void SupremoFoguete() {
        if (cooldownDoSupremoAtual == 0) {
            cooldownDoSupremoAtual = cooldownFoguete;
            Global.energia = 0f;
            GameObject foguete = listaDoFoguete[0];
            foguete.transform.SetPositionAndRotation(controlerDoJogador.spawnDoTiro.position, controlerDoJogador.spawnDoTiro.rotation);
            controlerDoJogador.audio.TocarSomDoJogo(controlerDoJogador.audio.somDeIdaDoFoguete);
            foguete.SetActive(true);
        }
    }
    #endregion

    #region Robo Auxiliar
    void SupremoRoboAuxiliar() {
        if (cooldownDoSupremoAtual == 0) {
            cooldownDoSupremoAtual = cooldownRoboAuxiliar;
            Global.energia = 0f;
            GameObject robo = listaDoRobo[0];
            robo.SetActive(false);
            robo.transform.position = new Vector3(controlerDoJogador.spawnDoTiro.position.x, 
                controlerDoJogador.spawnDoTiro.position.y - 4.5f, controlerDoJogador.spawnDoTiro.position.z);
            robo.GetComponent<SupremoRobo>().Spawnar();
            controlerDoJogador.audio.TocarSomDoJogo(controlerDoJogador.audio.somColocandoRobo);
            robo.SetActive(true);
        }
    }
    #endregion

    #region TempestadeEletrica
    void SupremoAuraEletrica() {
        if (cooldownDoSupremoAtual == 0) {
            cooldownDoSupremoAtual = cooldownAuraEletrica;
            Global.energia = 0f;
            GameObject aura = listaDaAura[0];
            aura.transform.position = new(transform.position.x, 2.26f, transform.position.z);
            controlerDoJogador.audio.TocarSomDoJogo(controlerDoJogador.audio.somTempestadeEletrica);
            aura.SetActive(true);
        }
    }
    #endregion

    #region Tiros Metralhadora
    void SupremoMetralhadora() {
        if (cooldownDoSupremoAtual == 0) {
            cooldownDoSupremoAtual = cooldownTiroMetralhadora;
            Global.energia = 0f;
            StartCoroutine(TiroMetralhadora());
        }

    }
    IEnumerator TiroMetralhadora() {
        Global.JogadorPodeRodar = false;
        for (int i = 0; i < listaMetralhadora.Count; i++) {
            GameObject aux = ObjetoTiroMetralhadora();
            if (i % 2 == 0) {
                aux.transform.SetPositionAndRotation(spawnMetralhadoraUm.position, controlerDoJogador.spawnDoTiro.rotation);
                controlerDoJogador.audio.TocarSomDoJogo(controlerDoJogador.audio.somDoTiroMetralha);
                aux.SetActive(true);
                yield return new WaitForSeconds(tempoEntreCadaTiroMetralhadora);
            }
            else {
                aux.transform.SetPositionAndRotation(spawnMetralhadoraDois.position, controlerDoJogador.spawnDoTiro.rotation);
                controlerDoJogador.audio.TocarSomDoJogo(controlerDoJogador.audio.somDoTiroMetralha);
                aux.SetActive(true);
                yield return new WaitForSeconds(tempoEntreCadaTiroMetralhadora);
            }
        }
        Global.JogadorPodeRodar = true;
    }
    void CriarPoolingMetralhadora() {
        for (int i = 0; i < quantiaDeBalasMetralhadora; i++) {
            GameObject aux = Instantiate(tiroMetralhadoraPreFab);
            aux.SetActive(false);
            listaMetralhadora.Add(aux);
        }
    }
    GameObject ObjetoTiroMetralhadora() {
        for (int i = 0; i < listaMetralhadora.Count; i++) {
            if (!listaMetralhadora[i].activeInHierarchy) {
                return listaMetralhadora[i];
            }
        }
        return null;
    }
    #endregion

    #region Chuva de Sucata
    void SupremoChuvaDeSucata() {
        if (cooldownDoSupremoAtual == 0) {
            cooldownDoSupremoAtual = cooldownChuvaDeSucata;
            Global.energia = 0f;
            StartCoroutine(SucataCaindo());
        }

    }
    IEnumerator SucataCaindo() {
        for (int i = 0; i < quantiaDeSucatas; i++) {
            GameObject aux = ObjetoSucata();
            aux.transform.position = AcharPosicaoAleatoriaParaSucata();
            aux.SetActive(true);
            yield return new WaitForSeconds(tempoEntreCadaSucata);
        }
    }
    void CriarPoolingChuvaDeSucata() {
        for (int i = 0; i < 6; i++) {
            int index = Random.Range(0, sucatasPreFabs.Length);
            GameObject aux = Instantiate(sucatasPreFabs[index]);
            aux.transform.position = AcharPosicaoAleatoriaParaSucata();
            aux.SetActive(false);
            listaSucatas.Add(aux);
        }
    }
    GameObject ObjetoSucata() {
        for (int i = 0; i < listaSucatas.Count; i++) {
            if (!listaSucatas[i].activeInHierarchy) {
                return listaSucatas[i];
            }
        }
        return null;
    }
    Vector3 AcharPosicaoAleatoriaParaSucata() {
        float posX = Random.Range(limiteDoSpawnEmXNegativo, limiteDoSpawnEmXPositivo);
        float posZ = Random.Range(limiteDoSpawnEmZNegativo, limiteDoSpawnEmZPositivo);
        Vector3 posicao = new(posX, alturaY, posZ);
        return posicao;
    }
    #endregion

    #region CalorDeMatar
    void SupremoCalorDeMatar() {
        if (cooldownDoSupremoAtual == 0 && !calorLigado) {
            Global.energia = 0f;
            calorLigado = true;
            RadiadoresCaindo();
        }
    }
    async void RadiadoresCaindo() {

        for (int i = 0; i < listaDeRadiadores.Count; i++) {
            listaDeRadiadores[i].transform.DOKill();
            listaDeRadiadores[i].transform.localScale = new Vector3(2, 2, 2);
            listaDeRadiadores[i].transform.position = radiadoresPosicoes[i];
            listaDeRadiadores[i].GetComponent<Radiador>().tempoDeVida = tempoDeDuracaoDoCalor - (tempoDeQuedaDosRadiadores * i);
            listaDeRadiadores[i].SetActive(true);
            controlerDoJogador.audio.TocarSomDoJogo(controlerDoJogador.audio.somDoRadiadorCaindo);
            await listaDeRadiadores[i].transform.DOMoveY(alturaDaQuedaRadiadores, tempoDeQuedaDosRadiadores).SetEase(Ease.InSine).
                AsyncWaitForCompletion();
            controlerDoJogador.audio.TocarSomDoJogo(controlerDoJogador.audio.somDoRadiadorFincandoNoChao);
        }

        cooldownDoSupremoAtual = cooldownCalorDeMatar;
        StartCoroutine(BuffsAndDebuffs());
    }
    IEnumerator BuffsAndDebuffs() {
        BuffsCalorDeMatar();

        yield return new WaitForSeconds(tempoDeDuracaoDoCalor - (tempoDeQuedaDosRadiadores * 4));

        ResetBuffsCalorDeMatar();
    }
    void CriarPoolingRadiadores() {
        for (int i = 0; i < 4; i++) {
            GameObject aux = Instantiate(radiadorePreFab);
            aux.SetActive(false);
            listaDeRadiadores.Add(aux);
        }
    }
    void BuffsCalorDeMatar() {
        GameObject[] inimigos = GameObject.FindGameObjectsWithTag("Inimigo");
        foreach (GameObject a in inimigos) {
            a.GetComponent<Vida>().debuff = true;
        }
        scriptVidaJogador.debuff = true;
        particulaCalorDeMatar.SetActive(true);


        Global.VelocidadeDeAtaque += buffVelocidadeDeAtaqueCalor;
        Global.VelocidadeDeMovimento += buffVelocidadeDeMovimentoCalor;
        controlerDoJogador.cooldownDoTiroBase /= ((0.1f + buffVelocidadeDeAtaqueCalor) * Global.VelocidadeDeAtaqueBase);
        controlerDoJogador.audio.TocarSomDoJogo(controlerDoJogador.audio.somDoCalor);
    }
    void ResetBuffsCalorDeMatar() {
        GameObject[] inimigos = GameObject.FindGameObjectsWithTag("Inimigo");
        foreach (GameObject a in inimigos) {
            a.GetComponent<Vida>().debuff = false;
        }
        scriptVidaJogador.debuff = false;
        particulaCalorDeMatar.SetActive(false);

        controlerDoJogador.cooldownDoTiroBase *= ((0.1f + buffVelocidadeDeAtaqueCalor) * Global.VelocidadeDeAtaqueBase);
        Global.VelocidadeDeMovimento -= buffVelocidadeDeMovimentoCalor;
        Global.VelocidadeDeAtaque -= buffVelocidadeDeAtaqueCalor;
        calorLigado = false;
        controlerDoJogador.audio.dicionarioSFX[controlerDoJogador.audio.somDoCalor].stop(STOP_MODE.IMMEDIATE);
    }
    #endregion


    #endregion

    #region Função de botões
    public void EncherEnergia() {
        Global.energia = custoDeEnergiaDoSupremo;
    }
    #endregion
}

