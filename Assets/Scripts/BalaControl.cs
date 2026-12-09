using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalaControl : MonoBehaviour
{

    public Vector2 direction = new Vector2(0, 1);
    public float speed = 2;
    public bool isEnemy = false;

    public Vector2 velocity;

    // Startis called before the first frame update


    void Start(){
        PauseMenu.OnPause += OnPause;
        if (isEnemy)
        {
            direction = new Vector2(direction.x, -Mathf.Abs(direction.y));
        }
        Destroy(gameObject, 5);
    }

    void OnPause(bool pause)
    {
        enabled = !pause;
    }

    private void OnDestroy(){
        PauseMenu.OnPause -= OnPause;
    }

    // Update is called once per frame
    void Update()
    {
        velocity = direction * speed;
    }

    private void FixedUpdate()
    {
        Vector2 pos = transform.position;
        pos += velocity * Time.fixedDeltaTime;
        transform.position = pos;
    }
}
