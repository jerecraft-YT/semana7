using UnityEngine;

public class Ejercicio17 : MonoBehaviour
{

    /*
     (1p) 1️7️ Habitaciones de mazmorra
    Crear un do while anidado donde el jugador recorra habitaciones y dentro de cada habitación derrote enemigos.
     */

    int numeroHabitaciones = 4;
    int maximoEnemigos = 3;

    void Start()
    {
        int i = 0;

        do
        {
            i++;

            print("entraste a la habitacion: " + i);

            int enemigosDerrotar = Random.Range(1, maximoEnemigos);

            do 
            {
                print("derrotaste a un enemigo en la habitacion " + i);
                enemigosDerrotar--;
            }
            while (enemigosDerrotar > 0);

            print("derrotaste a todos los enemigos de la habitacion " + i);

        }while (i < numeroHabitaciones);
    }
}
