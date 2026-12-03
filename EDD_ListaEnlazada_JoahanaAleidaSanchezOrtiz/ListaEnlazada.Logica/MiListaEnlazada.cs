using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {
        //Atributos o campos

        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;

        //contructor

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }


        //propiedades
        public bool EstaVacia => _inicio == null;
        public int Cantidad => _cantidad;

        //metodos 

        //metodo agregar al final
        public void Agregar(int numero)
        {
            Nodo nuevo = new Nodo(numero);
            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

        //metodo insertar en una posicion especifica
        public void Insertar(int numero, int posicion)
        {
            if (posicion <= 0 || EstaVacia)
            {
                Nodo nuevo = new Nodo(numero);
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
                if (_fin == null)
                {
                    _fin = nuevo;
                }
                _cantidad++;
                return;
            }
            if (posicion >= _cantidad)
            {
                Agregar(numero);
                return;
            }
            Nodo actual = _inicio;
            for (int i = 0; i < posicion - 1 && actual != null; i++)
            {
                actual = actual.Siguiente;
            }
            if (actual != null)
            {
                Nodo nuevo = new Nodo(numero);
                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
                _cantidad++;
            }
        }
        //metodo eliminar por posicion
        public void Eliminar(int posicion)
        {
            if (EstaVacia)
            {
                throw new Exception("La lista esta vacia");
            }
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new ArgumentOutOfRangeException(nameof(posicion), "Posicion fuera de rango");
            }
            if (posicion == 0)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null)
                {
                    _fin = null;
                }
                _cantidad--;
                return;
            }
            Nodo anterior = _inicio;
            for (int i = 0; i < posicion - 1 && anterior != null; i++)
            {
                anterior = anterior.Siguiente;
            }
            Nodo objetivo = anterior.Siguiente;
            if (objetivo != null)
            {
                anterior.Siguiente = objetivo.Siguiente;
                if (objetivo == _fin)
                {
                    _fin = anterior;
                }
                _cantidad--;
            }
        }


        //metodo eliminar por valor 

        public bool EliminarPorValor(int valor)
        {
            if (EstaVacia)
            {
                return false;
            }
            if (_inicio.Dato == valor)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null)
                {
                    _fin = null;
                }
                _cantidad--;
                return true;
            }
            Nodo anterior = _inicio;
            while (anterior.Siguiente != null && anterior.Siguiente.Dato != valor)
            {
                anterior = anterior.Siguiente;
            }
            if (anterior.Siguiente != null)
            {
                if (anterior.Siguiente == _fin)
                {
                    _fin = anterior;
                }
                anterior.Siguiente = anterior.Siguiente.Siguiente;
                _cantidad--;
                return true;
            }
            return false;
        }

        //metodo cambiar el valor en una posicion determinada
        public void Cambiar(int posicion, int nuevoValor)
        {
            if (EstaVacia)
            {
                throw new Exception("La lista esta vacia");
            }
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new ArgumentOutOfRangeException(nameof(posicion), "Posicion fue de rango");
            }
            Nodo actual = _inicio;
            for (int i = 0; i < posicion && actual != null; i++)
            {
                actual = actual.Siguiente;
            }
            if (actual != null)
            {
                actual.Dato = nuevoValor;
            }
        }

        //metodo llenar con valores aleatorios 
        public void Llenar(int cantidadElementos, int minimo = 1, int maximo = 100)
        {
            if (cantidadElementos < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidadElementos), "La cantidad no puede ser negativa");
            }
            if (minimo > maximo)
            {
                int aux = minimo;
                minimo = maximo;
                maximo = aux;
            }
            Random rnd = new Random();
            for (int i = 0; i < cantidadElementos; i++)
            {
                Agregar(rnd.Next(minimo, maximo));
            }
        }

        // metodo mostrar contendio completo
        public override string ToString()
        {
            if (EstaVacia)
            {
                return "Esta vacia";
            }
            StringBuilder sb = new StringBuilder();
            Nodo actual = _inicio;
            int contador = 0;
            while (actual != null)
            {
                sb.Append($"{actual.Dato}\t");
                contador++;
                if (contador > 9)
                {
                    contador = 0;
                    sb.Append('\n');
                }
                actual = actual.Siguiente;
            }
            return sb.ToString();
        }

        // metodo para verificar si un número es par
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // metodo para verificar si un número es primo
        public bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero <= 2) return true;
            if (numero % 2 == 0) return false;
            for (int i = 3; i <= numero / i; i += 2)
            {
                if (numero % i == 0)

                    return false;
            }
            return true;
        }

        //metodo para obtener una lista con los numeros pares de la Lista Enlazada
        public MiListaEnlazada ObtenerPares()
        {
            var resultado = new MiListaEnlazada();
            var actual = _inicio;
            while (actual != null)
            {
                if (EsPar(actual.Dato))
                    resultado.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return resultado;
        }

        //metodo para obtener una lista con los numero primos de la lista enlazada
        public MiListaEnlazada ObtenerPrimos()
        {
            var resultado = new MiListaEnlazada();
            var actual = _inicio;
            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                    resultado.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return resultado;
        }

        // metodo de busqueda secuencial 
        public int BusquedaSecuencial(int valor)
        {
            Nodo actual = _inicio;
            int indice = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    return indice;
                }
                actual = actual.Siguiente;
                indice++;
            }
            return -1;
        }

        // metodo de busqueda mejorada
        public int BusquedaMejorada(int valor, out int comparaciones)
        {
            comparaciones = 0;
            if (EstaVacia)
            {
                return -1;
            }
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                comparaciones = 0;
                if (actual.Dato == valor)
                {
                    return posicion;
                }
                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        // metodo para buscar todas las posiciones 
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo actual = _inicio;
            int indice = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    posiciones.Agregar(indice);
                }
                actual = actual.Siguiente;
                indice++;
            }
            return posiciones;
        }

        // metodo de ordenamiento burbuja en la lista enlazada
        public void OrdenamientoBurbuja()
        {
            if (_inicio == null || _inicio.Siguiente == null)
                return;

            bool huboIntercambio;
            do
            {
                huboIntercambio = false;
                Nodo actual = _inicio;

                while (actual.Siguiente != null)
                {
                    if (actual.Dato > actual.Siguiente.Dato)
                    {
                        int temp = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = temp;
                        huboIntercambio = true;
                    }
                    actual = actual.Siguiente;
                }
            }
            while (huboIntercambio);
        }

        //metodo de ordenamiento por seleccion 
        public void OrdenamientoSeleccion()
        {
            if (_inicio == null || _inicio.Siguiente == null)
                return;

            for (Nodo actual = _inicio; actual != null; actual = actual.Siguiente)
            {
                Nodo menor = actual;
                for (Nodo siguiente = actual.Siguiente; siguiente != null; siguiente = siguiente.Siguiente)
                {
                    if (siguiente.Dato < menor.Dato)
                    {
                        menor = siguiente;
                    }
                }
                if (menor != actual)
                {
                    int tem = actual.Dato;
                    actual.Dato = menor.Dato;
                    menor.Dato = tem;
                }
            }
        }

        //metodo de ordenamiento por insercion 
        public void OrdenamientoInsercion()
        {
            if (_inicio == null || _inicio.Siguiente == null)
                return;
            Nodo ordenada = null;
            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo siguiente = actual.Siguiente;
                if (ordenada == null || actual.Dato <= ordenada.Dato)
                {
                    actual.Siguiente = ordenada;
                    ordenada = actual;
                }
                else
                {
                    Nodo temp = ordenada;
                    while (temp.Siguiente != null && temp.Siguiente.Dato< actual.Dato)
                    {
                      temp = temp.Siguiente;   
                    }
                    actual.Siguiente = temp.Siguiente;
                    temp.Siguiente = actual;
                }
                actual = siguiente;
            }
             _inicio = ordenada;

            Nodo ultimo = _inicio;
            while (ultimo != null && ultimo.Siguiente != null)
            {
                ultimo = ultimo.Siguiente; 
            }
            _fin = ultimo;
        }
    }
}