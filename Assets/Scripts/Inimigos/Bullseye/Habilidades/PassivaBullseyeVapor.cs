using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassivaBullseyeVapor : MonoBehaviour
{
    Bullseye parent;
    private void OnEnable() {
        parent = FindAnyObjectByType<Bullseye>();
    }
    void Update()
    {
        transform.SetLocalPositionAndRotation(parent.transform.position, parent.transform.rotation);
    }
}
