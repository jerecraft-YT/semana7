using UnityEngine;

public class Ejercicio19 : MonoBehaviour
{
    /*
     (1p) 1️9️ Sistema de combate por turnos
    Crear un while donde dos personajes se ataquen mutuamente hasta que uno llegue a 0 de vida.
     */

    int dañoAtaque = 2;
    int[] vidaPersonajes = new int[] {10,11};

    void Start()
    {
        
        while (true)
        {
            vidaPersonajes[0] -= dañoAtaque;
            if (vidaPersonajes[0]  <= 0)
            {
                print("gano el jugador 2");
                break;
            }

            vidaPersonajes[1] -= dañoAtaque;
            if (vidaPersonajes[1] <= 0)
            {
                print("gano el jugador 1");
                break;
            }
        }

    }
}
