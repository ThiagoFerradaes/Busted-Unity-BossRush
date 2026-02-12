using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EspetoBones : MonoBehaviour
{
    [HideInInspector] public Bones parent;
    [SerializeField] GameObject espetoDois;
    [SerializeField] GameObject espetoTres;

    private void Start() {
        espetoDois.GetComponent<DanoHabilidadesBones>().parent = parent;
        espetoDois.GetComponent<DanoHabilidadesBones>().dano = parent.danoDeCadaEspeto;

        espetoTres.GetComponent<DanoHabilidadesBones>().parent = parent;
        espetoTres.GetComponent<DanoHabilidadesBones>().dano = parent.danoDeCadaEspeto;
    }
    private void OnEnable() {
        StartCoroutine(CorrotinaEspetos());
    }

    IEnumerator CorrotinaEspetos() {
        yield return new WaitForSeconds(parent.tempoEntreOEspetoPrincipalEOsEspetosSecundarios);
        espetoDois.SetActive(true);
        parent.aManager.TocarSomDoJogo(parent.aManager.somEspeto);
        yield return new WaitForSeconds(parent.tempoEntreOEspetoPrincipalEOsEspetosSecundarios);
        espetoTres.SetActive(true);
        parent.aManager.TocarSomDoJogo(parent.aManager.somEspeto);
        yield return new WaitForSeconds(parent.tempoEntreOEspetoPrincipalEOsEspetosSecundarios);
        End();
    }

    void End() {
        espetoDois.SetActive(false);
        espetoTres.SetActive(false);
        gameObject.SetActive(false);
    }
}
