using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EstadosBones {
    public abstract void EntrarNoEstado(Bones parent);
    public abstract void UpdateDoEstado();
}
