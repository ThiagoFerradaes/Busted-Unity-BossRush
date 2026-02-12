using DG.Tweening;
using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HabilidadeChapeu : MonoBehaviour
{
    #region Variaveis
    HabilidadesDescricao fonte;
    [HideInInspector] public bool estouEmAtaque;
    float tempoDoAtaque;

    Vector3 distanciaTotal;
    bool ataque;
    bool parado;
    bool podeDano_Energia = true;
    float tempoEntreOsDanos;

    #endregion

    #region Métodos
    private void OnEnable() {
        fonte = GameObject.FindAnyObjectByType<HabilidadesDescricao>();

        tempoDoAtaque = fonte.distanciaQueOChapeuVai / fonte.velocidadeDoChapeu;

        distanciaTotal = new Vector3(fonte.controllerDoJogador.rotacionador.transform.position.x, fonte.controllerDoJogador.rotacionador.
            transform.position.y + 1f, fonte.controllerDoJogador.rotacionador.transform.position.z) + (fonte.controllerDoJogador.rotacionador.
            transform.right * fonte.distanciaQueOChapeuVai);

        if (estouEmAtaque) {
            SeguirJogador();
            StartCoroutine(RitmoDoAtaque());
        }
    }
    void SeguirJogador() {
        transform.position = new Vector3(fonte.transform.position.x, fonte.transform.position.y + 1f, fonte.transform.position.z);
        transform.rotation = fonte.controllerDoJogador.rotacionador.transform.rotation;
    }
    private void Update() {
        MovimentacaoDoChapeu();
        tempoEntreOsDanos -= Time.deltaTime;
        if (tempoEntreOsDanos <= 0) {
            tempoEntreOsDanos = 0;
            podeDano_Energia = true;
        }       

    }
    void MovimentacaoDoChapeu() {
        transform.Rotate(0, Time.deltaTime * fonte.voltasDoChapeuParado, 0);
        if (ataque == true && parado == false) {
            transform.position = Vector3.MoveTowards(transform.position, distanciaTotal, Time.deltaTime * fonte.velocidadeDoChapeu);
        }
        else if (ataque == false && parado == true) {

        }
        else if (ataque == false && parado == false) {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(fonte.transform.position.x,
                fonte.transform.position.y + 1f, fonte.transform.position.z), Time.deltaTime * fonte.velocidadeDoChapeu);

            if (Vector3.Distance(fonte.transform.position, transform.position) < 1.5f) {
                estouEmAtaque = false;
                End();
                fonte.LigarChapeu();
            }
        }
    }
    IEnumerator RitmoDoAtaque() {
        ataque = true;
        fonte.controllerDoJogador.audio.TocarSomDoJogo(fonte.controllerDoJogador.audio.somChapeuIndo);
        yield return new WaitForSeconds(tempoDoAtaque);
        ataque = false;
        parado = true;
        yield return new WaitForSeconds(fonte.tempoQueOChapeuRodaParado);
        parado = false;
    }
    void End() {
        if (fonte.controllerDoJogador.audio.dicionarioSFX.ContainsKey(fonte.controllerDoJogador.audio.somChapeuIndo)) {
            fonte.controllerDoJogador.audio.dicionarioSFX[fonte.controllerDoJogador.audio.somChapeuIndo].stop(STOP_MODE.IMMEDIATE);
        }
        gameObject.SetActive(false);
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Inimigo")) {
            fonte.controllerDoJogador.energia.RecuperarEnergia(fonte.energiaGeradaChapeu);
            other.GetComponent<Vida>().ReceberDano(fonte.danoCausadoPrimeiroContatoChapeu * Global.DanoGeral * Global.DanoBase);
            //fonte.controllerDoJogador.uiCombate.ExibindoDano(fonte.danoCausadoPrimeiroContatoChapeu * Global.DanoBase * Global.DanoGeral);
            podeDano_Energia = false;
            tempoEntreOsDanos = fonte.tempoEntreOsDanosChapeuParado;
            fonte.controllerDoJogador.audio.TocarSomDoJogo(fonte.controllerDoJogador.audio.somChapeuDano);
        }
    }
    private void OnTriggerStay(Collider other) {
        if (parado && other.gameObject.CompareTag("Inimigo")) {
            if (podeDano_Energia) {
                fonte.controllerDoJogador.energia.RecuperarEnergia(fonte.energiaGeradaChapeu);
                other.GetComponent<Vida>().ReceberDano(fonte.danoCausadoChapeuParado * Global.DanoGeral * Global.DanoBase);
                //fonte.controllerDoJogador.uiCombate.ExibindoDano(fonte.danoCausadoChapeuParado * Global.DanoBase * Global.DanoGeral);
                podeDano_Energia = false;
                tempoEntreOsDanos = fonte.tempoEntreOsDanosChapeuParado;
                fonte.controllerDoJogador.audio.TocarSomDoJogo(fonte.controllerDoJogador.audio.somChapeuDano);
            }
        }
    }
    #endregion
}
