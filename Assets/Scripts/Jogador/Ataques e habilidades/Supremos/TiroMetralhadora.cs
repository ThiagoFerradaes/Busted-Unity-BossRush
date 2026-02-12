using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TiroMetralhadora : MonoBehaviour
{
    SupremosDescricao fonte;
    #region Métodos
    void OnEnable()
    {
        fonte = FindAnyObjectByType< SupremosDescricao>();
        CancelInvoke();
        Invoke(nameof(End), 4);
    }

    void Update()
    {
        transform.Translate(25 * Time.deltaTime * Vector3.right);
    }

    void End() {
        gameObject.SetActive(false);
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Inimigo")) {
            other.GetComponent<Vida>().ReceberDano(fonte.danoDoTiroMetralhadora * Global.DanoBase * Global.DanoGeral);
            End();
        }
    }
    #endregion
}
