using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.Design;



namespace SistemaDePacientes
{
    class Program
    {
        static void Main(String[] args)
        {

            ServiciosPaciente servicio = new ServiciosPaciente();
            
            bool continuar = true;
            while (continuar)
            {
            Console.Clear();
            Console.WriteLine("Bienvenido al sistema hospitalario");
            Console.WriteLine("Seleccione una opcion: ");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Listar pacientes");
            Console.WriteLine("3. Eliminar Paciente");
            Console.WriteLine("4. Buscar por Id");
            Console.WriteLine("5. Salir del sistema");
            Console.WriteLine("Selecciona una opcion:");
            
            if(int.TryParse(Console.ReadLine(), out int option))
                {
                    switch (option)
                    {
                        case 1:
                            Console.WriteLine("Nombre del paciente:");
                            string nombre = Console.ReadLine();
                            Console.WriteLine("Edad del paciente:");
                            int edad;
                            while (!int.TryParse(Console.ReadLine(), out edad))
                            {
                                Console.WriteLine("Edad inválida:");
                            }
                            Console.WriteLine("Diagnostico del paciente:");
                            string diagnostico = Console.ReadLine();
                            Console.WriteLine("Altura del paciente:");
                            double altura = double.Parse(Console.ReadLine());
                            servicio.RegistrarPacientes(new Paciente(nombre, edad, altura, diagnostico));
                            break;
                        case 2:
                            foreach (Paciente p in servicio.Listar())
                            {
                                Console.WriteLine(p);
                            }
                            Console.WriteLine("Si te quieres devolver ingresa cualquier boton");
                            Console.ReadLine();
                            break;
                        case 3:
                            foreach (Paciente p in servicio.Listar())
                            {
                                Console.WriteLine(p);
                            }
                            Console.WriteLine("Id de paciente a eliminar");
                            int idPacienteEliminar = int.Parse(Console.ReadLine());
                            bool repetirEliminar = true;
                            if (!servicio.Listar().Any(p => p.Id == idPacienteEliminar))
                            {
                                Console.WriteLine("Id no existe");
                            }
                            else
                            {
                                servicio.EliminarPacientes(idPacienteEliminar);
                                Console.WriteLine("Paciente eliminado correctamente");
                            }
                            Console.WriteLine("Para devolverte ingresa cualquier boton");
                            Console.ReadLine();
                            break;
                        case 4:
                            foreach (Paciente p in servicio.Listar())
                            {
                                Console.WriteLine(p);
                            }
                            Console.WriteLine("A que paciente desea seleccionar:");
                            int paciente = int.Parse(Console.ReadLine());
                            bool repetir = true;
                            while (repetir)
                            {
                                if (paciente > 0)
                                {
                                    repetir = false;
                                }
                            }
                            Paciente pFiltrado = servicio.BuscarPorId(paciente);
                            
                            if (pFiltrado == null)
                            {
                                Console.WriteLine("No existe ese paciente");
                            }
                            else
                            {
                                Console.WriteLine(pFiltrado);
                            }
                            Console.WriteLine("Para devolverte ingresa cualquier boton");
                            Console.ReadLine();
                            break;
                        case 5:
                        Console.WriteLine("Cerrando el programa...");
                        continuar = false;
                        break;
                     default:
                            Console.WriteLine("Escoge una de las opciones en la lista.");
                            break;
                }
                }else
                {
                    Console.WriteLine("Escribe un numero porfavor, no se acepta texto.");
                }
            } 
            }
    }

    public class ServiciosPaciente
    {
        private List<Paciente> pacientes = new List<Paciente>();
         public Paciente BuscarPorId(int id)
        {
            Paciente paciente = pacientes.FirstOrDefault(paciente => paciente.Id == id);
            return paciente;
            
        }
         public bool EliminarPacientes(int id)
        {
            Paciente paciente = BuscarPorId(id);
            if (paciente == null) return false;
            pacientes.Remove(paciente);
            return true;
        }
         public List<Paciente> Listar()
        {
            return new List<Paciente>(pacientes);
        }
         public void RegistrarPacientes(Paciente paciente)
        {
            pacientes.Add(paciente);
        }
    }


    public class Paciente
    {
        private string _name;
        private static int _contadorId = 0;
        private int _id;
        private int _edad;
        private double _altura;
        private string _diagnostico;

        public string Diagnostico
        {
            get => _diagnostico;
            set
            {
                if (value == null) throw new ArgumentNullException("Tienes que ingresarlo con un diagnostico inicial");
                _diagnostico = value;
            }
        }

        public string Name
        {
            get => _name;
            set { if (value == null) throw new ArgumentException("Rectificar el nombre, no puede no tener nombre");
                _name = value;
            }
        }

        public int Id => _id;

        public int Edad 
        {
            get => _edad;
            set
            {
                if (value < 0) throw new ArgumentException("Tiene que tener una edad mayor a 0");
                _edad = value;
            }
        } 

        public double Altura
        {
            get => _altura;
            set
            {
                if (value < 0) throw new ArgumentException("Tiene que tener una altura mayor a 0");
                _altura = value;
            }
        }

        public Paciente(string name, int edad, double altura, string diagnostico)
        {
            Name = name;
            Edad = edad;
            Altura = altura;
            _contadorId++;
            _id = _contadorId;
            Diagnostico = diagnostico;
        }

        public override string ToString()
        {
            return $"Id: {Id} nombre: {Name} edad: {Edad} altura: {Altura} diagnostico: {Diagnostico}";
        }

        
    }
}
