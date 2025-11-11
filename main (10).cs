using System;

class Pila {
    int[] pila;
    int tope;
    int capacidad;

    public Pila(int tamaño) {
        pila = new int[tamaño];
        capacidad = tamaño;
        tope = -1;
    }

    public void Push(int dato) {
        if (tope == capacidad - 1)
            Console.WriteLine("La pila está llena");
        else
            pila[++tope] = dato;
    }

    public int Pop() {
        if (tope == -1) {
            Console.WriteLine("La pila está vacía");
            return -1;
        }
        return pila[tope--];
    }

    public int Peek() {
        if (tope == -1) {
            Console.WriteLine("La pila está vacía");
            return -1;
        }
        return pila[tope];
    }

    public bool IsEmpty() {
        return tope == -1;
    }
}

class Program {
    static void Main() {
        Pila pila = new Pila(5);
        pila.Push(10);
        pila.Push(20);
        pila.Push(30);
        Console.WriteLine("Elemento superior: " + pila.Peek());
        Console.WriteLine("Elemento eliminado: " + pila.Pop());
        Console.WriteLine("Elemento superior ahora: " + pila.Peek());
    }
}
