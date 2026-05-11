using UnityEngine;

public class Ejercicio20 : MonoBehaviour
{
    /*
    (1p) 2️0️ Generador de mapa simple
    Crear un while anidado que imprima una cuadrícula de 5 filas por 5 columnas usando símbolos en consola.
     */

    public int filas = 5;
    public int columnas = 5;

    void Start()
    {
        int i = 0;
        string textoDibujo = "";
        
        while (i < filas)
        {
            int j = 0;
            
            while (j < columnas)
            {
                if (i == 0 || i == filas - 1)
                {
                    textoDibujo += "- ";
                }
                else if (j == 0 || j == columnas - 1)
                {
                    textoDibujo += "| ";
                }
                else
                {
                    textoDibujo += "   ";
                }
                j++;
            }
            textoDibujo += "\n";

            i++;
        }

        print(textoDibujo);

    }
}
