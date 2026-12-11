Console.OutputEncoding = System.Text.Encoding.UTF8;

var tareas = new List<Tarea>();
bool salir = false;

while (!salir)
{
    Console.WriteLine();
    Console.WriteLine("===== GESTOR DE TAREAS =====");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Elija una opción: ");
    string? opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            AgregarTarea(tareas);
            break;
        case "2":
            Console.WriteLine("Opción en desarrollo.");
            break;
        case "3":
            Console.WriteLine("Opción en desarrollo.");
            break;
        case "4":
            EliminarTarea(tareas);
            break;
        case "5":
            salir = true;
            Console.WriteLine("Hasta luego.");
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}

// Opción 1: pide los datos de una tarea y la agrega a la lista
void AgregarTarea(List<Tarea> lista)
{
    Console.Write("Nombre de la tarea: ");
    string nombre = (Console.ReadLine() ?? "").Trim();
    while (nombre == "")
    {
        Console.Write("El nombre no puede estar vacío. Nombre de la tarea: ");
        nombre = (Console.ReadLine() ?? "").Trim();
    }

    Console.Write("Prioridad (1 = alta, 2 = media, 3 = baja): ");
    int prioridad;
    while (!int.TryParse(Console.ReadLine(), out prioridad) || prioridad < 1 || prioridad > 3)
    {
        Console.Write("Prioridad no válida. Escriba 1, 2 o 3: ");
    }

    lista.Add(new Tarea { Nombre = nombre, Prioridad = prioridad });
    Console.WriteLine($"Tarea \"{nombre}\" agregada con prioridad {prioridad}. Total de tareas: {lista.Count}.");
}

// Opción 4: pide el número de una tarea y la elimina
void EliminarTarea(List<Tarea> lista)
{
    if (lista.Count == 0)
    {
        Console.WriteLine("No hay tareas para eliminar.");
        return;
    }

    var ordenadas = lista.OrderBy(t => t.Prioridad).ToList();
    Console.Write($"Número de la tarea a eliminar (1 a {ordenadas.Count}): ");
    int numero;
    while (!int.TryParse(Console.ReadLine(), out numero) || numero < 1 || numero > ordenadas.Count)
    {
        Console.Write($"Número no válido. Escriba un número del 1 al {ordenadas.Count}: ");
    }

    Tarea tarea = ordenadas[numero - 1];
    Console.Write($"¿Seguro que desea eliminar \"{tarea.Nombre}\"? (s/n): ");
    string respuesta = (Console.ReadLine() ?? "").Trim().ToLower();
    if (respuesta == "s")
    {
        lista.Remove(tarea);
        Console.WriteLine($"Tarea \"{tarea.Nombre}\" eliminada. Quedan {lista.Count} tareas.");
    }
    else
    {
        Console.WriteLine("No se eliminó ninguna tarea.");
    }
}

class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}
