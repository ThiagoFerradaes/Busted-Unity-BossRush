using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour {

    #region Variáveis
    [Header("Audio Clip Tiros Jogador")]
    public EventReference tiroRifle;
    public EventReference tiroPistola;
    public EventReference tiroEscopeta;
    public EventReference rifleSelecionado;
    public EventReference escopetaSelecionada;
    public EventReference pistolaSelecionada;


    [Header("Audios Habilidades do jogador")]
    public EventReference somChapeuDano;
    public EventReference somChapeuIndo;
    public EventReference somDeAlgoCaindo;
    public EventReference somDasTachinhas;
    public EventReference somDaExplosaoDesarme;
    public EventReference somDaHabilidadeBoostVelocidade;
    public EventReference somDaHabilidadeDistanciaMaxima;
    public EventReference somDaBombaDroneExplodindo;
    public EventReference somDeCura;
    public EventReference somDoPosteSendoColocado;
    public EventReference somDaParedeSendoColocada;
    public EventReference somDoDanoNaParede;
    public EventReference somDaParedeQuebrando;

    [Header("Audios Vida do jogador ")]
    public EventReference somDoJogadorLevandoDanoNaVida;
    public EventReference somDoJogadorLevandoDanoNoEscudo;
    public EventReference somDoJogadorRecebendoEscudo;
    public EventReference somDoJogadorQuebrandoOEscudo;
    public EventReference somDoInimigoLevandoDanoNaVida;
    public EventReference somDoInimigoLevandoDanoNoEscudo;


    [Header("Audios Supremos do jogador")]
    public EventReference somDeIdaDoFoguete;
    public EventReference somDoFogueteExplodindo;
    public EventReference somDoTiroMetralha;
    public EventReference somTempestadeEletrica;
    public EventReference somTiroRobo;
    public EventReference somColocandoRobo;
    public EventReference somDoCalor;
    public EventReference somDoRadiadorCaindo;
    public EventReference somDoRadiadorFincandoNoChao;
    public EventReference somDoImpactoDaSucata;

    [Header("Audios Bullseye")]
    public EventReference somRecebendoEscudo;
    public EventReference somPuloBullseye;
    public EventReference somImpactoDoPuloBullseye;
    public EventReference somJogandoAPedraBullseye;
    public EventReference somImpactoPedraBullseye;
    public EventReference somChifrada;
    public EventReference somImpactoPisada;
    public EventReference somUrro;
    public EventReference somSaqueadorMorrendo;
    public EventReference somSaqueadorExplodindo;
    public EventReference somLaser;
    public EventReference somOndaTerremoto;
    public EventReference somAvalancheCaindo;
    public EventReference somImpactoAvalanche;
    public EventReference somBullseyePassivaVapor;
    public EventReference somSaqueadorNascendo;

    [Header("Audios Bones")]
    public EventReference somBonesTiroMetralhadora;
    public EventReference somBonesRecebendoEscudo;
    public EventReference somBombaEscudoIndoBones;
    public EventReference somBombaEscudoExplodindo;
    public EventReference somCuspida;
    public EventReference somImpactoCuspida;
    public EventReference somEntrandoNaTerra;
    public EventReference somSaindoDaTerra;
    public EventReference somEspeto;
    public EventReference somAviso;
    public EventReference somTerremoto;
    public EventReference somAtirarPedra;
    public EventReference somAtordoado;

    [Header("Musicas")]
    [SerializeField] EventReference musicaMenu;
    [SerializeField] EventReference musicaTutorial;
    public EventReference musicaCapUm;
    public EventReference musicaCapDois;
    public EventReference mudicaCapTres;
    public EventReference musicaQuadrinhos;
    public EventReference musicaMorte;

    [Header("Audios Cutscenes")]
    public EventReference somMedalhaRodando;
    public EventReference somMedalhaImpacto;
    public EventReference somCadeadoAbrindo;

    [Header("Audios UI")]
    public EventReference somUIMouseOverButton;
    public EventReference somUIMouseClick;
    public EventReference somUIMouseOverButtonPers;
    public EventReference somUIMouseClickPers;
    public EventReference somUIMouseOverButtonHab;
    public EventReference somUIMouseClickHab;
    public EventReference somUIDosCapitulos;
    public EventReference somUINumeroUm;
    public EventReference somUINumeroDois;
    public EventReference somUINumeroTres;
    public EventReference somUIPaginaPassando;
    public EventReference somUIEnter;
    public EventReference somUIHabilidadePronta;
    public EventReference somUISupremoPronto;

    // Eventos
    public Dictionary<EventReference, EventInstance> dicionarioSFX = new();
    public Dictionary<EventReference, EventInstance> dicionarioMusica = new();

    // Volumes
    public Bus mixerSFX;
    public Bus mixerMUSIC;
    public Bus mixerGERAL;
    #endregion

    #region Métodos Base
    public void Start() {
        mixerSFX = RuntimeManager.GetBus("bus:/SFX");
        mixerMUSIC = RuntimeManager.GetBus("bus:/MUSIC");
        mixerGERAL = RuntimeManager.GetBus("bus:/");
    }
    public void Update() {
        mixerSFX.setVolume(Global.volumeSFX);
        mixerMUSIC.setVolume(Global.volumeMusica);
        mixerGERAL.setVolume(Global.volumeGeral);
    }
    public void TocarSomDoJogo(EventReference evento) {
        if (!dicionarioSFX.ContainsKey(evento)) {
            dicionarioSFX.Add(evento, FMODUnity.RuntimeManager.CreateInstance(evento));
        }
        dicionarioSFX[evento].start();
    }
    public void LigarSomTiro() {
        switch (Global.ArmaBase) {
            case TipoDeArmas.Pistola:
                TocarSomDoJogo(tiroPistola);
                break;
            case TipoDeArmas.Rifle:
                TocarSomDoJogo(tiroRifle);
                break;
            case TipoDeArmas.Espingarda:
                TocarSomDoJogo(tiroEscopeta);
                break;
        }
    }
    #endregion


    #region Sons relacionados a musica
    public void LigarMusicaMenuInicial() {
        RuntimeManager.PlayOneShot(musicaMenu);
    }
    public void LigarMusicaTutorial() {
        RuntimeManager.PlayOneShot(musicaTutorial);
    }
    public void LigarMusica(EventReference musica) {
        if (!dicionarioMusica.ContainsKey(musica)) {
            dicionarioMusica.Add(musica, FMODUnity.RuntimeManager.CreateInstance(musica));
        }
        dicionarioMusica[musica].start();
    }
    #endregion
}
