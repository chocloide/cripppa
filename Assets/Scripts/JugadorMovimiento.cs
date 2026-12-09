using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JugadorMovimiento : MonoBehaviour
{
    DisparoControl[] cañon;
    float moveSpeed = 3;
    public float maxHp;
    public float naveHP = 5;
    bool moveUp;
    bool moveDown;
    bool moveLeft;
    bool moveRight;
    SpriteRenderer spriteRenderer;
    bool disparo;
    bool invencible;
    float invencibleTimer = 0;
    float invencibleTime = 2;

    AudioSource shot;

    void Start()
    {
        shot = GetComponent<AudioSource>();
        naveHP = maxHp;
        PauseMenu.OnPause += OnPause;
        cañon = transform.GetComponentsInChildren<DisparoControl>();
    }



    void OnPause(bool pause){
        enabled = !pause;
    }

    private void OnDestroy()
    {
        PauseMenu.OnPause -= OnPause;
        
    }

    private void Awake()
    {
        spriteRenderer = transform.Find("Sprite").GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        moveUp = Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W);
        moveDown = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
        moveLeft = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
        moveRight = Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);
        disparo = Input.GetKeyDown(KeyCode.Space);
        if (disparo)
        {
            disparo = false;
            foreach (DisparoControl cañon in cañon)
            {
                cañon.Disparo();
                shot.Play();
            }
                    
        }
        if (invencible)
        {
            if (invencibleTimer >= invencibleTime)
            {
                invencibleTimer = 0;
                invencible = false;
                spriteRenderer.enabled = true;
            }
            else
            {
                invencibleTimer +=Time.deltaTime;
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
        }
        if (naveHP <= 0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene("GameOver");
        }

    }


    private void FixedUpdate()
    {
        Vector2 pos = transform.position;
        float moveAmount = moveSpeed * Time.fixedDeltaTime;
        Vector2 move = Vector2.zero;

        if (moveUp)
        {
            move.y += moveAmount;
        }
        if (moveDown)
        {
            move.y -= moveAmount;
        }
        if (moveLeft)
        {
            move.x -= moveAmount;
        }
        if (moveRight)
        {
            move.x += moveAmount;
        }
        float moveMagnitud = Mathf.Sqrt(move.x * move.x + move.y * move.y);
        if (moveMagnitud > moveAmount)
        {
            float ratio = moveAmount / moveMagnitud;
            move *= ratio;
        }
        moveMagnitud = Mathf.Sqrt(move.x * move.x + move.y * move.y);



        pos += move;
        transform.position = pos;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        BalaControl Bala = collision.GetComponent<BalaControl>();
        if (Bala != null && Bala.isEnemy)
        {
            naveHP -= 1;
            Destroy(Bala.gameObject);
        }
        Destructible destructible = collision.GetComponent<Destructible>();
        if (destructible != null)
        {
            Destroy(gameObject);
            Destroy(destructible.gameObject);
        }
    }
}
