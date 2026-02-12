using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuMapeamentoDeTeclas : MonoBehaviour
{
    #region Variáveis
    [SerializeField] InputActionReference move, dash, tiro, habilidadeUm, HabilidadeDois, supremo;
    #endregion

    #region Métodos
    public void OnEnable() {
        DisableInputs();
    }

    public void OnDisable() {
        EnableInputs();
    }

    public void DisableInputs() {
        move.action.Disable();
        dash.action.Disable();
        tiro.action.Disable();
        habilidadeUm.action.Disable();
        HabilidadeDois.action.Disable();
        supremo.action.Disable();
    }

    public void EnableInputs() {
        move.action.Enable();
        dash.action.Enable();
        tiro.action.Enable();
        habilidadeUm.action.Enable();
        HabilidadeDois.action.Enable();
        supremo.action.Enable();
    }
    #endregion
}
