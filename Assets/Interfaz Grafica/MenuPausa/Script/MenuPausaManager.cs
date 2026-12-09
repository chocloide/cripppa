using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu instance { get; private set; }
    public bool paused = false;

    public GameObject pauseCanvas;
    public static event Action<bool> OnPause;
    public static event Action OnMainMenu;

    public GameObject panelmenuPausa;
    public GameObject panelOpciones;
    public GameObject botonesMenu;

    private void Awake()
    {
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)){
            paused = !paused;
            pauseCanvas.SetActive(paused);
            OnPause?.Invoke(paused);
        }
    }


    public void Reanudar(){
        paused = !paused;
        pauseCanvas.SetActive(paused);
        OnPause?.Invoke(paused);
    }

    public void MenuPrincipal(){
        SceneManager.LoadScene("Menu Principal");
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
        SceneManager.LoadScene("Menu Principal");
    }

}
