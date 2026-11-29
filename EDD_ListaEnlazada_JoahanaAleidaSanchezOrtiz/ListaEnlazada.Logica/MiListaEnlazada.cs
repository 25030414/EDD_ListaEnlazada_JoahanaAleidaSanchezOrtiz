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
            for (int i = 0; i < posicion -1 && actual != null; i++)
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
            for (int i = 0; i < posicion -1 && anterior != null; i++)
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
    }
}
