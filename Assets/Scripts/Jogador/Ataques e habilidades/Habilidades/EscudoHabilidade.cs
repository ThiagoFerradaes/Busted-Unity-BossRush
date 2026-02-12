using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EscudoHabilidade : MonoBehaviour
{
    HabilidadesDescricao fonte;

    private void OnEnable() {
        fonte = FindAnyObjectByType<HabilidadesDescricao>();
    }
    void Update()
    {
        transform.position = fonte.transform.position;
        transform.Rotate(0, Time.deltaTime * fonte.velocidadeDeRotacaoDoEscudo, 0);
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
}
