using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Menus : MonoBehaviour
{

    public TMP_Text recordMenu;

    private void Start()
    {
        int record = PlayerPrefs.GetInt("HighScore", 0);

        if (recordMenu != null)
        {
            recordMenu.text = "Mejor Puntaje: " + record.ToString();
        }
    }
    //Configuracion para Jugar
    public void Jugar()
    {
        SceneManager.LoadScene(1);
    }

    //Configuracion para Salir
    public void Salir()
    {
        Application.Quit();

        Debug.Log("Saliste del Juego....");
    }

    public void VolverMenu()
    {
        SceneManager.LoadScene(0);
    }
}
