using ConsoleAppGestion.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppGestion.Modules
{
    internal class StudentsModule
    {
        private readonly List<Student>_students = new();

        public void Run()
        {
           while(true)
            {
                Console.Clear();
                Console.WriteLine("=== Module: ESTUDIANTES ===");
                Console.WriteLine("1) Agregar estudiante");
                Console.WriteLine("2) Eliminar estudiante por nombre");
                Console.WriteLine("3) Mostrar estudiantes");
                Console.WriteLine("0) volver al menu principal");

                string option = Console.ReadLine() ?? "";

                switch (option)
                {
                    case "1":
                        AddStudent();
                        break;

                    case "2":
                        removeStudent();
                        break;

                    case "3":
                           showStudents();
                        break;

                    default:
                        
                        break;
                }
            }

        }

        private void AddStudent()
        {
            Console.Clear();
            Console.WriteLine("--- Agregar Estudiantes ---");

            string name = ReadNonEmptyString(" Ingrese su nombre: ");

            bool exists = _students.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if(exists)
            {
                Pause("Ya existe un estudiante con ese nombre ");
                return;
            }

            double grade = ReadDoubleInRange(" Calificacion (0 a 100): ", 0, 100);

            _students.Add(new Student(name, grade));
            Pause("Estudiante agregado correctamente.");
        }

        private void removeStudent()
        {
            Console.Clear();
            Console.WriteLine("--- Eliminar  estudiante ---");

            if(_students.Count == 0)
            {
                Pause("No hay estudiante para eliminar.");
                
            }

            string name = ReadNonEmptyString("Nombre del estudiante a eliminar: ");
            int removed = _students.RemoveAll(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if(removed > 0)
            {
                Pause("Estudiante eliminado correctamente.");
            }
            else
            {
                Pause("No se encontró ese estudiante.");
            }

            foreach (var student in _students)
                Console.WriteLine(student);

            Pause("Fin de la lista.");
        }

        private void showStudents()
        {
            Console.WriteLine("--Lista de estudiantes");

            if (_students.Count == 0)
            {
                Pause("No hay estudiantes registrados.");
                return;
            }

            foreach (var student in _students)
                Console.WriteLine(student);

            Pause("Fin de la lista.");
        }
        private static string ReadNonEmptyString(string label)
        {
            while (true)
            {
                Console.Write(label);
                string input = (Console.ReadLine() ?? "").Trim();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("No puede estar vacio");
            }
        }
        private static double ReadDoubleInRange(string label, double min, double max )
        {
            while (true)
            {
                Console.Write(label);
                string input = (Console.ReadLine() ?? "").Trim();

                if (double.TryParse(input, out double value))
                {
                    if (value >= min && value <= max)
                        return value;
                    
                        Console.WriteLine($"Debe estar entre {min} y {max}.");
                }
                else
                {
                    Console.WriteLine(" Debes escribir un número válido.");
                }
            }
        }
        private static void Pause( string message)
        {
            Console.WriteLine();
            Console.WriteLine(message);
            Console.WriteLine("Presiona ENTER para continuar...");
            Console.ReadLine();

        }
    }
}
