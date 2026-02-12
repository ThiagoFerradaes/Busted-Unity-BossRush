using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Bones : MonoBehaviour {
    // Estados
    public EstadosBones estadoAtual;
    public FugaBones estadoUm = new();
    public PerseguicaoBones estadoDois = new();
    bool start;

    public static event Action OnDeath;
    bool dead;

    [Header("Componentes")]
    public AudioManager aManager;

    [Header("Passiva")]
    public bool capituloTres;
    public float velocidadeDePerdaDeVida;
    public Vida vidaDoJogador;
    public Vida vidaBones;
    public float porcentagemDeVidaPerdidaDoJogadorNaCorrosao;
    public float porcentagemDeVidaRecebidaBonesCorrupcao;
    [HideInInspector] public float quantiaDeCorrosao;
    [HideInInspector] public float quantiaDeSentenca;
    [HideInInspector] public float quantiaDeFuria = 0;
    [HideInInspector] public bool jogadorCorrompido;
    public static event Action OnCorrosion;


    [Header("Ataques no geral")]
    public Animator anim;
    public float tempoEntreAtaques;
    public GameObject[] metralhadoras;

    [Header("Passiva")]
    [SerializeField] int stacksCorrosao;
    [SerializeField] int stacksSentenca;

    [Header("Entrada no estado Fuga")]
    public Vector3 posicaoDoEstadoFuga;
    public float forcaDoPuloDaEntradaFuga;
    public float duracaoDoPuloDaEntradaFuga;

    [Header("Ataque Metralhadora")]
    public GameObject balaMetralhadoraGameObject;
    public float danoBalaMetralhadora;
    public float velocidadeBalaMetralhadora;
    public float tempoDeVidaBalaMetralhadora;
    public int quantiaDeBalasMetralhadora;
    public float duracaoDaMetralhadora;
    public float tempoEntreCadaBalaMetralhadora;
    public float tempoParaVirarParaAPosicaoInicialMetralhadora;
    public Vector3 rotacaoInicialDaMetralhadora;
    public Vector3 rotacaoFinalDaMetralhadora;
    public Transform[] posicoesDaMetralhadora;
    [HideInInspector] public List<GameObject> listaMetralhadora = new();

    [Header("Ataque Cuspida")]
    public GameObject cuspidaGameObject;
    public GameObject pocaCuspidaGameObject;
    public float desaceleracaoDaPoca;
    public float quantidadeDeCuspidas;
    public float tempoEntreAsCuspidas;
    public float forcaDoPuloCuspida;
    public float duracaoDoPuloDaCuspida;
    public Transform[] direcoesDasCuspidas;
    public float[] limitesDaDistanciaDaCuspida;
    [HideInInspector] public List<GameObject> listaCuspidas = new();
    [HideInInspector] public List<GameObject> listaPoca = new();

    [Header("Ataque Escudo")]
    public GameObject paredeEscudo;
    public GameObject bombaParede;
    public float danoDaExplosaoBombaParede;
    public int quantiaDeBombasDaParede;
    public float forcaDoPuloDaBombaParede;
    public float duracaoDoPuloDaBombaParede;
    public float duracaoDaExplosaoDaBombaParede;
    [HideInInspector] public int quantiaDeBombasDaParedeAtual;
    [HideInInspector] public List<GameObject> listaBombasDaParede = new();

    [Header("Escavar")]
    public float alturaDeBaixoDaTerra;
    public float tempoParaEscavar;
    public GameObject chifreBones;
    public GameObject particulaEscavar;

    [Header("Ataque Triângulo da Morte")]
    public GameObject trianguloDaMorteGameObject;
    public Vector3[] posicoesDoTrianguloDaMorte;
    public float danoDoTrianguloDaMorte;
    public float quantasVezesOTriganuloAparece;
    public float tempoParaChegarNaPosicaoDoTrianguloDaMorte;
    public float tempoParaVirarParaAPosicaoTrianguloDaMorte;
    public float tempoParaVirarProJogadorTrianguloDaMorte;
    public float tempoQueOTrianguloFicaLigado;
    public float tempoEntreOsTriangulos;

    [Header("Aviso do triângulo da morte")]
    public GameObject avisoDoTriangulo;
    public float quantasVezesOTrianguloPisca;
    public float tempoEntreAsPiscadas;

    [Header("Ataque Espeto")]
    public GameObject espetoGameObject;
    public float danoDeCadaEspeto;
    public float alturaEnterradoEspeto;
    public float tempoParaEnterrarEspeto;
    public float tempoParaChegarNoJogadorEspeto;
    public float quantasVezesBonesFazOAtaqueEspeto;
    public float tempoEntreOsEspetos;
    public float tempoEntreOEspetoPrincipalEOsEspetosSecundarios;
    [HideInInspector] public List<GameObject> listaEspeto = new();

    [Header("Aviso Espeto")]
    public GameObject avisoEspeto;
    public float quantasVezesOAvisoEspetoPisca;
    public float tempoEntreAsPiscadasAvisoEspeto;
    public float tempoEntreOAvisoEspetoEOEspeto;

    [Header("Ataque Linha de perigo")]
    public GameObject objetoDaLinhaDePerigo;
    public Transform posicaoOriginalDoObjetoLinhaDePerigo;
    public float danoDeCadaObjetoLinhaDePerigo;
    public Vector3 scaleOriginicalDoObjetoLinhaDePerigo;
    public float quantidadeDeVezesDaLinhaDePerigo;
    public float tempoEntreOsAtaquesLinhaDePerigo;
    public float tempoParaVirarProJogadorLinhaDePerigo;
    public float tempoParaVirarParaAPosicaoLinhaDePerigo;
    public float tempoParaChegarAteAPosicaoLinhaDePerigo;
    public Vector3[] posicoesDoBonesDuranteLinhaDePerigo;
    public float tempoDeVidaDoObjetoLinha;
    public float velocidadeDoObjetoLinha;
    public Vector3 scaleDoObjetoLinha;
    [HideInInspector]public List<GameObject> listaObjetosLinhaDePerigo = new();

    [Header("Aviso da Linha de perigo")]
    public GameObject avisoLinhaDePerigo;
    public float vezesQueOAvisoLinhaDePerigoPisca;
    public float tempoQueOAvisoLinhaFicaLigado;
    public float tempoEntreOAvisoEOAtaqueLinha;

    [Header("Pulo da Terra")]
    public float alturaForaDaTerra;
    public float tempoDoPuloDaTerra;
    public float tempoAtordoadoPuloDaTerra;

    void Start() {
        start = true;
    }
    void PassarDanoParaTrianguloDaMorte() {
        trianguloDaMorteGameObject.GetComponent<DanoHabilidadesBones>().parent = this;
        trianguloDaMorteGameObject.GetComponent<DanoHabilidadesBones>().dano = danoDeCadaObjetoLinhaDePerigo;
    }
    void Update() {
        if (!Global.cutscenAcontecendo && !dead) {
            if (start) {
                start = false;
                estadoAtual = estadoUm;
                estadoAtual.EntrarNoEstado(this);
                CriarPoolings();
                PassarDanoParaTrianguloDaMorte();
            }
            else {
                estadoAtual.UpdateDoEstado();
                VerificandoStacksPassiva();
            }
        }

        if (vidaBones.vidaAtual <= 0 && !dead) {
            DOTween.KillAll();
            StopAllCoroutines();
            ResetAnimatorBools();
            StartCoroutine(Death());
        }
    }

    void ResetAnimatorBools() {
        foreach (AnimatorControllerParameter parameter in anim.parameters) {
            if (parameter.type == AnimatorControllerParameterType.Bool) {
                anim.SetBool(parameter.name, false);
            }
        }
    }
    IEnumerator Death() {
        dead = true;
        AnimatorStateInfo animInfo = anim.GetCurrentAnimatorStateInfo(0);
        anim.applyRootMotion = true;
        anim.SetTrigger("Death");

        while (!animInfo.IsName("Death")){
            yield return null;
            animInfo = anim.GetCurrentAnimatorStateInfo(0);
        }

        while (animInfo.normalizedTime < 1) {
            yield return null;
            animInfo = anim.GetCurrentAnimatorStateInfo(0);
        }

        OnDeath?.Invoke();

    }

    public void TrocarDeEstado(EstadosBones estadoNovo) {
        estadoAtual = estadoNovo;
        if (estadoNovo == estadoDois) {
            foreach(GameObject aux in metralhadoras) {
                aux.SetActive(false);
            }
        }
        estadoAtual.EntrarNoEstado(this);
    }

    public void VerificandoStacksPassiva() {
        if (!capituloTres) {
            if (quantiaDeCorrosao == stacksCorrosao) {
                quantiaDeCorrosao = 0;
                quantiaDeSentenca++;
                vidaDoJogador.vidaAtual -= (vidaDoJogador.vidaMaxima * porcentagemDeVidaPerdidaDoJogadorNaCorrosao);
                vidaBones.vidaAtual += (vidaBones.vidaMaxima * porcentagemDeVidaRecebidaBonesCorrupcao);
            }
            if (quantiaDeSentenca == stacksSentenca) {
                if (!jogadorCorrompido) {
                    jogadorCorrompido = true;
                    OnCorrosion?.Invoke();
                }
                vidaDoJogador.vidaAtual -= Time.deltaTime * velocidadeDePerdaDeVida;
            }
        }
    }

    void CriarPoolings() {
        // Cuspidas
        for (int i = 0; i < quantidadeDeCuspidas; i++) {
            GameObject aux = Instantiate(cuspidaGameObject);
            aux.SetActive(false);
            aux.GetComponent<CuspidaBones>().parent = this;
            aux.GetComponent<CuspidaBones>().index = i;
            listaCuspidas.Add(aux);
        }
        // Poças das Cuspidas
        for (int i = 0; i < quantidadeDeCuspidas; i++) {
            GameObject poca = Instantiate(pocaCuspidaGameObject);
            poca.SetActive(false);
            poca.GetComponent<PocaBones>().parent = this;
            listaPoca.Add(poca);
        }
        // Bombas da parede
        for (int i = 0; i < quantiaDeBombasDaParede; i++) {
            GameObject aux = Instantiate(bombaParede);
            aux.SetActive(false);
            aux.GetComponent<BombaParedeBones>().parent = this;
            aux.GetComponent<BombaParedeBones>().explosao.GetComponent<DanoHabilidadesBones>().parent = this;
            aux.GetComponent<BombaParedeBones>().explosao.GetComponent<DanoHabilidadesBones>().dano = danoDaExplosaoBombaParede;
            listaBombasDaParede.Add(aux);
        }
        // Balas da metralhadora
        for (int i = 0; i < quantiaDeBalasMetralhadora; i++) {
            GameObject aux = Instantiate(balaMetralhadoraGameObject);
            aux.SetActive(false);
            aux.GetComponent<DanoHabilidadesBones>().parent = this;
            aux.GetComponent<DanoHabilidadesBones>().dano = danoBalaMetralhadora;
            aux.GetComponent<BalaMetralhadoraBones>().velocidadeDaBala = velocidadeBalaMetralhadora;
            aux.GetComponent<BalaMetralhadoraBones>().tempoDeVida = tempoDeVidaBalaMetralhadora;
            listaMetralhadora.Add(aux);
        }
        // Objetos da linha de perigo
        for (int i = 0; i < quantidadeDeVezesDaLinhaDePerigo; i++) {
            GameObject aux = Instantiate(objetoDaLinhaDePerigo);
            aux.SetActive(false);
            aux.GetComponent<PedraLinhaDePerigoBones>().parent = this;
            aux.GetComponent<DanoHabilidadesBones>().parent = this;
            aux.GetComponent<DanoHabilidadesBones>().dano = danoDeCadaObjetoLinhaDePerigo;
            listaObjetosLinhaDePerigo.Add(aux);
        }
        // Espetos
        for (int i = 0; i < quantasVezesBonesFazOAtaqueEspeto; i++) {
            GameObject aux = Instantiate(espetoGameObject);
            aux.SetActive(false);
            aux.GetComponent<EspetoBones>().parent = this;
            aux.GetComponent<DanoHabilidadesBones>().parent = this;
            //aux.GetComponentInChildren<DanoHabilidadesBones>().parent = this;
            aux.GetComponent<DanoHabilidadesBones>().dano = danoDeCadaEspeto;
            //aux.GetComponentInChildren<DanoHabilidadesBones>().dano = danoDeCadaEspeto;
            listaEspeto.Add(aux);
        }
    }
    public void SoltarBombaParede() {
        GameObject aux = BombaDaParede();
        aux.transform.position = direcoesDasCuspidas[1].position;
        aux.SetActive(true);
        aManager.TocarSomDoJogo(aManager.somBombaEscudoIndoBones);
    }
    GameObject BombaDaParede() {
        for (int i = 0; i < listaBombasDaParede.Count; i++) {
            if (!listaBombasDaParede[i].activeInHierarchy) {
                return listaBombasDaParede[i];
            }
        }
        return null;
    }

}
