using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TiroRobo : MonoBehaviour
{
    SupremosDescricao fonte;
    #region Métodos
    private void OnEnable() {
        CancelInvoke();
        Invoke(nameof(End), 5);
        fonte = FindAnyObjectByType<SupremosDescricao>();
    }
    void Update()
    {
        transform.Translate(20 * Time.deltaTime * Vector3.right);
    }

    void End() {
        gameObject.SetActive(false);
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Inimigo")) {
            other.GetComponent<Vida>().ReceberDano(fonte.danoDoTiroDoRobo * Global.DanoGeral * Global.DanoBase);
            //fonte.controlerDoJogador.uiCombate.ExibindoDano(fonte.danoDoTiroDoRobo * Global.DanoBase * Global.DanoGeral);
            End();
        }
    }
    #endregion
}
