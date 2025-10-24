using System;

namespace Biblioteca2
{
    public class Class1
    {

        public static void VentaPasaje()
        {

            string dni;

            string nombres;

            string apellidos;

            int nroAsiento;

            double costoPasaje = 0;

            bool dniValido = false;

            bool asientoValido = false;



            Console.Clear();

            Console.WriteLine("==============================");

            Console.WriteLine("      VENTA DE PASAJES");

            Console.WriteLine("==============================\n");



            // --- VALIDAR DNI ---

            do
            {

                Console.Write("Ingrese DNI del pasajero (8 dígitos): ");

                dni = Console.ReadLine();



                int contador = 0;



                // Contamos los dígitos manualmente (sin usar .Length)

                foreach (char c in dni)
                {

                    if (char.IsDigit(c))

                        contador++;

                }



                if (contador == 8)
                {

                    dniValido = true;

                }

                else
                {

                    Console.WriteLine(" El DNI debe tener exactamente 8 dígitos. Intente nuevamente.\n");

                }



            } while (!dniValido);



            // --- DATOS DEL PASAJERO ---

            Console.Write("Ingrese nombres del pasajero: ");

            nombres = Console.ReadLine();



            Console.Write("Ingrese apellidos del pasajero: ");

            apellidos = Console.ReadLine();



            // --- VALIDAR NÚMERO DE ASIENTO ---

            do
            {

                Console.Write("Ingrese número de asiento (1-30): ");

                string entrada = Console.ReadLine();



                // Validar que sea número

                if (int.TryParse(entrada, out nroAsiento))
                {

                    if (nroAsiento >= 1 && nroAsiento <= 30)
                    {

                        asientoValido = true;

                    }

                    else
                    {

                        Console.WriteLine(" El número de asiento debe estar entre 1 y 30.\n");

                    }

                }

                else
                {

                    Console.WriteLine(" Ingrese un número válido.\n");

                }



            } while (!asientoValido);



            // --- DETERMINAR COSTO DEL PASAJE ---

            if (nroAsiento >= 1 && nroAsiento <= 10)
            {

                costoPasaje = 75.00;

            }

            else if (nroAsiento >= 11 && nroAsiento <= 20)
            {

                costoPasaje = 50.00;

            }

            else
            {

                costoPasaje = 35.50;

            }



            // --- MOSTRAR RESULTADOS ---

            Console.WriteLine("\n==============================");

            Console.WriteLine("     RESUMEN DE COMPRA");

            Console.WriteLine("==============================");

            Console.WriteLine($"DNI: {dni}");

            Console.WriteLine($"Pasajero: {nombres} {apellidos}");

            Console.WriteLine($"Asiento N°: {nroAsiento}");



            // Usando switch para mostrar tipo de asiento

            string tipoAsiento;

            switch (nroAsiento)
            {

                case 10:

                    tipoAsiento = "VIP";

                    break;
                case 20:

                    tipoAsiento = "EJECUTIVO";

                    break;
                default:

                    tipoAsiento = "ECONÓMICO";

                    break;
            }



            Console.WriteLine($"Tipo de Asiento: {tipoAsiento}");

            Console.WriteLine($"Costo del Pasaje: S/ {costoPasaje:F2}");

            Console.WriteLine("==============================");



            // --- OPCIÓN PARA VOLVER ---

            char opcion;

            do

            {

                Console.Write("\n¿Desea volver al menú principal? (S/N): ");

                opcion = char.ToUpper(Console.ReadKey().KeyChar);

                Console.WriteLine();



                switch (opcion)
                {

                    case 'S':

                        Console.WriteLine("Regresando al menú principal...");

                        break;
                    case 'N':

                        Console.WriteLine("Gracias por usar el sistema de transporte.");

                        break;
                    default:

                        Console.WriteLine(" Opción inválida. Intente otra vez.\n");

                        break;
                }



            } while (opcion != 'S' && opcion != 'N');

        }
        public static void EquipajeEncomienda()
        {

            int repetir = 1;



            while (repetir == 1)
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("        EQUIPAJES Y ENCOMIENDAS");
                Console.WriteLine("----------------------------------------");

                string tipo;

                do
                {
                    Console.Write("Tipo equipaje [Maleta/Caja/Bulto]: ");
                    tipo = Console.ReadLine();

                    if (tipo != "Maleta" && tipo != "Caja" && tipo != "Bulto")
                    {
                        Console.WriteLine("Tipo no válido. Intente nuevamente.\n");
                    }

                } while (tipo != "Maleta" && tipo != "Caja" && tipo != "Bulto");

                double ancho, largo, alto, peso;

                Console.Write("Ancho del equipaje (m): ");
                ancho = Convert.ToDouble(Console.ReadLine());

                Console.Write("Largo del equipaje (m): ");
                largo = Convert.ToDouble(Console.ReadLine());

                Console.Write("Alto del equipaje (m): ");
                alto = Convert.ToDouble(Console.ReadLine());

                Console.Write("Peso del equipaje (kg): ");
                peso = Convert.ToDouble(Console.ReadLine());

                double volumen = ancho * largo * alto;

                if (volumen > 0.3 || peso > 25)
                {
                    Console.WriteLine("\n----------------------------------------");
                    Console.WriteLine("El equipaje excede las normas permitidas.");
                    Console.WriteLine($"Volumen: {volumen} m³  (máximo 0.3 m³)");
                    Console.WriteLine($"Peso: {peso} kg        (máximo 25 kg)");
                    Console.WriteLine("----------------------------------------");

                    Console.WriteLine("¿Qué desea hacer?");
                    Console.WriteLine("1. Intentar nuevamente");
                    Console.WriteLine("2. Volver al menú principal");
                    Console.Write("Seleccione una opción: ");
                    int opcion = Convert.ToInt32(Console.ReadLine());

                    if (opcion == 1)
                    {
                        repetir = 1;
                    }
                    else
                    {
                        repetir = 0;
                        Console.WriteLine("\nRegresando al menú principal...");
                    }
                }
                else
                {
                    Console.WriteLine("\nEquipaje aceptado correctamente.");
                    Console.Write("Revisando equipaje");
                    for (int i = 0; i < 5; i++)
                    {
                        Console.Write(".");
                        System.Threading.Thread.Sleep(200);
                    }

                    Console.WriteLine("\nTodo en orden. Puede continuar.\n");
                    repetir = 0;
                }

                if (repetir == 1)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }
            }

        }


    }

}