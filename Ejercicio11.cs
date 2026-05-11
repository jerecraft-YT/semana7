using UnityEngine;

public class Ejercicio11 : MonoBehaviour
{
    /*(1p) 1️1️Mostrar puntajes
    Recorrer un array de puntajes usando while y mostrar cada valor.
    */

    float[] puntajes = new float[5] {10,50,100,200,300};

    void Start()
    {
        print("lista de puntajes");

        int i = 0;

        while(i < puntajes.Length)
        {
            print("indice actual: " + i + "puntaje: " +  puntajes[i]);
            i++;
        }
    }
}
