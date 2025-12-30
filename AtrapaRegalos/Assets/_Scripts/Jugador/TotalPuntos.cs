using UnityEngine;
using TMPro;

public class TotalPuntos : MonoBehaviour
{
    //Variables datos
    public int Puntos;
    public int Vida;

    //Variables de la UI
    [Header("UI Durante el juego")]
    public TMP_Text puntajeUI;
    public TMP_Text vidaUI;

    [Header("UI Game Over")]
    public GameObject GameOverText;
    public TMP_Text puntajeFinal;
    public TMP_Text Record;

    private void Start()
    {
        Time.timeScale = 1;
        if (GameOverText != null)
        {
            GameOverText.SetActive(false);
        }
        ActualizarHUD();
    }

    private void Update()
    {
        if (Vida <= 0)
        {
            Fin();
        }
    }

    //Funcion para dar puntos
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Valores pts = collision.GetComponent<Valores>();

        if (pts != null)
        {
            if (collision.CompareTag("Dulce"))
            {
                Puntos += pts.puntos;
                ActualizarHUD();
                Destroy(collision.gameObject);
            }
            else if (collision.CompareTag("Carbon"))
            {
                Puntos -= pts.puntos;
                Vida -= pts.Daño;
                ActualizarHUD();
                Destroy(collision.gameObject);
            }
            else if (collision.CompareTag("Regalo"))
            {
                Puntos += (pts.puntos * 2);
                Vida += pts.Vida;
                ActualizarHUD();
                Destroy(collision.gameObject);
            }
        }
        
    }

    //Actualizar constantemente el record
    void ActualizarHUD()
    {
        if (puntajeUI != null)
            puntajeUI.text = "Puntos: " + Puntos.ToString();

        if (vidaUI != null)
            vidaUI.text = "Vida: " + Vida.ToString();
    }
    //Fin del juego 
    void Fin()
    {
        //Detener el juego
        Time.timeScale = 0f;

        //Logica de Guardado
        int recordActual = PlayerPrefs.GetInt("HighScore", 0);

        if (Puntos > recordActual)
        {
            recordActual = Puntos;
            PlayerPrefs.SetInt("HighScore", recordActual);
            PlayerPrefs.Save();
        }

        if (puntajeFinal != null)
            puntajeFinal.text = "Puntuación: " + Puntos.ToString();

        if (Record != null)
            Record.text = "Récord: " + recordActual.ToString(); 
        if (GameOverText != null)
        {
            GameOverText.SetActive(true);   
        }
    }


}
