using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipalManager : MonoBehaviour
{
    [SerializeField] SceneLoader loader;
    public GameObject pantallaIntegrantes;
    public GameObject textoCreditos;
    public GameObject panelOpciones;
    public GameObject botonOpciones;

    // mostrar yocultar los créditos
    public void AlternarCreditos()
    {
        if (pantallaIntegrantes != null)
        {
            // Vemos si va a estar activo o no
            bool activarIntegrantes = !pantallaIntegrantes.activeSelf;

            // Prendemos/apagamos los integrantes
            pantallaIntegrantes.SetActive(activarIntegrantes);

            // Si los integrantes se prenden, apagamos el texto "CREDITOS" (y viceversa)
            if (textoCreditos != null)
            {
                textoCreditos.SetActive(!activarIntegrantes);
            }
        }
    }

    public void AlternarOpciones()
    {
        if (panelOpciones != null)
        {
            bool activar = !panelOpciones.activeSelf;
            panelOpciones.SetActive(activar);

        if (botonOpciones != null)
        {
            botonOpciones.SetActive(!activar);
        }
      }
    }

    // boton de jugar
    public void JugarJuego()
    {
        loader.LoadTransition("LevelCinematica 1");
        // Reemplazar por el nombre  de la escena principal del juego
        //SceneManager.LoadScene("levelTutorial");
    }

    // boton de  SALIR
    public void SalirJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
