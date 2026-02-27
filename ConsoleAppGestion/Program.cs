using ConsoleAppGestion.Modules;

namespace ConsoleAppGestion
{
    internal class Program
    {
        static void Main(string[] args) {

          var StudentsModule = new StudentsModule();
          var ClientsModule = new ClientsModule();

          var TasksModule = new TasksModule();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("   SISTEMA: LISTAS, COLAS Y PILAS");
                Console.WriteLine("====================================");
                Console.WriteLine("1) Estudiantes (Lista)");
                Console.WriteLine("2) Clientes (Cola FIFO)");
                Console.WriteLine("3) Tareas (Pila LIFO)");
                Console.WriteLine("0) Salir");
                Console.Write("Selecciona una opción: ");

                var option = Console.ReadLine() ?? "";

                switch (option)
                {
                    case "1":
                        StudentsModule.Run();
                        break;

                    case "2":
                        ClientsModule.Run();

                        break;

                    case "3":
                        TasksModule.Run();
                        break;

                    case "0":
                        Console.WriteLine("... saliendo....");
                        return; 
                    default:
                        Console.WriteLine("Opción inválida. Presiona ENTER para continuar...");
                        Console.ReadLine();
                        break;

                }
            }   



        }
    }
}
    