using ConsoleAppGestion.Models;

namespace ConsoleAppGestion.Modules
{
    internal class TasksModule
    {
        private readonly Stack<TaskItem> _stack = new();

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MÓDULO: TAREAS (PILA LIFO) ===");
                Console.WriteLine("1) Agregar tarea");
                Console.WriteLine("2) Completar tarea (pop)");
                Console.WriteLine("3) Mostrar tareas pendientes");
                Console.WriteLine("0) Volver al menú principal");
                Console.Write("Selecciona una opción: ");

                string option = Console.ReadLine() ?? "";

                switch (option)
                {
                    case "1":
                        PushTask();
                        break;
                    case "2":
                        CompleteTask();
                        break;
                    case "3":
                        ShowTasks();
                        break;
                    case "0":
                        return;
                    default:
                        Pause("Opción inválida.");
                        break;
                }
            }
        }

        private void PushTask()
        {
            Console.Clear();
            Console.WriteLine("--- Agregar Tarea ---");

            string desc = ReadNonEmptyString("Descripción: ");

            bool exists = _stack.Any(t => t.Description.Equals(desc, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                Pause("Esa tarea ya existe. No se permiten duplicados.");
                return;
            }

            _stack.Push(new TaskItem(desc));
            Pause("Tarea agregada.");
        }

        private void CompleteTask()
        {
            Console.Clear();
            Console.WriteLine("--- Completar Tarea ---");

            if (_stack.Count == 0)
            {
                Pause("No hay tareas pendientes.");
                return;
            }

            TaskItem completed = _stack.Pop();
            Pause($"Tarea completada: {completed.Description}");
        }

        private void ShowTasks()
        {
            Console.Clear();
            Console.WriteLine("--- Tareas Pendientes (De arriba hacia abajo) ---");

            if (_stack.Count == 0)
            {
                Pause("No hay tareas pendientes.");
                return;
            }

            int i = 1;
            foreach (var task in _stack)
                Console.WriteLine($"{i++}. {task.Description}");

            Pause("Fin de tareas.");
        }

        // Helpers
        private static string ReadNonEmptyString(string label)
        {
            while (true)
            {
                Console.Write(label);
                string input = (Console.ReadLine() ?? "").Trim();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine(" No puede estar vacío.");
            }
        }

        private static void Pause(string message)
        {
            Console.WriteLine();
            Console.WriteLine(message);
            Console.WriteLine("Presiona ENTER para continuar...");
            Console.ReadLine();
        }
    }
}