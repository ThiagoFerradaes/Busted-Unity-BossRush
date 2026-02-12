using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TiroBase : MonoBehaviour
{
    #region Variáveis
    [Header ("Atributos específicos")]
    public float distancia;
    [SerializeField] float danoDessaBala;
    [SerializeField] float energiaGerada;
    public float cooldownEntreOsTiros;
    Controller controleDoJogador;

    [Header("Atributos gerais")]
    [SerializeField] float velocidadeDeMovimento;
    [SerializeField] GameObject particulaDoTiro;

    float tempoDeVida;
    float velocidadeFinal;
    #endregion

    #region Métodos
    void OnEnable()
    {
        controleDoJogador = FindAnyObjectByType<Controller>();
        velocidadeFinal = velocidadeDeMovimento + (Global.VelocidadeDeAtaque * Global.VelocidadeDeAtaqueBase);
        tempoDeVida = distancia / velocidadeFinal;
        CancelInvoke();
        if (particulaDoTiro != null) { particulaDoTiro.SetActive(true); }
        Invoke(nameof(End), tempoDeVida);
    }

    void Update()
    {
        transform.Translate(Time.deltaTime * velocidadeFinal * Vector3.right);
    }

    void End() {
        gameObject.SetActive(false);
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
    private void OnDisable() {
        if (particulaDoTiro != null) { particulaDoTiro.SetActive(false); }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Inimigo")) {
            controleDoJogador.energia.RecuperarEnergia(energiaGerada);
            other.GetComponent<Vida>().ReceberDano(danoDessaBala * Global.DanoBase * Global.DanoGeral);
            End();
        }
    }
    #endregion
}
