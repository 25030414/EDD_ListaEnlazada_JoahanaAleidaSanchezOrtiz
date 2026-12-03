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
                            string antesAgr = FormatearFlechas(lista);
                            var tIniAgr = DateTime.Now;
                            lista.Agregar(numAgregar);
                            var tFinAgr = DateTime.Now;
                            Console.WriteLine("Elemento agregado correctamente");
                            MostrarAntesDespues(antesAgr, FormatearFlechas(lista), lista.Cantidad);
                            MostrarTiempo(tFinAgr - tIniAgr);
                            break;
                        case "2":
                            Console.WriteLine("Ingrese el numero a insertar: ");
                            int numInsertar = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Ingrese la posicion");
                            int posInsertar = int.Parse(Console.ReadLine() ?? "0");
                            string antesInsPos = FormatearFlechas(lista);
                            var tIniInsPos = DateTime.Now;
                            lista.Insertar(numInsertar, posInsertar);
                            var tFinInsPos = DateTime.Now;
                            Console.WriteLine("Elemento insertado correctamente");
                            MostrarAntesDespues(antesInsPos, FormatearFlechas(lista), lista.Cantidad);
                            MostrarTiempo(tFinInsPos - tIniInsPos);
                            break;
                        case "3":
                            string antesElim = FormatearFlechas(lista);
                            int cantAntesElim = lista.Cantidad;
                            Console.WriteLine("Eliminar por: 1) posicion 2) Valor ");
                            string tipoEliminar = Console.ReadLine() ?? "1";
                            var tIniElim = DateTime.Now;
                            if (tipoEliminar == "2")
                            {
                                Console.Write("Ingrese el valor a eliminar: ");
                                int valorEliminar = int.Parse(Console.ReadLine() ?? "0");
                                bool eliminado = lista.EliminarPorValor(valorEliminar);
                                var tFinElim = DateTime.Now;
                                Console.WriteLine(eliminado ? "Elemento eliminado." : "Valor no encontrado.");
                                if (eliminado)
                                    MostrarAntesDespues(antesElim, FormatearFlechas(lista), cantAntesElim);
                                MostrarTiempo(tFinElim - tIniElim);
                            }
                            else
                            {
                                Console.Write("Ingrese la posicion a eliminar: ");
                                int posEliminar = int.Parse(Console.ReadLine() ?? "0");
                                lista.Eliminar(posEliminar);
                                var tFinElim = DateTime.Now;
                                Console.WriteLine("Elemento eliminado correctamente");
                                MostrarAntesDespues(antesElim, FormatearFlechas(lista), cantAntesElim);
                                MostrarTiempo(tFinElim - tIniElim);
                            }
                            break;
                        case "4":
                            Console.Write("Ingrese la posicion a modificar: ");
                            int posCambiar = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Ingrese el nuevo valor: ");
                            int nuevoValor = int.Parse(Console.ReadLine() ?? "0");
                            string antesCamb = FormatearFlechas(lista);
                            var tIniCamb = DateTime.Now;
                            lista.Cambiar(posCambiar, nuevoValor);
                            var tFinCamb = DateTime.Now;
                            Console.WriteLine("Valor actualizado correctamente");
                            MostrarAntesDespues(antesCamb, FormatearFlechas(lista), lista.Cantidad);
                            MostrarTiempo(tFinCamb - tIniCamb);
                            break;
                        case "5":
                            Console.Write("CONTENIDO DE LA LISTA \n");
                            Console.WriteLine(lista.ToString());
                            break;
                        case "6":
                            Console.Write("Cantidad de elementos a generar (ej. 500000): ");
                            int cant = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Valor minimo: ");
                            int min = int.Parse(Console.ReadLine() ?? "1");
                            Console.Write("Valor maximo: ");
                            int max = int.Parse(Console.ReadLine() ?? "100");
                            string antesLlen = FormatearFlechas(lista);
                            int cantAntesLlen = lista.Cantidad;
                            var tiempo1 = DateTime.Now;
                            lista.Llenar(cant, min, max);
                            var tiempo2 = DateTime.Now;
                            Console.WriteLine($"\n Lista llena con {lista.Cantidad} elementos.");
                            MostrarAntesDespues(antesLlen, FormatearFlechas(lista), Math.Max(cantAntesLlen, lista.Cantidad));
                            MostrarTiempo(tiempo2 - tiempo1);
                            break;
                        case "7":
                            string antesPar = FormatearFlechas(lista);
                            var tIniPar = DateTime.Now;
                            var pares = lista.ObtenerPares();
                            var tFinPar = DateTime.Now;
                            MostrarAntesDespues(antesPar, !pares.EstaVacia ? FormatearFlechas(pares) : "(sin pares)", lista.Cantidad);
                            MostrarTiempo(tFinPar - tIniPar);
                            break;
                        case "8":
                            string antesPrim = FormatearFlechas(lista);
                            var tIniPrim = DateTime.Now;
                            var primos = lista.ObtenerPrimos();
                            var tFinPrim = DateTime.Now;
                            MostrarAntesDespues(antesPrim, !primos.EstaVacia ? FormatearFlechas(primos) : "(sin primos)", lista.Cantidad);
                            MostrarTiempo(tFinPrim - tIniPrim);
                            break;
                        case "9":
                            Console.Write("Ingrese el valor a buscar (secuencial): ");
                            int valSec = int.Parse(Console.ReadLine() ?? "0");
                            string antesSec = FormatearFlechas(lista);
                            var tIniSec = DateTime.Now;
                            int posSec = lista.BusquedaSecuencial(valSec);
                            var tFinSec = DateTime.Now;
                            string resSec = posSec >= 0 ? $"Encontrado en posicion {posSec}" : "No encontrado";
                            MostrarAntesDespues(antesSec, resSec, lista.Cantidad);
                            MostrarTiempo(tFinSec - tIniSec); 
                            break;
                        case "10":
                            Console.Write("Ingrese el valor a buscar (mejorada): ");
                            int valMej= int.Parse(Console.ReadLine() ?? "0");
                            string antesMej = FormatearFlechas(lista);
                            var tIniMej = DateTime.Now;
                            int posMej = lista.BusquedaMejorada(valMej,out int comparaciones);
                            var tFinMej = DateTime.Now;
                            string resMej = posMej >= 0? $"Encontrado en posicion {posMej} (Comparaciones: {comparaciones})" : $"No encontrado (Comparaciones: {comparaciones})";
                            MostrarAntesDespues(antesMej, resMej, lista.Cantidad);
                            MostrarTiempo(tFinMej - tIniMej); 
                            break;
                        case "11":
                            Console.Write("Ingrese el valor a buscar (todas las concidencias): ");
                            int valTodos = int.Parse(Console.ReadLine() ?? "0");
                            string antesTodos = FormatearFlechas(lista);
                            var tIniBusq = DateTime.Now;
                            var posiciones = lista.BuscarTodos(valTodos);
                            var tFinBusq = DateTime.Now;
                            string resTodos = !posiciones.EstaVacia ? $"Posiciones: {FormatearFlechas(posiciones)}" : "Valor no encontrado.";
                            MostrarAntesDespues(antesTodos, resTodos, lista.Cantidad);
                            MostrarTiempo(tFinBusq - tIniBusq);
                            break;
                        case "12":
                            string antesBurb = FormatearFlechas(lista);
                            var tIniBurb = DateTime.Now;
                            lista.OrdenamientoBurbuja();
                            var tFinBurb = DateTime.Now;
                            Console.WriteLine("Lista ordenada con metodo Burbuja.");
                            MostrarAntesDespues(antesBurb, FormatearFlechas(lista), lista.Cantidad);
                            MostrarTiempo(tFinBurb - tIniBurb);
                            break;
                        case "13":
                            string antesSel = FormatearFlechas(lista);
                            var tIniSel = DateTime.Now;
                            lista.OrdenamientoSeleccion();
                            var tFinSel = DateTime.Now;
                            Console.WriteLine("Lista ordenada con metodo Selecion");
                            MostrarAntesDespues(antesSel, FormatearFlechas(lista), lista.Cantidad);
                            MostrarTiempo(tFinSel - tIniSel);
                            break;
                        case "14":
                            string antesIns = FormatearFlechas(lista);
                            var tIniIns = DateTime.Now;
                            lista.OrdenamientoInsercion();
                            var tFinIns= DateTime.Now;
                            Console.WriteLine("Lista ordenada con metodo Insercion.");
                            MostrarAntesDespues(antesIns, FormatearFlechas(lista), lista.Cantidad);
                            MostrarTiempo(tFinIns- tIniIns);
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
        private static string FormatearFlechas(MiListaEnlazada listaOrigen)
        {
            if (listaOrigen.EstaVacia) return "(vacía)";
            return listaOrigen.ToString()
                .Trim()
                .Replace("\t", " > ")
                .Replace("\n", " > ")
                .Trim(' ', '>');
        }

        private static void MostrarAntesDespues(string antes, string despues, int cantidadElementos)
        {
            if (cantidadElementos > 500)
            {
                Console.WriteLine($"(Lista grande con {cantidadElementos} elementos: se omite impresión completa de Antes/Después para no saturar la consola).");
                return;
            }

            Console.WriteLine("Antes:");
            Console.WriteLine($"  {antes}");
            Console.WriteLine("Despues:");
            Console.WriteLine($"  {despues}");
        }
        private static string FormatearListaEnLinea(MiListaEnlazada listaResultados)
        {
            if (listaResultados.EstaVacia) return "";
            return listaResultados.ToString()
                .Trim()
                .Replace("\t", ",")
                .Replace("\n", ",")
                .TrimEnd(',', ' ');
        }
        private static void MostrarTiempo (TimeSpan tiempo)
        {
            Console.WriteLine($"Tiempo transcurrido: {tiempo.Minutes}minutos, {tiempo.Seconds} segundos, {tiempo.Milliseconds} milisegundos, {tiempo.Nanoseconds} nanosegundos");
        }
    }
}