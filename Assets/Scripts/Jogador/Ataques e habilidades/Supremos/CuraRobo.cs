using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuraRobo : MonoBehaviour
{
    #region Variáveis
    [Header("Atributos do pulo da cura")]
    [SerializeField] float raioDoPulo;
    [SerializeField] float forcaDoPulo;
    [SerializeField] float duracaoDoPulo;
    [HideInInspector] public Transform parentPosition;
    Vector3 localDeQueda;
    SupremosDescricao fonte;
    #endregion

    #region Métodos
    private void OnEnable() {
        CancelInvoke();
        Pular();
        Invoke(nameof(End), 10);
        fonte = FindAnyObjectByType<SupremosDescricao>();
    }

    void End() {
        transform.DOKill();
        gameObject.SetActive(false);
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
    void Pular() {
        parentPosition = GameObject.FindAnyObjectByType<SupremoRobo>().transform;
        AcharLocal();
        Vector3 localDoPulo = new(localDeQueda.x, 2.26f, localDeQueda.z);
        transform.DOJump(localDoPulo, forcaDoPulo, 1, duracaoDoPulo);
    }

    void AcharLocal() {
        Vector3 posicaoDoJogador = GameObject.FindGameObjectWithTag("Player").transform.position;
        Vector3 direcao = posicaoDoJogador - parentPosition.position;
        Ray retaEntreORoboEOjogador = new(parentPosition.position, direcao);

        float distanciaDoRoboProJogador = (parentPosition.position - posicaoDoJogador).magnitude;

        // Se o jogador estiver mais perto do robo do que o raio maximo do pulo da cura + 
        // eu quero que a cura pule em cima dele, caso contrario que ela pule no raio máximo
        if (distanciaDoRoboProJogador >= raioDoPulo) { 
            localDeQueda = retaEntreORoboEOjogador.GetPoint(raioDoPulo);
        }
        else {
            localDeQueda = posicaoDoJogador;
        }
    }
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Player") && other.gameObject.layer != LayerMask.NameToLayer("Robo")) {
            other.GetComponent<Vida>().CurarVida(fonte.curaDoRobo);
            End();
        }
    }
    #endregion
}
