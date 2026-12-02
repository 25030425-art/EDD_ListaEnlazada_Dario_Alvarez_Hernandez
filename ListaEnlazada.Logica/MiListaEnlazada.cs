using System;

// Commit 2: Implementación de la lista enlazada y operaciones básicas.
// Descripción técnica:
// La clase permite agregar, insertar y eliminar nodos. ToString recorre
// la lista y devuelve los datos como texto.

namespace EDD_ListaEnlazada_Dario_Alvarez_Hernandez
{
    namespace MiListaEnlazada
    {
        public class ListaEnlazada
        {
            private Nodo _inicio;
            private int _tope;

            // Agrega un nodo al final de la lista.
            public void Agregar(int dato)
            {
                Nodo nuevo = new Nodo(dato);

                if (_inicio == null)
                {
                    _inicio = nuevo;
                }
                else
                {
                    Nodo actual = _inicio;

                    while (actual.Siguiente != null)
                    {
                        actual = actual.Siguiente;
                    }

                    actual.Siguiente = nuevo;
                }

                _tope++;
            }

            // Inserta un nodo en la posición indicada.
            public void Insertar(int dato, int posicion)
            {
                if (posicion < 0 || posicion > _tope)
                {
                    throw new Exception("La posición no es válida");
                }

                Nodo nuevo = new Nodo(dato);

                if (posicion == 0)
                {
                    nuevo.Siguiente = _inicio;
                    _inicio = nuevo;
                }
                else
                {
                    Nodo actual = _inicio;

                    for (int i = 0; i < posicion - 1; i++)
                    {
                        actual = actual.Siguiente;
                    }

                    nuevo.Siguiente = actual.Siguiente;
                    actual.Siguiente = nuevo;
                }

                _tope++;
            }

            // Elimina el nodo que está en la posición indicada.
            public void Eliminar(int posicion)
            {
                if (_inicio == null)
                {
                    throw new Exception("La lista está vacía");
                }

                if (posicion < 0 || posicion >= _tope)
                {
                    throw new Exception("La posición no es válida");
                }

                if (posicion == 0)
                {
                    _inicio = _inicio.Siguiente;
                }
                else
                {
                    Nodo actual = _inicio;

                    for (int i = 0; i < posicion - 1; i++)
                    {
                        actual = actual.Siguiente;
                    }

                    actual.Siguiente = actual.Siguiente.Siguiente;
                }

                _tope--;
            }

            // Recorre la lista y devuelve sus datos como texto.
            public override string ToString()
            {
                if (_inicio == null)
                {
                    return "Esta vacía";
                }

                string cadena = "";
                Nodo actual = _inicio;

                while (actual != null)
                {
                    cadena += actual.Dato + "\t";
                    actual = actual.Siguiente;
                }

                return cadena;
            }
        }
    }
}