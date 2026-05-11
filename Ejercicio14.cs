using UnityEngine;
using System.Collections.Generic;

public class Ejercicio14 : MonoBehaviour
{
    /*
     (1p) 1️⃣4️⃣ Buscar item raro
    Recorrer una lista de objetos hasta encontrar un item llamado “Espada Legendaria”.
     */

    List<string> objetos = new List<string>() {"bomba","trifuerza", "Espada Legendaria", "aquac" };

    void Start()
    {
        int i = 0;

        while(i < objetos.Count)
        {
            if (objetos[i] == "Espada Legendaria")
            {
                print("se encontro la Espada Legendaria en el indice: " + i);
                break;
            }

            i++;
        }


    }
}
