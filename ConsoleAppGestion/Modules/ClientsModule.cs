using ConsoleAppGestion.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ConsoleAppGestion.Modules
{
    internal class ClientsModule
    {

        private readonly Queue<Client> _queue = new();

        public void Run()
        {

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Module: CLIENTES (Cola FIFO) ===");
                Console.WriteLine("1) Agregar cliente a la cola");
                Console.WriteLine("2) Atender (mostrar y eliminar) cliente");
                Console.WriteLine("3) Mostrar cola de espera");
                Console.WriteLine("0) Volver al menú principal");
                Console.Write("Selecciona una opción: ");

                string option = Console.ReadLine() ?? "";

                switch (option)
                {
                    case "1":
                        EnqueueClient();
                        break;

                    case "2":
                        ServeClient();
                        break;
                    case "3":
                        ShowQueue();
                        break;

                    case "0":
                        return;
                    default:
                        Pause("Opción inválida.");
                        break;
                }
            }
           
        }


 
        private void EnqueueClient()
        {
            Console.Clear();
            Console.WriteLine("--- Agregar Cliente ---");

            string name = ReadNonEmptyString("Nombre del cliente: ");
            bool exists = _queue.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                Pause("Ese cliente ya está en la cola. No se permiten duplicados.");
                return;
            }

            _queue.Enqueue(new Client(name));
            Pause("Cliente agregado a la cola.");
        }

        private void ServeClient()
        {
            Console.Clear();
            Console.WriteLine("--- Atender cliente ---");

            string name = ReadNonEmptyString("Nombre del cliente: ");
            bool exists = _queue.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (_queue.Count == 0)
            {
                Pause("No hay clientes en espera.");
                return;
            }

            Client current = _queue.Dequeue();
            Pause($"Atendiendo a: {current.Name}\nCliente eliminado de la cola.");
        }

        private void ShowQueue()
        {
            Console.Clear();
            Console.WriteLine("--- Clientes en Espera ---");
            if (_queue.Count == 0)
            {
                Pause("No hay clientes en la cola.");
                return;
            }

            int pos = 1;

            foreach ( var client in _queue)
            {
                Console.WriteLine($"{pos++}. {client.Name}");
                Pause("Fin de la cola.");
            }
        }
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
