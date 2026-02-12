using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class MenuInicialManager : MonoBehaviour {
    [SerializeField] AudioManager aManager;
    [SerializeField] Button[] botoesDesligaveisDoMenu;
    [SerializeField] GameObject efeitoIndicandoTutorial;
    [SerializeField] Color corDosBotoesDesativados;
    [SerializeField] Color cordDosBotoesAtivados;
    [SerializeField] bool loadGame;

    [SerializeField] GameObject[] posesDoRobo;
    [SerializeField] float tempoDeDuracaoDeCadaPoseDoRobo;
    [SerializeField] PlayableDirector cutsceneVitoria;
    SaveData data;

    [SerializeField] TextMeshProUGUI[] textoDosBotoes;
    [SerializeField] Color corDosBotoesSelecionados;

    private void Awake() {
        LoadGameOnStart();
    }
    void Start() {
        

        DeletarDoKills();

        Musica();

        CheckSePrimeiraVezNoJogo();

        CheckPrimeiraVitoriaDosCapitulos();

        StartCoroutine(TrocarPoseDoRobo());
    }
    void Musica() {
        aManager.LigarMusicaMenuInicial();
    }
    void DeletarDoKills() {
        DOTween.KillAll();
    }
    void CheckSePrimeiraVezNoJogo() {
        if (Global.entradaNoJogoPelaPrimeiraVez) {
            foreach (Button botoes in botoesDesligaveisDoMenu) {
                botoes.enabled = false;
                botoes.GetComponent<TextMeshProUGUI>().color = corDosBotoesDesativados;
            }
            efeitoIndicandoTutorial.SetActive(true);
        }
        else {
            foreach (Button botoes in botoesDesligaveisDoMenu) {
                botoes.enabled = true;
                botoes.GetComponent<TextMeshProUGUI>().color = cordDosBotoesAtivados;
            }
            efeitoIndicandoTutorial.SetActive(false);
        }
    }
    void CheckPrimeiraVitoriaDosCapitulos() {
        if (Global.toqueCutscenePosCapituloConcluido) {
            cutsceneVitoria.Play();
        }
    }
    void LoadGameOnStart() {
        if (loadGame) {
            data = SaveSystem.LoadGame();

            if (data != null) {
                LoadInfo();
            }
            else {
                Debug.Log("No data");
            }
        }
    }
    void LoadInfo() {
        // Parte do audio
        Global.volumeSFX = data.volumeSFX;
        Global.volumeMusica = data.volumeMusica;
        Global.volumeGeral = data.volumeGeral;

        // Parte de personalização de habilidades
        switch (data.nomeDaArma) {
            case "Pistola":
                Global.ArmaBase = TipoDeArmas.Pistola;
                break;
            case "Rifle":
                Global.ArmaBase = TipoDeArmas.Rifle;
                break;
            case "Espingarda":
                Global.ArmaBase = TipoDeArmas.Espingarda;
                break;
        }
        switch (data.nomeDaHabilidadeUm) {
            case "Boomerang":
                Global.HabilidadeUm = HabilidadesBasicas.Boomerang;
                break;
            case "Tachinhas":
                Global.HabilidadeUm = HabilidadesBasicas.Tachinhas;
                break;
            case "Bomba_Eletrica":
                Global.HabilidadeUm = HabilidadesBasicas.Bomba_Eletrica;
                break;
            case "Drone":
                Global.HabilidadeUm = HabilidadesBasicas.Drone;
                break;
            case "PostoDeCura":
                Global.HabilidadeUm = HabilidadesBasicas.PostoDeCura;
                break;
            case "ConstrucaoDeParede":
                Global.HabilidadeUm = HabilidadesBasicas.ConstrucaoDeParede;
                break;
            case "Escudo":
                Global.HabilidadeUm = HabilidadesBasicas.Escudo;
                break;
            case "Boost":
                Global.HabilidadeUm = HabilidadesBasicas.Boost;
                break;
            case "Distancia_Aumentada":
                Global.HabilidadeUm = HabilidadesBasicas.Distancia_Aumentada;
                break;
        }
        switch (data.nomeDaHabilidadeDois) {
            case "Boomerang":
                Global.HabilidadeDois = HabilidadesBasicas.Boomerang;
                break;
            case "Tachinhas":
                Global.HabilidadeDois = HabilidadesBasicas.Tachinhas;
                break;
            case "Bomba_Eletrica":
                Global.HabilidadeDois = HabilidadesBasicas.Bomba_Eletrica;
                break;
            case "Drone":
                Global.HabilidadeDois = HabilidadesBasicas.Drone;
                break;
            case "PostoDeCura":
                Global.HabilidadeDois = HabilidadesBasicas.PostoDeCura;
                break;
            case "ConstrucaoDeParede":
                Global.HabilidadeDois = HabilidadesBasicas.ConstrucaoDeParede;
                break;
            case "Escudo":
                Global.HabilidadeDois = HabilidadesBasicas.Escudo;
                break;
            case "Boost":
                Global.HabilidadeDois = HabilidadesBasicas.Boost;
                break;
            case "Distancia_Aumentada":
                Global.HabilidadeDois = HabilidadesBasicas.Distancia_Aumentada;
                break;
        }
        switch (data.nomeDoSupremo) {
            case "Foguete":
                Global.supremo = Supremos.Foguete;
                break;
            case "TiroMetralhadora":
                Global.supremo = Supremos.TiroMetralhadora;
                break;
            case "RoboAuxiliar":
                Global.supremo = Supremos.RoboAuxiliar;
                break;
            case "TempestadeEletrica":
                Global.supremo = Supremos.TempestadeEletrica;
                break;
            case "ChuvaDeSucata":
                Global.supremo = Supremos.ChuvaDeSucata;
                break;
            case "CalorDeMatar":
                Global.supremo = Supremos.CalorDeMatar;
                break;
        }

        // Parte dos status
        Global.VidaBase = data.vida;
        Global.VelocidadeDeAtaqueBase = data.velocidadeDeAtaque;
        Global.VelocidadeDeMovimentoBase = data.velocidadeDeMovimento;
        Global.DanoBase = data.dano;
        Global.RecargaBase = data.recargaDeEnergia;

        // Tentativas de capitulos
        Global.tentativasCapituloUm = data.tentativasCapituloUm;
        Global.tentativasCapituloDois = data.tentativasCapituloDois;
        Global.tentativasCapituloTres = data.tentativasCapituloTres;

        // Booleanas Importantes
        Global.entradaNoJogoPelaPrimeiraVez = data.primeiraVezNoJogo;
        Global.vitoriaDosCapitulosCountdown = data.contagemDeCapitulos;
    }

    IEnumerator TrocarPoseDoRobo() {
        for (int i = 0; i < posesDoRobo.Length; i++) {
            posesDoRobo[i].SetActive(true);
            for (float j = 0; j <= tempoDeDuracaoDeCadaPoseDoRobo; j += Time.deltaTime) {
                posesDoRobo[i].GetComponent<Image>().color = new Color(1, 1, 1, j / tempoDeDuracaoDeCadaPoseDoRobo);
                yield return null;
            }

            yield return new WaitForSeconds(tempoDeDuracaoDeCadaPoseDoRobo/2);

            for (float k = tempoDeDuracaoDeCadaPoseDoRobo; k >= 0; k -= Time.deltaTime) {
                posesDoRobo[i].GetComponent<Image>().color = new Color(1, 1, 1, k / tempoDeDuracaoDeCadaPoseDoRobo);
                yield return null;
            }

            posesDoRobo[i].SetActive(false);
        }

        StartCoroutine(TrocarPoseDoRobo());
    }

    public void MouseOverButtonSound(int indexDoBotao) {
        if (Global.entradaNoJogoPelaPrimeiraVez && indexDoBotao < 2) {
            return;
        }
        else {
            aManager.TocarSomDoJogo(aManager.somUIMouseOverButton);
        }       
    }

    public void MouseClickSound() {
        aManager.TocarSomDoJogo(aManager.somUIMouseClick);
    }

    public void MudarCorDoTextoEntrada(int indexDoBotao) {
        if (Global.entradaNoJogoPelaPrimeiraVez && indexDoBotao < 2) {
            return;
        }
        else {
            textoDosBotoes[indexDoBotao].color = corDosBotoesSelecionados;
        }

    }

    public void MudarCorDoTextoSaida(int indexDoBotao) {
        if (Global.entradaNoJogoPelaPrimeiraVez && indexDoBotao < 2) {
            return;
        }
        else {
            textoDosBotoes[indexDoBotao].color = Color.white;
        }

    }
}
