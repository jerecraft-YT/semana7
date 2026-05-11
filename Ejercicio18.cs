using UnityEngine;

public class Ejercicio18 : MonoBehaviour
{
    /*
    (1p) 1️8️ Menú de tienda
    Crear un do while con un segundo do while interno para navegar entre categorías de una tienda.
    */

    string[] categorias = new string[3] { "pociones", "armas", "armaduras" };
    string[][] cosasTienda = new string[3][] { new string[2] { "pocionGrande", "pocionPequeña" }, new string[2] { "Espada", "Hacha" }, new string[2] { "Casco", "Pechera"}};

    void Start()
    {
        int i = 0;

        do
        {
            print("estas viendo la categoria: " + categorias[i]);

            int j = 0;

            do
            {
                print(cosasTienda[i][j]);

                j++;
            }while (j < cosasTienda[i].Length);

            i++;

        }
        while (i < categorias.Length);


    }
}
