using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSine : MonoBehaviour
{

    Animation intro;
    bool introStarted = false;

    public float spawnTime;

    float sinCenterX;
    float sinCenterY;
    public float amplitude = 2;
    public float frequency = 2;
    bool inverted = false;
    JugadorMovimiento jugador;
    // Start is called before the first frame update
    void Start(){
        jugador = GameObject.Find("Avion").GetComponent<JugadorMovimiento>();
        intro = GetComponent<Animation>();
        PauseMenu.OnPause += OnPause;
        sinCenterY = Random.Range(-5, 5);
        if (Random.Range(0, 1) == 1) inverted = true;
        sinCenterX = jugador.transform.position.x + Random.Range(-2,2);
        Invoke("Intro", spawnTime);

    }

    void Intro()
    {
        intro.Play();
        introStarted = true;

    }

    void OnPause(bool pause){
        enabled = !pause;
    }

    private void OnDestroy()
    {
        PauseMenu.OnPause -= OnPause;
    }

    private void FixedUpdate()
    {
        if (!introStarted) return;
        sinCenterX = jugador.transform.position.x;
        Vector2 pos = transform.position;

        float sin_x = Mathf.Sin(Time.time);
        float sin_y = Mathf.Sin(Time.time) / 4;
        if (inverted)
        {
            sin_x *= -1;
            sin_y *= -1;
        }
        pos.x = Mathf.Lerp(pos.x, sinCenterX + sin_x, 0.05f);
        pos.y = Mathf.Lerp(pos.y, pos.y + sin_y * 0.5f, 0.1f);


        transform.position = pos;
    }
}
