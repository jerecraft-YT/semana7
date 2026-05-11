using UnityEngine;

public class Ejercicio13 : MonoBehaviour
{
    /*
     (1p) 1️3️ Mostrar enemigos vivos
    Recorrer una lista de vidas de enemigos y mostrar únicamente los que tengan vida mayor a 0.
     */
    float[] vidasEnemigos = new float[5] { -10, 50, 1, -4, 20 };

    void Start()
    {
        int i = 0;

        while (i < vidasEnemigos.Length)
        {
            if (vidasEnemigos[i] > 0)
            {
                print("vida de enemigo con indice: " + i + " es mayor a 0 con un valor de: " + vidasEnemigos[i] );
            }

            i++;
        }

    }
}
