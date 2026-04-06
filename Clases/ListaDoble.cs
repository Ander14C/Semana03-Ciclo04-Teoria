using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaDoble
    {
        public Nodo primero = null;
        public Nodo ultimo = null;

        public void Insertar(int a)
        {
            //Creamos el Nodo
            Nodo nuevo = new Nodo();
            nuevo.dato = a;

            //Insertamos el Nodo
            if (primero == null)
            {
                //vacia
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                //no esta vacia
                ultimo.sig = nuevo;
                nuevo.ant = ultimo;
                ultimo = nuevo;
            }
        }
        public void Mostrar_PUC()
        {
            Nodo temp = primero; //Creamos un nodo auxiliar que comienza en el primer nodo de la lista

            //Recorremos la lista mientras no lleguemos al final (null)
            while (temp != null)
            {
                Console.WriteLine(temp.dato);//Se muestra el dato del nodo actual en consola (dato)

                temp = temp.sig; //Se avanza al siguiente Nodo de la lista
            }
        }
        public void Mostrar_UPC()
        {
            Nodo temp = ultimo; 

            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.ant; 
            }
        }
        public void buscar(int busqueda)
        {

            Nodo temp = primero;

            while (temp != null)
            {
                if (temp.dato == busqueda)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Elemento encontrado xd");
                    return;
                }
                temp = temp.sig;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Elemento no encontrado :c");
        }
        public void Eliminar(int busqueda)
        {
            //Nodo temp = primero;
            //Nodo ant = null;

            //while (temp != null)
            //{
            //    if (temp.dato == busqueda)
            //    {
            //        //Eliminar (Descolar)
            //        if (ant == null) //primero==temp
            //        {
            //            primero = temp.sig;
            //        }
            //        else
            //        {
            //            Console.WriteLine("Fue eliminado xd");
            //            ant.sig = temp.sig;
            //        }
            //        return;
            //    }
            //    ant = temp;
            //    temp = temp.sig;
            //}
            Console.WriteLine("Elemento no encontrado :c");
        }
    }
}
