//Almacenar 10 registros de estudiantes: nombre, carrera y promedio.
Estudiante[] estudiante = new Estudiante[10];
    
int menu()
{
    Console.WriteLine("1. Agregar");
    Console.WriteLine("2. Mostrar");
    Console.WriteLine("3. Guardar");
    Console.WriteLine("4. Salir");
    return int.Parse(Console.ReadLine()!);
}
void pedirDatos()
{
    for (int i = 0; i < 10; i++)
    {
        Console.Write("Nombre: ");
        estudiante[i].nombre = Console.ReadLine()!;
        Console.Write(" Carrera: ");
        estudiante[i].carrera = Console.ReadLine()!;
        Console.Write("Promedio: ");
        estudiante[i].promedio = double.Parse(Console.ReadLine()!);
        bool promedioValido = false;
        while (!promedioValido)
        {
            try
            {
                Console.Write("Promedio: ");
                estudiante[i].promedio = double.Parse(Console.ReadLine()!);
                promedioValido = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Error. Ingresa un numero correcto :C");
            }
        }
    }
}

void mostrarDatos()
{
    for (int i =0; i < 10; i++)
    {
        Console.WriteLine($"{estudiante[i].nombre}| {estudiante[i].carrera}| {estudiante[i].promedio}");

    }
}

void guardarArchivo()
{
    StreamWriter archivo = new StreamWriter("registro.txt");
    for (int i = 0; i < 10; i++)
    {
        archivo.WriteLine(estudiante[i].nombre + ";" + estudiante[i].carrera + ";" + estudiante[i].promedio);
    }
    archivo.Close();
    Console.WriteLine("Registro guardado.");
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
                break;
            case 3:
                guardarArchivo();
                break;
            case 4:
                Console.WriteLine("Adios....");
                break;
            default:
                Console.WriteLine("Opcion invalida");
                break;
        }
    } while (op != 3);
}
main();
struct Estudiante
{
    public string nombre;
    public string carrera;
    public double promedio;

}
