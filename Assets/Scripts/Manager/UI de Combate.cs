using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIdeCombate : MonoBehaviour {
    #region Variaveis
    [Header("Vida do jogador")]
    public Controller controllerDoJogador;
    public Vida vidaDoJogador;
    public Image barraDeVidaDoJogador;
    public TextMeshProUGUI textoBarraDeVidaJogador;

    [Header("Energia do jogador")]
    public SupremosDescricao infoSupremo;
    public Image barraDeEnergia;

    [Header("Escudo")]
    public Image barraDeEscudo;
    public Image quantiaDeEscudo;
    public TextMeshProUGUI textoEscudo;

    [Header("Supremo")]
    public Image barraSupremo;
    public TextMeshProUGUI textoSupremo;
    public GameObject efeitoQuandoOSupremoCarrega;
    public Image imagemDoSupremo;
    public TextMeshProUGUI textoTeclaSupremo;
    public Sprite[] spritesDoSupremo;
    [HideInInspector] public bool podeCorrotinaSupremo;

    [Header("Habilidade Um")]
    [SerializeField] AudioManager aManager;
    public HabilidadesDescricao infoHabilidade;
    public InputActionAsset mapaDeTeclas;
    public Image barraHabilidadeUm;
    public Image fundoDaHabilidadeUm;
    public TextMeshProUGUI textoHabilidadeUm;
    public Sprite[] spritesDaHabilidadeUm;
    public GameObject efeitoHabilidadeUmPronta;
    public TextMeshProUGUI textoTeclaHabilidadeUm;
    [HideInInspector] public bool podeCorrotinaHabilidadeUm;

    [Header("Habilidade Dois")]
    public Image barraHabilidadeDois;
    public Image fundoDaHabilidadeDois;
    public TextMeshProUGUI textoHabilidadeDois;
    public Sprite[] spritesDaHabilidadeDois;
    public GameObject efeitoHabilidadeDoisPronta;
    public TextMeshProUGUI textoTeclaHabilidadeDois;
    [HideInInspector] public bool podeCorrotinaHabilidadeDois;

    [Header("Inimigo")]
    public Image barraVidaInimigo;
    public Vida vidaDoInimigo;

    [Header("Dano no inimigo")]
    public GameObject textoPreFab;
    public RectTransform posicaoTextoDanoUm;
    public RectTransform posicaoTextoDanoDois;
    public Canvas canvas;
    [HideInInspector] public List<GameObject> listaDoDano = new();
    [HideInInspector] public int indexDoDano;
    #endregion

    #region Métodos
    public virtual void Start() {
        CriarPooling();
        TrocarImagemHabilidadeUm();
        TrocarImagemHabilidadeDois();
    }
    public virtual void Update() {
        VidaDoJogador();
        EnergiaDoJogador();
        Supremo();
        EscudoDoJogador();
        HabilidadeUm();
        HabilidadeDois();
        VidaInimigo();
    }
    void VidaDoJogador() {
        barraDeVidaDoJogador.fillAmount = vidaDoJogador.vidaAtual / vidaDoJogador.vidaMaxima;
        textoBarraDeVidaJogador.text = vidaDoJogador.vidaAtual.ToString("F0") + " / " + vidaDoJogador.vidaMaxima.ToString("F0");
    }
    void EscudoDoJogador() {
        if (vidaDoJogador.escudoOn) {
            barraDeEscudo.enabled = true;
            barraDeEscudo.fillAmount = vidaDoJogador.escudoAtual / vidaDoJogador.tamanhoDoEscudo;
            quantiaDeEscudo.enabled = true;
            textoEscudo.enabled = true;
            textoEscudo.text = vidaDoJogador.escudoAtual.ToString("F0");
        }
        else {
            barraDeEscudo.enabled = false;
            quantiaDeEscudo.enabled = false;
            textoEscudo.enabled = false;
        }
    }
    void EnergiaDoJogador() {
        barraDeEnergia.fillAmount = Global.energia / infoSupremo.custoDeEnergiaDoSupremo;
    }
    void HabilidadeUm() {
        if (infoHabilidade.habilidadeUmAtiva) {
            barraHabilidadeUm.fillAmount = 1f;
        }
        else {
            barraHabilidadeUm.fillAmount = infoHabilidade.cooldownDaHabilidadeUmAtual / infoHabilidade.cooldownHabilidadeUm;
        }
        if (infoHabilidade.cooldownDaHabilidadeUmAtual <= 0 || infoHabilidade.habilidadeUmAtiva) {
            textoHabilidadeUm.text = "";
            if (podeCorrotinaHabilidadeUm) {
                StartCoroutine(LigaOEfeitoHabilidade(1));
            }
        }
        else {
            textoHabilidadeUm.text = infoHabilidade.cooldownDaHabilidadeUmAtual.ToString("F0");
            podeCorrotinaHabilidadeUm = true;
        }
        textoTeclaHabilidadeUm.text = mapaDeTeclas.FindAction("HabilidadeUm").GetBindingDisplayString();
    }
    IEnumerator LigaOEfeitoHabilidade(int indexHabilidade) {
        if (indexHabilidade == 1) {
            podeCorrotinaHabilidadeUm = false;
            efeitoHabilidadeUmPronta.SetActive(true);
            aManager.TocarSomDoJogo(aManager.somUIHabilidadePronta);
            yield return new WaitForSeconds(0.5f);
            efeitoHabilidadeUmPronta.SetActive(false);
        }
        else {
            podeCorrotinaHabilidadeDois = false;
            efeitoHabilidadeDoisPronta.SetActive(true);
            aManager.TocarSomDoJogo(aManager.somUIHabilidadePronta);
            yield return new WaitForSeconds(0.5f);
            efeitoHabilidadeDoisPronta.SetActive(false);
        }

    }
    void HabilidadeDois() {
        if (infoHabilidade.habilidadeDoisAtiva) {
            barraHabilidadeDois.fillAmount = 1f;
        }
        else {
            barraHabilidadeDois.fillAmount = infoHabilidade.cooldownDaHabilidadeDoisAtual / infoHabilidade.cooldownHabilidadeDois;
        }
        if (infoHabilidade.cooldownDaHabilidadeDoisAtual <= 0 || infoHabilidade.habilidadeDoisAtiva) {
            textoHabilidadeDois.text = "";
            if (podeCorrotinaHabilidadeDois) {
                StartCoroutine(LigaOEfeitoHabilidade(2));
            }
        }
        else {
            textoHabilidadeDois.text = infoHabilidade.cooldownDaHabilidadeDoisAtual.ToString("F0");
            podeCorrotinaHabilidadeDois = true;
        }
        textoTeclaHabilidadeDois.text = mapaDeTeclas.FindAction("HabilidadeDois").GetBindingDisplayString();
    }
    void Supremo() {
        barraSupremo.fillAmount = infoSupremo.cooldownDoSupremoAtual / infoSupremo.cooldownDoSupremo;
        if (infoSupremo.cooldownDoSupremoAtual <= 0) {
            textoSupremo.text = "";
            if (Global.energia >= infoSupremo.custoDeEnergiaDoSupremo) {
                if (podeCorrotinaSupremo) {
                    StartCoroutine(LigaOEfeitoDoSupremo());
                }
            }
        }
        else {
            textoSupremo.text = infoSupremo.cooldownDoSupremoAtual.ToString("F0");
            podeCorrotinaSupremo = true;
        }
        textoTeclaSupremo.text = mapaDeTeclas.FindAction("Supremo").GetBindingDisplayString();
    }
    IEnumerator LigaOEfeitoDoSupremo() {
        podeCorrotinaSupremo = false;
        efeitoQuandoOSupremoCarrega.SetActive(true);
        aManager.TocarSomDoJogo(aManager.somUISupremoPronto);
        yield return new WaitForSeconds(0.5f);
        efeitoQuandoOSupremoCarrega.SetActive(false);

    }
    public virtual void VidaInimigo() {

        barraVidaInimigo.fillAmount = vidaDoInimigo.vidaAtual / vidaDoInimigo.vidaMaxima;
    }
    void CriarPooling() {
        for (int i = 0; i < 20; i++) {
            GameObject aux = Instantiate(textoPreFab);
            aux.SetActive(false);
            aux.transform.SetParent(canvas.transform);
            listaDoDano.Add(aux);
        }
    }
    TextMeshProUGUI RetornoDeTexto() {
        for (int i = 0; i < listaDoDano.Count; i++) {
            if (!listaDoDano[i].activeInHierarchy) {
                indexDoDano = i;
                return listaDoDano[i].GetComponent<TextMeshProUGUI>();
            }
        }
        return null;
    }
    public void ExibindoDano(float dano) {
        if (controllerDoJogador.tutorial) {
            TextMeshProUGUI texto = RetornoDeTexto();
            if (indexDoDano % 2 == 0) {
                texto.rectTransform.SetPositionAndRotation(posicaoTextoDanoUm.position, posicaoTextoDanoUm.rotation);
            }
            else {
                texto.rectTransform.SetPositionAndRotation(posicaoTextoDanoDois.position, posicaoTextoDanoDois.rotation);
            }
            texto.text = "-" + dano.ToString("F0");
            texto.gameObject.SetActive(true);
            TextoDoDanoSubindo(texto);
        }
    }
    void TextoDoDanoSubindo(TextMeshProUGUI texto) {
        texto.rectTransform.DOLocalMoveY((texto.transform.localPosition.y + 100f), 0.2f).SetEase(Ease.Linear).OnComplete(() =>
        {
            texto.gameObject.SetActive(false);
        });
    }
    public void TrocarImagemHabilidadeUm() {
        switch (Global.HabilidadeUm) {
            case HabilidadesBasicas.Boomerang:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[0];
                break;
            case HabilidadesBasicas.Bomba_Eletrica:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[1];
                break;
            case HabilidadesBasicas.Tachinhas:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[2];
                break;
            case HabilidadesBasicas.PostoDeCura:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[3];
                break;
            case HabilidadesBasicas.Escudo:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[4];
                break;
            case HabilidadesBasicas.ConstrucaoDeParede:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[5];
                break;
            case HabilidadesBasicas.Boost:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[6];
                break;
            case HabilidadesBasicas.Distancia_Aumentada:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[7];
                break;
            case HabilidadesBasicas.Drone:
                fundoDaHabilidadeUm.sprite = spritesDaHabilidadeUm[8];
                break;
        }
    }
    public void TrocarImagemHabilidadeDois() {
        switch (Global.HabilidadeDois) {
            case HabilidadesBasicas.Boomerang:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[0];
                break;
            case HabilidadesBasicas.Bomba_Eletrica:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[1];
                break;
            case HabilidadesBasicas.Tachinhas:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[2];
                break;
            case HabilidadesBasicas.PostoDeCura:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[3];
                break;
            case HabilidadesBasicas.Escudo:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[4];
                break;
            case HabilidadesBasicas.ConstrucaoDeParede:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[5];
                break;
            case HabilidadesBasicas.Boost:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[6];
                break;
            case HabilidadesBasicas.Distancia_Aumentada:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[7];
                break;
            case HabilidadesBasicas.Drone:
                fundoDaHabilidadeDois.sprite = spritesDaHabilidadeDois[8];
                break;
        }
    }
    public void TrocarImagemDoSupremo() {
        switch (Global.supremo) {
            case Supremos.Foguete:
                imagemDoSupremo.sprite = spritesDoSupremo[0];
                break;
            case Supremos.TiroMetralhadora:
                imagemDoSupremo.sprite = spritesDoSupremo[1];
                break;
            case Supremos.RoboAuxiliar:
                imagemDoSupremo.sprite = spritesDoSupremo[2];
                break;
            case Supremos.TempestadeEletrica:
                imagemDoSupremo.sprite = spritesDoSupremo[3];
                break;
            case Supremos.ChuvaDeSucata:
                imagemDoSupremo.sprite = spritesDoSupremo[4];
                break;
            case Supremos.CalorDeMatar:
                imagemDoSupremo.sprite = spritesDoSupremo[5];
                break;
        }
    }
    #endregion
}
