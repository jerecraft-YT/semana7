using UnityEngine;

public class Ejercicio12 : MonoBehaviour
{
    /*
     (1p) 1️2️Calcular daño total
       Recorrer un array de daños y sumar el daño total recibido.
     */

    float[] daños = new float[5] { 10, 30, 20, 60, 12 };

    void Start()
    {

        int i = 0;
        float dañoTotal = 0;

        while (i < daños.Length)
        {
            dañoTotal += daños[i] ;
            i++;
        }

        print("el daño total recibido es: " + dañoTotal);

        
    }
}
