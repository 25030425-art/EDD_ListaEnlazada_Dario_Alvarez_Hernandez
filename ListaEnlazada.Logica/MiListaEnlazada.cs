using System;
// Commit 4: Implementación de algoritmos de búsqueda.
// Descripción técnica:
// Se recorre la lista para encontrar la primera coincidencia,
// contar las comparaciones y obtener todas las posiciones encontradas.
namespace EDD_ListaEnlazada_Dario_Alvarez_Hernandez.MiListaEnlazada
{
    public class MiListaEnlazada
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

        // Elimina el nodo de la posición indicada.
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

        // Comprueba si un número es par.
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // Comprueba si un número es primo.
        public bool EsPrimo(int numero)
        {
            if (numero < 2)
            {
                return false;
            }

            for (int i = 2; i <= numero / i; i++)
            {
                if (numero % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        // Crea una nueva lista con los números pares.
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                {
                    pares.Agregar(actual.Dato);
                }

                actual = actual.Siguiente;
            }

            return pares;
        }

        // Crea una nueva lista con los números primos.
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                {
                    primos.Agregar(actual.Dato);
                }

                actual = actual.Siguiente;
            }

            return primos;
        }
        // Busca un dato en la lista y devuelve su primera posición.
        public int BusquedaSecuencial(int dato)
        {
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == dato)
                {
                    return posicion;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        // Busca un dato y cuenta las comparaciones realizadas.
        public int BusquedaSecuencialMejorada(int dato, out int comparaciones)
        {
            Nodo actual = _inicio;
            int posicion = 0;
            comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;

                if (actual.Dato == dato)
                {
                    return posicion;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        // Obtiene todas las posiciones donde aparece el dato buscado.
        public MiListaEnlazada BuscarTodos(int dato)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == dato)
                {
                    posiciones.Agregar(posicion);
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return posiciones;
        }
    }
}