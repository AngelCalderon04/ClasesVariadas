using System;

namespace ClasesGenerales

{

    class Program
    {
        //TODO esta es la clase padre

        public class Empleado
        {


            //TODO encapsulacion: propiedades privadas con get y set publicos


            private string nombre;
            private int edad;

            public string Nombre
            {

                get { return nombre; }
                set { nombre = value; }




            }
            public int Edad
            {
                get { return edad; }
                set { if (value > 0) edad = value; }
            }

            //constructor de empleados

            public Empleado(string nombre, int edad)
            {

                this.Nombre = nombre;
                this.Edad = edad;

            }

            //TODO metodo vietual que puede ser sobreescrito en la herencia


            public virtual void mostrarinfo()
            {

                Console.WriteLine($"Empleado: {Nombre}, Edad: {Edad}");


            }
            //TODO clase hija, hereda ede empleado

            public class Gerente : Empleado
            {
                public string Departamento { get; set; }

                public Gerente(string nombre, int edad, string departamento) : base(nombre, edad)
                {


                    Departamento = departamento;

                }

                //TODO sobrescribiendo el metodo virtual

                public override void mostrarinfo()
                {
                    Console.WriteLine($"Gerente: {Nombre}, Edad: {Edad}. Departamento: {Departamento}");

                }
                //TODO otra clase hija y empezamos con polimorfismo
                public class Desarrollador : Empleado
                {
                    public string Lenguaje { get; set; }

                    public Desarrollador(string nombre, int edad, string lenguaje) : base(nombre, edad)
                    {
                        Lenguaje = lenguaje;
                    }

                    public override void mostrarinfo()

                    {
                        Console.WriteLine($"Desarrollador: {Nombre}, Edad: {Edad}, Lenguaje: {Lenguaje}"); 
                    }




                }

                //TODO ocultacion Miembros 

                public class Pasante : Empleado

                {
                    public Pasante(string nombre, int edad) : base(nombre, edad)

                    { 
                       
                    }

                    // TODO ocultando miembros 


                    public new void mostarinfo()

                    {
                        Console.WriteLine($"Pasante: {nombre}, Edad: {Edad} (Informacion simplificada)");
                    }
                }


                public class Proyecto
                { 
                
                  public string nombreproyecto { get; set; }

                    public Proyecto(string nombre)

                    {
                        nombreproyecto = nombre;
                    
                    }

                    //TODO sobreescribiendo tostrin de system.Object

                    public override string ToString()
                    {
                        return $"Proyecto: {nombreproyecto}";
                    }

                    static void Main(string[] args)

                    {

                        //TODO creacion de objeto 

                        Empleado emp1 = new Empleado("carlos", 30);
                        Gerente erente1 = new Gerente("Juliana", 30, "RRHH");
                        Desarrollador dev1 = new Desarrollador("Carlos", 30, "C#");
                        Pasante pasante1 = new Pasante("Carlos", 30);
                    }

                }
            }








        }
    }




}