using UnityEngine;

public class Control : MonoBehaviour
{
    [SerializeField] private float velocidad;

    void Update()
    {
        Movimiento();
    }

    void Movimiento()
    {
        // Reiniciamos el movimiento a 0 cada frame
        Vector2 xInput = Vector2.zero;

        // --- 1. CONTROLES DE PC (Teclado) ---
        // El símbolo "||" significa "O". (Si presiona A "O" la Flecha Izquierda)
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            xInput.x = -1;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            xInput.x = 1;
        }

        // --- 2. CONTROLES DE CELULAR (Táctil) ---
        // Verificamos si hay al menos un dedo tocando la pantalla
        if (Input.touchCount > 0)
        {
            // Obtenemos el primer toque (el primer dedo)
            Touch toque = Input.GetTouch(0);

            // Screen.width es el ancho total de la pantalla.
            // Screen.width / 2 es la mitad exacta.

            if (toque.position.x < Screen.width / 2)
            {
                // Si el toque está en la mitad IZQUIERDA
                xInput.x = -1;
            }
            else
            {
                // Si el toque está en la mitad DERECHA
                xInput.x = 1;
            }
        }

        // Finalmente, movemos al personaje
        Mover(xInput);
    }

    void Mover(Vector3 direccion)
    {
        // Tu lógica original de movimiento
        transform.position += direccion.normalized * velocidad * Time.deltaTime;
    }
}