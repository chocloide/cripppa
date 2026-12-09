using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FondoInfinito : MonoBehaviour
{
    public float velocidad;

    public float altoSprite; 

    private Vector3 posicionInicial;



    void Start()
    {
        PauseMenu.OnPause += OnPause;
        posicionInicial = transform.position;
    }


    void OnPause(bool pause)
    {
        enabled = !pause;
    }

    void Update()
    {
        transform.Translate(Vector3.down * velocidad * Time.deltaTime);

        if (transform.position.y <= posicionInicial.y - altoSprite)
        {
            transform.position = new Vector3(posicionInicial.x, posicionInicial.y + altoSprite, posicionInicial.z);
        }
    }
}