using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SupremoRobo : MonoBehaviour {

    #region Variáveis

    [Header("Relacionado ao ataque")]
    [SerializeField] GameObject balaPreFab;
    [SerializeField] Transform spawDoTiro;
    int tamanhoDoPooling = 15;

    [Header("Relacionado a cura")]
    [SerializeField] GameObject curaPreFab;
    [SerializeField] Transform spawnDaCura;

    List<GameObject> listaPooling = new List<GameObject>();
    List<GameObject> listaCura = new List<GameObject>();
    SupremosDescricao fonte;
    float cooldownDosTiros;
    float cooldownDasCuras;
    #endregion

    #region Métodos
    void OnEnable() {
        fonte = FindAnyObjectByType<SupremosDescricao>();
        Spawnar();
        GerarListasDosPoolings();
    }
    void Update() {

        ResolvendoCooldown();

        LiberarPacoteDeCura();

        Rotacionando();

        AtirarNoAlvo();

    }
    void Rotacionando() {

        GameObject alvo = InimigoMaisProximoo();
        Vector3 posicaoDoInimigo = alvo.transform.position - transform.position;
        float anguloDoAlvo = Mathf.Atan2(posicaoDoInimigo.z, posicaoDoInimigo.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, -anguloDoAlvo, 0);
    }
    GameObject InimigoMaisProximoo() {
        float distanciaParaOInimigoMaisProximo = Mathf.Infinity;
        GameObject inimigoMaisProximo = null;
        GameObject[] listaDeInimigos = GameObject.FindGameObjectsWithTag("Inimigo");

        foreach (GameObject aux in listaDeInimigos) {
            float distancia = (aux.transform.position - this.transform.position).sqrMagnitude;
            if (distancia < distanciaParaOInimigoMaisProximo) {
                distanciaParaOInimigoMaisProximo = distancia;
                inimigoMaisProximo = aux;
            }
        }

        return inimigoMaisProximo;
    }
    void AtirarNoAlvo() {
        if (cooldownDosTiros == 0) {
            cooldownDosTiros = fonte.tempoEntreOsTirosDoRobo;
            GameObject aux = ObjetoPooling();
            if (aux != null) {
                aux.transform.position = spawDoTiro.position;
                aux.transform.rotation = spawDoTiro.rotation;
                fonte.controlerDoJogador.audio.TocarSomDoJogo(fonte.controlerDoJogador.audio.somTiroRobo);
                aux.SetActive(true);
            }
        }
    }
    void LiberarPacoteDeCura() {
        if (cooldownDasCuras == 0) {
            cooldownDasCuras = fonte.tempoEntreOsPacotesDeCura;
            GameObject aux = ObjetoCura();
            if (aux != null) {
                aux.transform.position = spawnDaCura.position;
                aux.SetActive(true);
            };
        }
    }
    void ResolvendoCooldown() {
        if (cooldownDosTiros > 0) {
            cooldownDosTiros -= Time.deltaTime;
        }
        else {
            cooldownDosTiros = 0;
        }

        if (cooldownDasCuras > 0) {
            cooldownDasCuras -= Time.deltaTime;
        }
        else {
            cooldownDasCuras = 0;
        }
    }
    GameObject ObjetoPooling() {
        for (int i = 0; i < listaPooling.Count; i++) {
            if (!listaPooling[i].activeInHierarchy) {
                return listaPooling[i];
            }
        }
        return null;
    }
    GameObject ObjetoCura() {
        for (int i = 0; i < listaCura.Count; i++) {
            if (!listaCura[i].activeInHierarchy) {
                return listaCura[i];
            }
        }
        return null;
    }
    void GerarListasDosPoolings() {
        listaPooling.Clear();
        for (int i = 0; i < tamanhoDoPooling; i++) { // gerando o pooling do tiro
            GameObject aux = Instantiate(balaPreFab);
            aux.SetActive(false);
            listaPooling.Add(aux);
        }
        listaCura.Clear();
        for (int i = 0; i < 3; i++) { // gerando o pooling da cura
            GameObject auxCura = Instantiate(curaPreFab);
            auxCura.SetActive(false);
            listaCura.Add(auxCura);
        }
    }
    public void Spawnar() {
        transform.localScale = new Vector3(2, 2, 2);
        cooldownDasCuras = fonte.tempoEntreOsPacotesDeCura;
        cooldownDosTiros = fonte.tempoEntreOsTirosDoRobo;
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
    #endregion
}
