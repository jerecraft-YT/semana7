using System.Collections.Generic;
using UnityEngine;

public class gameManager : MonoBehaviour
{
    int count = 10;
    bool isValid = false;
    List<string> nombres = new List<string> {"A","B","C","D","E" };
    string[] letras = new string[] { "A", "B", "C", "D", "E" };


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        while (count > 0)
        {
            print("cuenta regresiva:");
            count--;
        }

        while (isValid == false)
        {
            print("es valido");
            isValid = true;
        }

        int i = 0;

        while (i < nombres.Count)
        {
            print("indice " + i + "valor " +  nombres[i]);
            i++;
        }

        int u = 0;
        while (u < letras.Length)
        {
            print("indice " +  u + "valor " +  letras[u]);
            u++;
        }
    }
}
