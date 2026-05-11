using UnityEngine;

public class Ejercicio16 : MonoBehaviour
{
    /*
    (1p) 1️6️ Oleadas de enemigos
    Crear un while anidado donde cada ronda genere 3 enemigos antes de pasar a la siguiente ronda.
     */

    int rondas = 4;
    int enemigosPorRonda = 3;

    void Start()
    {
        int i = 1;

        while (i <= rondas)
        {
            int j = 1;

            while(j <= enemigosPorRonda)
            {
                print("ronda: " + i + " enemigo numero: " + j );
                j++;
            }

            print("pasando a ronda siguiente....");

            i++;
        }
    }
}
