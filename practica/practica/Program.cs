using System;

namespace TRABAJO_GRUPAL
{
    class PRODUCTO
    {
      
        public string nombre;
        public int cantidadVendida;
        public double precioUnitario;
        public double subtotal;


        public void Registrar()
        {
            Console.Write("Ingrese el nombre del producto: ");
            nombre = Console.ReadLine();

            Console.Write("Ingrese la cantidad vendida: ");
            cantidadVendida = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el precio unitario: ");
            precioUnitario = double.Parse(Console.ReadLine());

            subtotal = cantidadVendida * precioUnitario;
        }

     
        public void Mostrar()
        {
            Console.WriteLine("Nombre: " + nombre +
                              " | Cantidad: " + cantidadVendida +
                              " | Precio: " + precioUnitario +
                              " | Subtotal: " + subtotal);
        }

  
        static void Main(string[] args)
        {
            PRODUCTO[] productos = new PRODUCTO[5]; 
            int contador = 0; 
            int opcion;

            do
            {
                Console.WriteLine("\n===== SISTEMA DE VENTAS =====");
                Console.WriteLine("1. Registrar productos (hasta 5)");
                Console.WriteLine("2. Listar productos y total general");
                Console.WriteLine("3. Buscar producto por nombre");
                Console.WriteLine("4. Modificar precio de un producto");
                Console.WriteLine("5. Salir");
                Console.Write("Elige una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:

                        for (int i = contador; i < 5; i++)
                        {
                            Console.WriteLine($"\n--- PRODUCTO {i + 1} ---");
                            productos[i] = new PRODUCTO();
                            productos[i].Registrar();
                            contador++;

                            if (contador == 5)
                            {
                                Console.WriteLine("\nYa se registraron los 5 productos permitidos.");
                                break;
                            }

                            Console.Write("¿Desea ingresar otro producto? (s/n): ");
                            string respuesta = Console.ReadLine().ToLower();
                            if (respuesta != "s")
                            {
                                break;
                            }
                        }
                        break;

                    case 2:

                        if (contador > 0)
                        {
                            double total = 0;
                            Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
                            for (int i = 0; i < contador; i++)
                            {
                                productos[i].Mostrar();
                                total += productos[i].subtotal;
                            }
                            Console.WriteLine("-----------------------------");
                            Console.WriteLine("TOTAL GENERAL: " + total);
                        }
                        else
                        {
                            Console.WriteLine("\nNo hay productos registrados.");
                        }
                        break;

                    case 3:

                        if (contador > 0)
                        {
                            Console.Write("Ingrese el nombre del producto a buscar: ");
                            string buscar = Console.ReadLine();
                            bool encontrado = false;

                            for (int i = 0; i < contador; i++)
                            {
                                if (productos[i].nombre.ToLower() == buscar.ToLower())
                                {
                                    Console.WriteLine("\nProducto encontrado:");
                                    productos[i].Mostrar();
                                    encontrado = true;
                                    break;
                                }
                            }

                            if (!encontrado)
                            {
                                Console.WriteLine("\nEl producto no fue encontrado.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nNo hay productos registrados.");
                        }
                        break;

                    case 4:
                   
                        if (contador > 0)
                        {
                            Console.Write("Ingrese el nombre del producto a modificar: ");
                            string buscar = Console.ReadLine();
                            bool modificado = false;

                            for (int i = 0; i < contador; i++)
                            {
                                if (productos[i].nombre.ToLower() == buscar.ToLower())
                                {
                                    Console.Write("Ingrese el nuevo precio unitario: ");
                                    double nuevoPrecio = double.Parse(Console.ReadLine());
                                    productos[i].precioUnitario = nuevoPrecio;
                                    productos[i].subtotal = productos[i].cantidadVendida * nuevoPrecio;
                                    Console.WriteLine("\nPrecio actualizado correctamente.");
                                    modificado = true;
                                    break;
                                }
                            }

                            if (!modificado)
                            {
                                Console.WriteLine("\nEl producto no fue encontrado.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nNo hay productos registrados.");
                        }
                        break;

                    case 5:
                        Console.WriteLine("\nSaliendo del sistema... ¡Gracias!");
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Intenta nuevamente.");
                        break;
                }

            } while (opcion != 5);
        }
    }
}