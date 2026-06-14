using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorTickets
{
    class Ticket
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Prioridad { get; set; }
        public string Estado { get; set; }
        public string Resolucion { get; set; }

        public Ticket(int id, string descripcion, string prioridad)
        {
            Id = id;
            Descripcion = descripcion;
            Prioridad = prioridad;
            Estado = "Abierto";
            Resolucion = "";
        }
    }
    internal class Program
    {
        static void CrearTicket()
        {
            Console.Clear();
            Console.WriteLine("--- CREAR TICKET ---");
            Console.Write("Descripción del problema: ");
            string desc = Console.ReadLine();
            Console.Write("Prioridad (Alta/Media/Baja): ");
            string prio = Console.ReadLine();

            tickets.Add(new Ticket(contadorId++, desc, prio));
            Console.WriteLine("\nTicket creado correctamente.");
            Console.ReadKey();
        }
        static void VerTickets(string estado)
        {
            Console.Clear();
            Console.WriteLine($"--- TICKETS {estado.ToUpper()} ---\n");
            bool hayTickets = false;

            foreach (var t in tickets)
            {
                if (t.Estado == estado)
                {
                    hayTickets = true;
                    Console.WriteLine($"ID: {t.Id} | Prioridad: {t.Prioridad} | {t.Descripcion}");
                    if (estado == "Cerrado")
                        Console.WriteLine($"   Resolución: {t.Resolucion}");
                }
            }

            if (!hayTickets)
                Console.WriteLine("No hay tickets " + estado.ToLower() + "s.");

            Console.ReadKey();
        }
        static void CerrarTicket()
        {
            Console.Clear();
            Console.WriteLine("--- CERRAR TICKET ---");
            Console.Write("Ingresá el ID del ticket a cerrar: ");
            int id = int.Parse(Console.ReadLine());

            Ticket ticket = tickets.Find(t => t.Id == id && t.Estado == "Abierto");

            if (ticket != null)
            {
                Console.Write("Nota de resolución: ");
                ticket.Resolucion = Console.ReadLine();
                ticket.Estado = "Cerrado";
                Console.WriteLine("\nTicket cerrado correctamente.");
            }
            else
            {
                Console.WriteLine("No se encontró el ticket.");
            }
            Console.ReadKey();
        }
        static List<Ticket> tickets = new List<Ticket>();
        static int contadorId = 1;
        static void Main(string[] args)


        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("        GESTOR DE TICKETS IT        ");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Crear ticket");
                Console.WriteLine("2. Ver tickets abiertos");
                Console.WriteLine("3. Cerrar ticket");
                Console.WriteLine("4. Ver tickets cerrados");
                Console.WriteLine("5. Salir");
                Console.Write("\nElegí una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": CrearTicket(); break;
                    case "2": VerTickets("Abierto"); break;
                    case "3": CerrarTicket(); break;
                    case "4": VerTickets("Cerrado"); break;
                    case "5": salir = true; break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
