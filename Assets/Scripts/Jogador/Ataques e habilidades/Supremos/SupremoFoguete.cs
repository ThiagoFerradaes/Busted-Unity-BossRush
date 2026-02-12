using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SupremoFoguete : MonoBehaviour {
    #region Variáveis
    SupremosDescricao fonte;
    [SerializeField] GameObject particulaDaExplosao;
    [SerializeField] MeshRenderer meshRenderer;
    [SerializeField] float tempoDaExplosao;
    bool podeAndar;

    #endregion

    #region Métodos
    void OnEnable() {
        podeAndar = true;
        meshRenderer.enabled = true;
        CancelInvoke();
        fonte = FindAnyObjectByType<SupremosDescricao>();
        Invoke(nameof(End), fonte.tempoDeVida);
    }

    void Update() {
        if (podeAndar)
            transform.Translate(fonte.velocidadeDeMovimento * Time.deltaTime * Vector3.right);
    }

    void End() {
        this.gameObject.SetActive(false);
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Inimigo")) {
            other.GetComponent<Vida>().ReceberDano(fonte.danoDoFoguete * Global.DanoGeral * Global.DanoBase);
            fonte.controlerDoJogador.audio.TocarSomDoJogo(fonte.controlerDoJogador.audio.somDoFogueteExplodindo);
            podeAndar = false;
            StartCoroutine(Explosao());
        }
    }

    IEnumerator Explosao() {
        meshRenderer.enabled = false;
        particulaDaExplosao.SetActive(true);
        yield return new WaitForSeconds(tempoDaExplosao);
        particulaDaExplosao.SetActive(false);
        End();
    }
    #endregion
}
