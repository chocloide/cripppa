using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    public int vidaMaxima;
    int vida = 0;

    bool PuedeDestruirse = false;

    // Start is called before the first frame update
    void Start()
    {
        vida = vidaMaxima;   
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y > 4.36)
        {
            PuedeDestruirse = true;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!PuedeDestruirse || (collision.tag == tag)){
            return;
        }

        BalaControl Bala = collision.GetComponent<BalaControl>();
        if (Bala != null && !Bala.isEnemy){
            Destroy(Bala.gameObject);
            vida--;
        }

        if (vida == 0)
        {
            Destroy(gameObject);
            
        }

    }
}
