using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoostHabilidade : MonoBehaviour
{
    HabilidadesDescricao fonte;

    private void OnEnable() {
        fonte = FindAnyObjectByType<HabilidadesDescricao>();
    }
    void Update()
    {
        transform.position = fonte.transform.position;
    }

    public void Destruir() {
        Destroy(this.gameObject);
    }
}
