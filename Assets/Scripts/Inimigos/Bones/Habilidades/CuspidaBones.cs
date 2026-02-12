using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuspidaBones : MonoBehaviour
{
    [HideInInspector] public Bones parent;
    [HideInInspector] public int index;
    private void OnEnable() {
        transform.DOJump(AcharPosicao(), parent.forcaDoPuloCuspida, 1, parent.duracaoDoPuloDaCuspida).
            OnComplete(() =>
            {
                End();
            });
    }

    Vector3 AcharPosicao() {
        Vector3 direcao = parent.direcoesDasCuspidas[index].position - parent.transform.position;
        Ray raio = new(parent.gameObject.transform.position, direcao);
        float distancia = Random.Range(parent.limitesDaDistanciaDaCuspida[0], parent.limitesDaDistanciaDaCuspida[1]);

        return raio.GetPoint(distancia);
    }

    void End() {
        parent.aManager.TocarSomDoJogo(parent.aManager.somImpactoCuspida);
        parent.listaPoca[index].transform.position = new Vector3(transform.position.x, 0.5f, transform.position.z);
        parent.listaPoca[index].SetActive(true);
        gameObject.SetActive(false);
    }
}
