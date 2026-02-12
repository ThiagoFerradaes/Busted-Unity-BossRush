using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BonecoTutorial : MonoBehaviour {
    [SerializeField] GameObject balaPreFab;
    [SerializeField] float velocidadeDeAtaque;
    [SerializeField] Vida vidaDoBoneco;
    [SerializeField] Image botaoDeTiro;
    [SerializeField] Sprite atirarLigado;
    [SerializeField] Sprite atirarDesligado;
    float cooldownEntreAsCuras = 5;
    bool podeAtirar;
    bool estouAtirando;
    readonly List<GameObject> listaDeBalas = new();


    private void Start() {
        CriandoPooling();
    }
    void CriandoPooling() {
        for (int i = 0; i < 10; i++) {
            GameObject aux = Instantiate(balaPreFab);
            aux.SetActive(false);
            listaDeBalas.Add(aux);
        }
    }
    private void Update() {
        if (podeAtirar && !estouAtirando) {
            StartCoroutine(nameof(Atirar));
        }
        RecuperarVida();
    }
    IEnumerator Atirar() {
        estouAtirando = true;
        GameObject bala = ObjetoDoPooling();
        bala.transform.SetPositionAndRotation(this.transform.position, this.transform.rotation);
        bala.SetActive(true);
        yield return new WaitForSeconds(velocidadeDeAtaque);
        estouAtirando = false;
    }
    GameObject ObjetoDoPooling() {
        for (int i = 0; i < listaDeBalas.Count; i++) {
            if (!listaDeBalas[i].activeInHierarchy) {
                return listaDeBalas[i];
            }
        }
        return null;
    }
    public void BotaoLigarOuDesligar() {
        if (podeAtirar) {
            podeAtirar = false;
            botaoDeTiro.sprite = atirarLigado;
        }
        else {
            podeAtirar = true;
            botaoDeTiro.sprite = atirarDesligado;
        }
    }
    void RecuperarVida() {
        cooldownEntreAsCuras -= Time.deltaTime;
        if (cooldownEntreAsCuras < 0) {
            vidaDoBoneco.vidaAtual = vidaDoBoneco.vidaMaxima;
            cooldownEntreAsCuras = 5;
        }
    }
}
