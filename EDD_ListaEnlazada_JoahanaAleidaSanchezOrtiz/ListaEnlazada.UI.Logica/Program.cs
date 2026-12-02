using ListaEnlazada.Logica;
using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazada.UI.Logica
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();
            string opcion = "";
            do
            {
                Console.Clear();
                Console.WriteLine($"Elementos actuales: {lista.Cantidad}");
                Console.WriteLine("1.Agregar");
                Console.WriteLine("2.Insertar");
                Console.WriteLine("3.Eliminar");
                Console.WriteLine("4.Cambiar");
                Console.WriteLine("5.Mostrar Lista");
                Console.WriteLine("6.Llenar Aleatoriamente");
                Console.WriteLine("7.Obtener Pares");
                Console.WriteLine("8.Obtener Primos");
                Console.WriteLine("9.Busqueda Secuencial");
                Console.WriteLine("10.Busqueda Mejorada");
                Console.WriteLine("11.Buscar Todos");
                Console.WriteLine("12.Ordenamiento Burbuja");
                Console.WriteLine("13.Ordenamiento Seleccion");
                Console.WriteLine("14.Ordenamiento Insercion");
                Console.WriteLine("15.Salir");
                Console.Write("\nSelecione una opcion: ");
                opcion = Console.ReadLine() ?? "";
                try
                {
                    switch (opcion)
                    {
                        case "1":
                            Console.WriteLine("Ingrese el numero a agregar: ");
                            int numAgregar = int.Parse(Console.ReadLine() ?? "0");
                            lista.Agregar(numAgregar);
                            Console.WriteLine("Elemento agregado correctamente");
                            break;
                        case "2":
                            Console.WriteLine("Ingrese el numero a insertar: ");
                            int numInsertar = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Ingrese la posicion");
                            int posInsertar = int.Parse(Console.ReadLine() ?? "0");
                            lista.Insertar(numInsertar, posInsertar);
                            Console.WriteLine("Elemento insertado correctamente");
                            break;
                        case "3":
                            Console.WriteLine("Eliminar por: 1) posicion 2) Valor ");
                            string tipoEliminar = Console.ReadLine() ?? "1";
                            if (tipoEliminar == "2")
                            {
                                Console.Write("Ingrese el valor a eliminar: ");
                                int valorEliminar = int.Parse(Console.ReadLine() ?? "0");
                                bool eliminado = lista.EliminarPorValor(valorEliminar);
                                Console.WriteLine(eliminado ? "Elemento eliminado." : "Valor no encontrado.");
                            }
                            else
                            {
                                Console.Write("Ingrese la posicion a eliminar: ");
                                int posEliminar = int.Parse(Console.ReadLine() ?? "0");
                                lista.Eliminar(posEliminar);
                                Console.WriteLine("Elemento eliminado correctamente");
                            }
                            break;
                        case "4":
                            Console.WriteLine("Ingrese la posicion a modificar: ");
                            int posCambiar = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Ingrese el nuevo valor: ");
                            int nuevoValor = int.Parse(Console.ReadLine() ?? "0");
                            lista.Insertar(posCambiar, nuevoValor);
                            Console.WriteLine("Valor actualizado correctamente");
                            break;
                        case "5":
                            Console.Write("CONTENIDO DE LA LISTA");
                            Console.WriteLine(lista.ToString());
                            break;
                        case "6":
                            Console.Write("Cantidad de elementos a generar (ej. 500000): ");
                            int cant = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Valor minimo: ");
                            int min = int.Parse(Console.ReadLine() ?? "1");
                            Console.Write("Valor maximo: ");
                            int max = int.Parse(Console.ReadLine() ?? "100");
                            var tiempo1 = DateTime.Now;
                            lista.Llenar(cant, min, max);
                            var tiempo2 = DateTime.Now;
                            var restaTiempo = tiempo2 - tiempo1;
                            Console.WriteLine($"\n Lista llena con {lista.Cantidad} elementos.");
                            Console.WriteLine($"Tiempo transcurrido: {restaTiempo.Minutes}minutos, {restaTiempo.Seconds} segundos, {restaTiempo.Milliseconds} milisegundos, {restaTiempo.Nanoseconds} nanosegundos");
                            break;
                        case "7":
                            Console.WriteLine("Numeros pares en la lista: ");
                            Console.WriteLine("Pares: " + string.Join(", ", lista.ObtenerPares()));
                            break;
                        case "8":
                            Console.WriteLine("Numeros primos en la lista: ");
                            Console.WriteLine("Primos: " + string.Join(", ", lista.ObtenerPrimos()));
                            break;
                        case "9":
                            Console.Write("Ingrese el valor a buscar (secuencial): ");
                            int valSec = int.Parse(Console.ReadLine() ?? "0");
                            int posSec = lista.BusquedaSecuencial(valSec);
                            Console.WriteLine(posSec >= 0 ? $"Encontrado en la posicion: {posSec}" : "Valor no encontrado.");
                            break;
                        case "10":
                            Console.Write("Ingrese el valor a buscar (mejorada): ");
                            int valMej= int.Parse(Console.ReadLine() ?? "0");
                            int posMej = lista.BusquedaMejorada(valMej);
                            Console.WriteLine(posMej >= 0 ? $"Encontrado en la posicion: {posMej}" : "Valor no encontrado.");
                            break;
                        case "11":
                            Console.Write("Ingrese el valor a buscar (todas las concidencias): ");
                            int valTodos = int.Parse(Console.ReadLine() ?? "0");
                            var posiciones = lista.BuscarTodos(valTodos);
                            Console.WriteLine(posiciones.Count > 0 ? $"Encontrado en las posiciones: {string.Join(",", posiciones)}" : "Valor no encontrado.");
                            break;
                        case "12":
                        case "13":
                        case "14":
                            Console.WriteLine("Opcion pendiente para los siguientes commits.");
                            break;
                        case "15":
                            Console.WriteLine("Saliendo del programa......");
                            break;
                        default:
                            Console.WriteLine("Opcion no valida");
                            break;
                    }
                }
                catch (Exception ex)
                {

                    Console.WriteLine($"Error: {ex.Message}");
                }
                if (opcion != "15")
                {
                    Console.WriteLine("\n Precione una tecla para continuar");
                    Console.ReadKey();
                }
            }
            while (opcion != "15");

            var listaPrueba = new MiListaEnlazada();
            int[] valoresPrueba = { 1, 2, 3, 4, 5, 6, 7, 8, 11, 16, 19, 20 };
            foreach (var v in valoresPrueba)
            {
                listaPrueba.Agregar(v);
            }
            Console.ReadKey();
        }
    }
}