using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneHabilidade : MonoBehaviour {
    [SerializeField] GameObject helices;
    [SerializeField] HabilidadesDescricao fonte;
    [HideInInspector] public bool sigaOJogador = true;
    [HideInInspector] public bool volteParaOJogador = false;
    float tempoPassadoEntreAsBombas;
    bool estouEmAtaque {
        get { return _estouEmAtaque; }
        set { _estouEmAtaque = value;  }
    }
    bool _estouEmAtaque;
    Coroutine corrotinaDeAtaque;

    private void Update() {
        helices.transform.Rotate(0, Time.deltaTime * fonte.rotacaoDasHelicesDoDrone, 0);
        Rotacionando();
        Movimentacao();

    }
    void Rotacionando() {
        Vector3 direcao = transform.position - fonte.controllerDoJogador.mouseDirection;
        float angulo = Mathf.Atan2(direcao.x, direcao.z) * Mathf.Rad2Deg - 180f;
        transform.rotation = Quaternion.Euler(0, angulo, 0);

    }
    void Movimentacao() {
        CooldownDasBombas();
        if (sigaOJogador && !volteParaOJogador) {
            transform.position = Vector3.MoveTowards(transform.position, fonte.posicoes[2].position,
                fonte.velocidadeDoDrone * Time.deltaTime);
        }
        else if (!sigaOJogador && volteParaOJogador && !estouEmAtaque) {
            float velocidadeDeVolta = (fonte.posicoes[2].position - transform.position).magnitude / fonte.tempoDeVolta;
            transform.position = Vector3.MoveTowards(transform.position, fonte.posicoes[2].position,
                velocidadeDeVolta * Time.deltaTime);
            if (Vector3.Distance(transform.position, fonte.posicoes[2].position) < 4f) {
                sigaOJogador = true;
                volteParaOJogador = false;
            }
        }
        else if (!sigaOJogador && !volteParaOJogador) {
            if (tempoPassadoEntreAsBombas == 0 && !estouEmAtaque) {
                Atacar();
            }
            else return;
        }
    }
    void Atacar() {
        estouEmAtaque = true;
        GameObject alvo = InimigoMaisProximoo();
        float tempoPraChegarNoInimigo = (alvo.transform.position - transform.position).magnitude / fonte.velocidadeProDroneChegarNoInimigo;
        transform.DOMove(new Vector3(alvo.transform.position.x, transform.position.y, alvo.transform.position.z),
            tempoPraChegarNoInimigo).SetEase(Ease.InSine).OnComplete(() =>
            {
                if (estouEmAtaque && gameObject != null) {
                   corrotinaDeAtaque = StartCoroutine("RitmoDeAtaque");
                }
                else return;
            });
    }
    IEnumerator RitmoDeAtaque() {
        if (estouEmAtaque) {
            tempoPassadoEntreAsBombas = fonte.cooldownEntreAsBombasDoDrone;
            if (fonte.listaBombaDrone[0] != null) {
                fonte.listaBombaDrone[0].transform.position = transform.position;
                fonte.listaBombaDrone[0].GetComponent<BombaDroneHabilidade>().numeroDaBomba = 0;
                fonte.listaBombaDrone[0].SetActive(true);
                LigarSomBomba();
            }
            else { }
            yield return new WaitForSeconds(fonte.tempoEntreCadaBombaDrone);
            if (fonte.listaBombaDrone[1] != null) {
                fonte.listaBombaDrone[1].transform.position = transform.position;
                fonte.listaBombaDrone[0].GetComponent<BombaDroneHabilidade>().numeroDaBomba = 1;
                fonte.listaBombaDrone[1].SetActive(true);
                LigarSomBomba();
            }
            else { }
            estouEmAtaque = false;
        }
    }
    void LigarSomBomba() {
        fonte.controllerDoJogador.audio.TocarSomDoJogo(fonte.controllerDoJogador.audio.somDeAlgoCaindo);
    }
    public void InterromperAtaqueDrone() {
        transform.DOKill();
        estouEmAtaque = false;
        if (corrotinaDeAtaque != null) {
            StopCoroutine(corrotinaDeAtaque);
        }
    }
    GameObject InimigoMaisProximoo() {
        float distanciaParaOInimigoMaisProximo = Mathf.Infinity;
        GameObject inimigoMaisProximo = null;
        GameObject[] listaDeInimigos = GameObject.FindGameObjectsWithTag("Inimigo");

        foreach (GameObject aux in listaDeInimigos) {
            float distancia = (aux.transform.position - fonte.transform.position).sqrMagnitude;
            if (distancia < distanciaParaOInimigoMaisProximo) {
                distanciaParaOInimigoMaisProximo = distancia;
                inimigoMaisProximo = aux;
            }
        }

        return inimigoMaisProximo;
    }
    void CooldownDasBombas() {
        tempoPassadoEntreAsBombas -= Time.deltaTime;
        if (tempoPassadoEntreAsBombas <= 0) {
            tempoPassadoEntreAsBombas = 0;
        }
    }
}
