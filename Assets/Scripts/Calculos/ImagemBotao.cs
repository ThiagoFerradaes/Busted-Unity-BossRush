using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImagemBotao : MonoBehaviour
{
    [SerializeField] float alpha = 0.5f;
    Image image;
    void Update() {
        image = GetComponent<Image>();
        image.alphaHitTestMinimumThreshold = alpha;
    }
}

