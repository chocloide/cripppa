using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisparoControl : MonoBehaviour
{

    public BalaControl bala;
    public bool autoShoot = false;
    public float shootInterval = 0.8f;
    public float shootDelay = 0.1f;
    public float shootTimer = 0f;
    public float delayTimer = 0f;
    // Start is called before the first frame update
    void Start()
    {
        PauseMenu.OnPause += OnPause;
    }


    void OnPause(bool pause)
    {
        enabled = !pause;
    }

    private void OnDestroy()
    {
        PauseMenu.OnPause -= OnPause;
    }

    // Update is called once per frame
    void Update()
    {
        if (!autoShoot) return;

        shootTimer += Time.deltaTime;

        if (shootTimer >= shootInterval)
        {
            Disparo();
            shootTimer = 0f; 
        }
    }

    public void Disparo()
    {
        GameObject go = Instantiate(bala.gameObject, transform.position, Quaternion.identity);
    }
}
