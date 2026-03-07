using System;
using System.Collections.Generic;

class Program
{
    // listas para guardar las reservas
    static List<string> emberA = new List<string>();
    static List<string> emberB = new List<string>();

    static List<string> zaoA = new List<string>();
    static List<string> zaoB = new List<string>();

    static List<string> grappaA = new List<string>();
    static List<string> grappaB = new List<string>();

    static List<string> larimarA = new List<string>();
    static List<string> larimarB = new List<string>();

    static void Main()
    {
        int opcion = 0;

        while (opcion != 5)
        {
            Console.WriteLine("\n===== SISTEMA DE RESERVAS SENATOR =====");
            Console.WriteLine("1. Hacer una reservación");
            Console.WriteLine("2. Eliminar una reserva");
            Console.WriteLine("3. Ver disponibilidad");
            Console.WriteLine("4. Ver listado de reservas");
            Console.WriteLine("5. Salir");

            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1) HacerReserva();
            else if (opcion == 2) EliminarReserva();
            else if (opcion == 3) VerDisponibilidad();
            else if (opcion == 4) ImprimirListado();
        }
    }

    static void HacerReserva()
    {
        Console.Write("Nombre del cliente: ");
        string nombre = Console.ReadLine().Trim();

        Console.Write("Cantidad de personas: ");
        int personas = int.Parse(Console.ReadLine());

        Console.WriteLine("Seleccione restaurante:");
        Console.WriteLine("1 - Ember (Carnes)");
        Console.WriteLine("2 - Zao (Japonés)");
        Console.WriteLine("3 - Grappa (Italiano)");
        Console.WriteLine("4 - Larimar (Mariscos)");

        int rest = int.Parse(Console.ReadLine());

        Console.WriteLine("Seleccione turno:");
        Console.WriteLine("1 - 6PM a 8PM");
        Console.WriteLine("2 - 8PM a 10PM");

        int turno = int.Parse(Console.ReadLine());

        List<string> lista = ObtenerLista(rest, turno);
        int capacidad = ObtenerCapacidad(rest);

        if (lista.Count < capacidad)
        {
            lista.Add(nombre + " - " + personas + " personas");
            Console.WriteLine("Reserva guardada correctamente.");
        }
        else
        {
            Console.WriteLine("Lo siento, ese restaurante ya está lleno en ese horario.");
        }
    }

    static void EliminarReserva()
    {
        Console.Write("Nombre del cliente a eliminar: ");
        string nombre = Console.ReadLine().Trim();

        foreach (var lista in TodasLasListas())
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Contains(nombre))
                {
                    lista.RemoveAt(i);
                    Console.WriteLine("Reserva eliminada.");
                    return;
                }
            }
        }

        Console.WriteLine("No se encontró la reserva.");
    }

    static void VerDisponibilidad()
    {
        Console.WriteLine("\nTurno 6PM - 8PM");
        Console.WriteLine("Ember: " + (3 - emberA.Count) + " grupos libres");
        Console.WriteLine("Zao: " + (4 - zaoA.Count) + " grupos libres");
        Console.WriteLine("Grappa: " + (2 - grappaA.Count) + " grupos libres");
        Console.WriteLine("Larimar: " + (3 - larimarA.Count) + " grupos libres");

        Console.WriteLine("\nTurno 8PM - 10PM");
        Console.WriteLine("Ember: " + (3 - emberB.Count) + " grupos libres");
        Console.WriteLine("Zao: " + (4 - zaoB.Count) + " grupos libres");
        Console.WriteLine("Grappa: " + (2 - grappaB.Count) + " grupos libres");
        Console.WriteLine("Larimar: " + (3 - larimarB.Count) + " grupos libres");
    }

    static void ImprimirListado()
    {
        Console.WriteLine("Seleccione restaurante:");
        Console.WriteLine("1 Ember");
        Console.WriteLine("2 Zao");
        Console.WriteLine("3 Grappa");
        Console.WriteLine("4 Larimar");

        int rest = int.Parse(Console.ReadLine());

        Console.WriteLine("Seleccione turno:");
        Console.WriteLine("1 Turno A");
        Console.WriteLine("2 Turno B");

        int turno = int.Parse(Console.ReadLine());

        List<string> lista = ObtenerLista(rest, turno);

        Console.WriteLine("\n--- LISTADO ---");

        if (lista.Count == 0)
        {
            Console.WriteLine("No hay reservas.");
        }
        else
        {
            foreach (string r in lista)
            {
                Console.WriteLine(r);
            }
        }
    }

    static List<string> ObtenerLista(int rest, int turno)
    {
        if (rest == 1 && turno == 1) return emberA;
        if (rest == 1 && turno == 2) return emberB;

        if (rest == 2 && turno == 1) return zaoA;
        if (rest == 2 && turno == 2) return zaoB;

        if (rest == 3 && turno == 1) return grappaA;
        if (rest == 3 && turno == 2) return grappaB;

        if (rest == 4 && turno == 1) return larimarA;
        if (rest == 4 && turno == 2) return larimarB;

        return new List<string>();
    }

    static int ObtenerCapacidad(int rest)
    {
        if (rest == 1) return 3;
        if (rest == 2) return 4;
        if (rest == 3) return 2;
        if (rest == 4) return 3;

        return 0;
    }

    static List<List<string>> TodasLasListas()
    {
        return new List<List<string>> {
            emberA, emberB,
            zaoA, zaoB,
            grappaA, grappaB,
            larimarA, larimarB
        };
    }
}