using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject panelmenuPausa;
    public GameObject panelOpciones;
    public GameObject botonesMenu;
    private bool juegoPausado = false;
    // Start is called before the first frame update
    void Start()
    {
        panelmenuPausa.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }

        }
    }
    public void Pausar()
    {
        panelmenuPausa.SetActive(true);
        Time.timeScale = 0f; //congela el juego
        juegoPausado = true;
    }

    public void Reanudar()
    {
        panelmenuPausa.SetActive(false);
        Time.timeScale = 1f; // reannuda el juegp
    }

    public void AlternarOpciones()
    {
        if (panelOpciones != null)
        {
            bool activarOpciones = !panelOpciones.activeSelf;
            panelOpciones.SetActive(activarOpciones);

            if (botonesMenu != null)
            {
                botonesMenu.SetActive(!activarOpciones); // saca los botones principales si se abre opciones
            }
        }
    }
    public void IrAlMenu()
    {
        Time.timeScale = 1f; //primero reanuda el juego
        SceneManager.LoadScene("Menu Principal");
    }
}

