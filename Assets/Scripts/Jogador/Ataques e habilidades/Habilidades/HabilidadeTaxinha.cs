using UnityEngine;

public class HabilidadeTaxinha : MonoBehaviour {
    [HideInInspector] public float tempoDeVida;
    HabilidadesDescricao fonte;
    bool podeExplodir;
    float tempoPraExplodir;

    private void OnEnable() {
        fonte = FindAnyObjectByType<HabilidadesDescricao>();
        CancelInvoke();
        Invoke(nameof(End), tempoDeVida);
        tempoPraExplodir = 2f;
    }
    private void Update() {

        tempoPraExplodir -= Time.deltaTime;

        if (tempoPraExplodir <= 0) {
            podeExplodir = true;
        }
    }
    void End() {
        gameObject.SetActive(false);
    }

    public void Destruir() {
        Destroy(this.gameObject);
    }

    private void OnTriggerStay(Collider other) {
        if (podeExplodir) {
            if (other.gameObject.CompareTag("Inimigo")) {
                fonte.controllerDoJogador.energia.RecuperarEnergia(fonte.energiaDeCadaTaxinha);
                other.GetComponent<Vida>().ReceberDano(fonte.danoDeCadaTaxinha * Global.DanoGeral * Global.DanoBase);
                //fonte.controllerDoJogador.uiCombate.ExibindoDano(fonte.danoDeCadaTaxinha * Global.DanoBase * Global.DanoGeral);
                End();
            }
        }
    }
}
