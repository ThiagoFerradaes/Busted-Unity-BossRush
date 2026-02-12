using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaqueadoresBullseye : MonoBehaviour {
    Bullseye parent;
    Controller jogador;
    Coroutine corrotinaExplosao;
    [SerializeField] GameObject explosao;
    [SerializeField] Vida vida;
    [SerializeField] GameObject roda;
    [SerializeField] float velocidadeDaRoda;
    AudioManager aManager;
    bool podeEntrarNaCorrotina;
    bool morto;
    private void OnEnable() {
        transform.localScale = Vector3.one;
        podeEntrarNaCorrotina = true;
        parent = FindAnyObjectByType<Bullseye>();
        explosao.SetActive(false);
        explosao.GetComponent<DanoGenerico>().dano = parent.danoDaExplosaoDoSaqueador;
        jogador = FindAnyObjectByType<Controller>();
        aManager = FindAnyObjectByType<AudioManager>();
        morto = false;
        parent.aManager.TocarSomDoJogo(parent.aManager.somSaqueadorNascendo);
        GetComponent<Collider>().enabled = true;
    }

    void Update() {
        if (vida.vidaAtual > 0) { Movimentacao(); }
        else {
            if (!morto) {
                morto = true; 
                GetComponent<Collider>().enabled = false;
                aManager.TocarSomDoJogo(aManager.somSaqueadorMorrendo);
            }
        }
    }
    void Movimentacao() {
        if (Vector3.Distance(this.transform.position, parent.jogador.transform.position) <= parent.distanciaParaSaqueadorExplodir) {
            if (podeEntrarNaCorrotina) {
                corrotinaExplosao = StartCoroutine(Explodir());
            }
        }
        else {
            transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(parent.jogador.transform.position.x,
                this.transform.position.y, parent.jogador.transform.position.z), parent.velocidadeDosSaqueadores * Time.deltaTime);

            roda.transform.Rotate(Time.deltaTime * velocidadeDaRoda * Vector3.right);

            transform.LookAt(jogador.transform.position);
        }
    }
    void End() {
        gameObject.SetActive(false);
    }
    
    IEnumerator Explodir() {
        podeEntrarNaCorrotina = false;
        explosao.SetActive(true);
        aManager.TocarSomDoJogo(aManager.somSaqueadorExplodindo);
        yield return new WaitForSeconds(parent.duracaoDaExplosaoDoSaqueador);
        explosao.SetActive(false);
        End();
    }
}
