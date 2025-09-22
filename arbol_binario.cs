using System;

namespace ArbolBinarioEjemplo
{
    // Clase Nodo
    public class Nodo
    {
        public int Valor;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }

    // Clase Árbol Binario
    public class ArbolBinario
    {
        public Nodo Raiz;

        public void Insertar(int valor)
        {
            Raiz = InsertarRecursivo(Raiz, valor);
        }

        private Nodo InsertarRecursivo(Nodo nodo, int valor)
        {
            if (nodo == null)
                return new Nodo(valor);

            if (valor < nodo.Valor)
                nodo.Izquierdo = InsertarRecursivo(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = InsertarRecursivo(nodo.Derecho, valor);

            return nodo;
        }

        public void InOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                InOrden(nodo.Izquierdo);
                Console.Write(nodo.Valor + " ");
                InOrden(nodo.Derecho);
            }
        }

        public void PreOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                Console.Write(nodo.Valor + " ");
                PreOrden(nodo.Izquierdo);
                PreOrden(nodo.Derecho);
            }
        }

        public void PostOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                PostOrden(nodo.Izquierdo);
                PostOrden(nodo.Derecho);
                Console.Write(nodo.Valor + " ");
            }
        }

        public bool Buscar(int valor)
        {
            return BuscarRecursivo(Raiz, valor);
        }

        private bool BuscarRecursivo(Nodo nodo, int valor)
        {
            if (nodo == null)
                return false;

            if (valor == nodo.Valor)
                return true;

            return valor < nodo.Valor
                ? BuscarRecursivo(nodo.Izquierdo, valor)
                : BuscarRecursivo(nodo.Derecho, valor);
        }

        public void Eliminar(int valor)
        {
            Raiz = EliminarRecursivo(Raiz, valor);
        }

        private Nodo EliminarRecursivo(Nodo nodo, int valor)
        {
            if (nodo == null)
                return nodo;

            if (valor < nodo.Valor)
                nodo.Izquierdo = EliminarRecursivo(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = EliminarRecursivo(nodo.Derecho, valor);
            else
            {
                // Caso 1: sin hijos
                if (nodo.Izquierdo == null && nodo.Derecho == null)
                    return null;

                // Caso 2: un hijo
                if (nodo.Izquierdo == null)
                    return nodo.Derecho;
                else if (nodo.Derecho == null)
                    return nodo.Izquierdo;

                // Caso 3: dos hijos
                nodo.Valor = MinimoValor(nodo.Derecho);
                nodo.Derecho = EliminarRecursivo(nodo.Derecho, nodo.Valor);
            }
            return nodo;
        }

        private int MinimoValor(Nodo nodo)
        {
            int minv = nodo.Valor;
            while (nodo.Izquierdo != null)
            {
                minv = nodo.Izquierdo.Valor;
                nodo = nodo.Izquierdo;
            }
            return minv;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ArbolBinario arbol = new ArbolBinario();
            int opcion;

            do
            {
                Console.WriteLine("\n--- MENÚ ÁRBOL BINARIO ---");
                Console.WriteLine("1. Insertar nodo");
                Console.WriteLine("2. Recorrido InOrden");
                Console.WriteLine("3. Recorrido PreOrden");
                Console.WriteLine("4. Recorrido PostOrden");
                Console.WriteLine("5. Buscar elemento");
                Console.WriteLine("6. Eliminar nodo");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                
                // Validar entrada del usuario
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingrese un número válido.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese valor: ");
                        if (int.TryParse(Console.ReadLine(), out int valor))
                            arbol.Insertar(valor);
                        else
                            Console.WriteLine("Debe ingresar un número entero.");
                        break;
                    case 2:
                        Console.WriteLine("Recorrido InOrden:");
                        arbol.InOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                    case 3:
                        Console.WriteLine("Recorrido PreOrden:");
                        arbol.PreOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                    case 4:
                        Console.WriteLine("Recorrido PostOrden:");
                        arbol.PostOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                    case 5:
                        Console.Write("Ingrese valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int busqueda))
                            Console.WriteLine(arbol.Buscar(busqueda) ? "Elemento encontrado." : "Elemento no encontrado.");
                        else
                            Console.WriteLine("Debe ingresar un número entero.");
                        break;
                    case 6:
                        Console.Write("Ingrese valor a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out int eliminar))
                        {
                            arbol.Eliminar(eliminar);
                            Console.WriteLine("Nodo eliminado (si existía).");
                        }
                        else
                            Console.WriteLine("Debe ingresar un número entero.");
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 0);
        }
    }
}
