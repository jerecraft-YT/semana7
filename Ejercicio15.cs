using UnityEngine;
using System.Collections.Generic;

public class Ejercicio15 : MonoBehaviour
{
    /*
     (1p) 1️5️ Inventario numerado
    Recorrer una lista de inventario usando while y mostrar cada item junto a su posición.
     */

    List<string> inventario = new List<string>() {"mazo","bolsa","saco","espada","dinero"};    

    void Start()
    {
        int i = 0;

        while (i < inventario.Count)
        {
            print(inventario[i] + " esta en la posicion " + i);

            i++;
        }


    }
}
