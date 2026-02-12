using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class Bullseye : MonoBehaviour {
    public EstadosBullseye estadoAtual;
    public AssaltoBullseye estadoUm = new();
    public UrroBullseye estadoDois = new();

    public static event Action OnDeath;
    bool dead = false;

    [Header("Componentes")]
    public Vida vidaDoBullseye;
    public MeshRenderer meshR;
    public Material materialTeste;
    public Controller jogador;
    public Animator anim;
    public Rig rig;
    public AudioManager aManager;

    [Header("Atributos")]
    public bool capituloUm;
    public float velocidadeDeAndar;
    public float tempoQueFicaAndandoAntesDeAtacar;

    [Header("Passiva Estado Assalto")]
    public float quantiaDeEscudoQueRecebe;
    public float tempoParaVaporLigarAssalto;

    [Header("Ataques Geral Estado Assalto")]
    public float distanciaMuitoPerto;
    public float distanciaPerto;
    public float distanciaMedia;
    public float distanciaLonge;
    public float tempoEntreOsAtaques;

    [Header("Ataque Pisada")]
    public GameObject pisadaGameObject;
    public float danoDaPisada;
    public float tempoQueAPisadaGameObjectFicaLigada;
    public float cooldownEntreAsPisadas;

    [Header("Ataque Chifrada")]
    public GameObject chifradaHitBox;
    public float danoDaChifrada;
    public float distanciaEntreOJogadorEOFinalDaChifrada;
    public float tempoDeDuracaoDoAtaqueChifrada;
    public float cooldownEntreAsChifradas;

    [Header("Ataque Jogar Pedra")]
    public GameObject pedraGameObject;
    public float danoDaPedraAssalto;
    public float cooldownEntreAsPedras;
    public float tempoDoVooDaPedra;
    public Transform posicaoInicialDaPedra;
    [HideInInspector] public List<GameObject> listaPedra = new();

    [Header("Ataque Salto Supremo")]
    public GameObject impactoDoSaltoGameObject;
    public float danoDoImpactoDoSaltoSupremo;
    public float distanciaEntreOJogadorEOFinalDoSalto;
    public float forcaDoSaltoSupremo;
    public float duracaoDoSaltoSupremo;
    public float tempoQueOImpactoGameObjectFicaLigado;
    public float cooldownEntreOsSaltos;

    [Header("Pulo inicial do estado Urro")]
    public Transform posicaoDoEstadoUrro;
    public float forcaDoPuloInicialDoUrro;
    public float duracaoDoPuloInicialUrro;

    [Header("SobreCarga Urro")]
    public float tempoDeSobreCargaUrro;

    [Header("Urro Roxo")]
    public GameObject laserUrroRoxoGameObject;
    public float danoDaInstanciaDoLaser;
    public float tempoEntreOsDanosDoLaser;
    public float tempoDeDuracaoDoUrroRoxo;

    [Header("Urro Amarelo")]
    public GameObject[] ondasDeTerremoto;
    public float danoDoTerremoto;
    public float tempoEntreCadaOndaDeTerremoto;
    public float quantoCresceAOndaDeTerremoto;
    public float tempoPraCrescerAOndaDeTerremoto;
    public Vector3 scaleOriginalDaOndaDeTerremoto;

    [Header("Urro Azul")]
    public GameObject pedraAvalancheUrroAzul;
    public float danoDaPedraAvalanche;
    public float quantiaDePedrasAvalanche;
    public float limiteEmXAvalancheDireita;
    public float limiteEmXAvalancheEsquerda;
    public float limiteEmZAvalancheCima;
    public float limiteEmZAvalancheBaixo;
    public float alturaYAvalanche;
    public float tempoEntreCadaPedraAvalanche;
    public float tempoParaCadaPedraCair;
    public float duracaoDaExplosaoDaPedraAvalanche;
    [HideInInspector] public List<GameObject> listaDePedrasAvalanche = new();

    [Header("Urro Vermelho")]
    public GameObject saqueadorUrroVermelho;
    public float danoDaExplosaoDoSaqueador;
    public float quantiaDeSaqueadores;
    public float velocidadeDosSaqueadores;
    public float distanciaParaSaqueadorExplodir;
    public float xDaParedeDireita;
    public float xDaParedeEsquerda;
    public float limiteEmZSaqueadoresCima;
    public float limiteEmZSaqueadoresBaixo;
    public float alturaYDosSaqueadores;
    public float tempoEntreCadaSaqueador;
    public float duracaoDaExplosaoDoSaqueador;
    [HideInInspector] public List<GameObject> listaSaqueadores = new();


    private void Start() {
        estadoAtual = estadoUm;
        estadoAtual.EntrarNoEstado(this);
    }

    private void Update() {
        if (!Global.cutscenAcontecendo && !dead) {
            estadoAtual.UpdateDoEstado();
        }

        if (vidaDoBullseye.vidaAtual <= 0 && !dead) {
            StopAllCoroutines();
            StartCoroutine(Death());
        }
    }
    IEnumerator Death() {
        dead = true;
        GetComponent<Collider>().enabled = false;
        AnimatorStateInfo animInfo = anim.GetCurrentAnimatorStateInfo(0);

        anim.SetTrigger("Death");

        while (!animInfo.IsName("Death")) {
            yield return null;
            animInfo = anim.GetCurrentAnimatorStateInfo(0);
        }

        while (animInfo.normalizedTime < 1) {
            yield return null;
            animInfo = anim.GetCurrentAnimatorStateInfo(0);
        }

        OnDeath?.Invoke();
    }
    public void TrocarDeEstados(EstadosBullseye estadoNovo) {
        estadoAtual = estadoNovo;
        estadoAtual.EntrarNoEstado(this);
    }

    public void CriarPoolingPedra() {
        GameObject aux = Instantiate(pedraGameObject);
        aux.SetActive(false);
        listaPedra.Add(aux);
    }

    public void CriarPoolingSaqueadores() {
        for (int i = 0; i < quantiaDeSaqueadores; i++) {
            GameObject aux = Instantiate(saqueadorUrroVermelho);
            aux.SetActive(false);
            listaSaqueadores.Add(aux);
        }
    }

    public void CriarPoolingPedraAvalanche() {
        for (int i = 0; i < quantiaDePedrasAvalanche; i++) {
            GameObject aux = Instantiate(pedraAvalancheUrroAzul);
            aux.SetActive(false);
            aux.GetComponent<PedraAvalancheBullseye>().parent = this;
            listaDePedrasAvalanche.Add(aux);
        }
    }
}
