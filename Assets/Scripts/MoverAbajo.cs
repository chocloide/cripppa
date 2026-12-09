using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoverAbajo : MonoBehaviour
{

    public float velocity = 5;
    // Start is called before the first frame update
    void Start()
    {
        PauseMenu.OnPause += OnPause;
    }


    void OnPause(bool pause){
        velocity = 0;
        enabled = !pause;
    }

    private void OnDestroy()
    {
        PauseMenu.OnPause -= OnPause;
    }

    private void FixedUpdate()
    {
        Vector2 pos = transform.position;
        pos.y -= velocity * Time.fixedDeltaTime;
        if (pos.y <= -10)
        {
            Destroy(gameObject);
        }
        transform.position = pos;
    }
}
