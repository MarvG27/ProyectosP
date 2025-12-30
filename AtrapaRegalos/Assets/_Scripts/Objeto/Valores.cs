using UnityEngine;

public class Valores : MonoBehaviour
{
    public int puntos;
    public int Daño;
    public int Vida;

    private void Start()
    {
        Destroy(gameObject, 10f);
    }

}
