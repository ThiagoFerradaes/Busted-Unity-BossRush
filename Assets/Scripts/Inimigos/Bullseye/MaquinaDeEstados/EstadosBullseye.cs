using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EstadosBullseye
{
    public abstract void EntrarNoEstado(Bullseye inimigo);
    public abstract void UpdateDoEstado();
    //public abstract void PassivaDoBullseye(Bullseye inimigo);
}
