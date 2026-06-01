/*Almacenar 10 registros de estudiantes: nombre, carreara y promedio*/

using System;

Estudiante[] estudiante = new Estudiante[10];

int menu()
{
    Console.WriteLine("1. Agregar");
    Console.WriteLine("2. Mostrar");
    Console.WriteLine("3. Salir");
    try
    {
        for (int i = 0; i == 1; i++)
        {
            Console.WriteLine("Digita la opcion: ");
            int opcion = int.Parse(Console.ReadLine()!);
            return opcion;

        }
    }
    catch(Exception ex)
    {
        Console.WriteLine($"Ocurrio este error: {ex}");
        i--;
    }
    
    
}
void pedirDatos()
{
    for (int i = 0; i < 10; i++)
    {
        Console.Write("Nombre: ");
        estudiante[i].nombre = Console.ReadLine()!;
        Console.Write("Carrera: ");
        estudiante[i].carrera = Console.ReadLine()!;
        Console.Write("Promedio: ");
        estudiante[i].promedio = double.Parse(Console.ReadLine()!);
    }
}

void mostrarDatos()
{
    for(int i = 0; i <10; i++)
    {
        Console.WriteLine($"{estudiante[i].nombre} | {estudiante[i].carrera} | {estudiante[i].promedio}");
    }
}

void main()
{
    int op;
    do
    {
        op = menu();

        switch (op)
        {
            case 1:
                pedirDatos();
                break;
            case 2:
                if (estudiante[0].nombre == null)
                {
                    Console.WriteLine("No hay datos");
                }
                else
                    mostrarDatos();
                break;
            case 3:
                Console.WriteLine("Saliendo...");
                break;

            default:
                Console.WriteLine("Opcion no valida");
                break;

        }
    } while (op != 3 );
}

main();
struct Estudiante
{
    public string nombre;
    public string carrera;
    public double promedio;
}


