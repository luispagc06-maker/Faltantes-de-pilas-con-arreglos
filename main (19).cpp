#include <iostream>
using namespace std;

class Pila {
    int *pila;
    int tope;
    int capacidad;

public:
    Pila(int tamaño) {
        pila = new int[tamaño];
        capacidad = tamaño;
        tope = -1;
    }

    void push(int dato) {
        if (tope == capacidad - 1)
            cout << "La pila está llena" << endl;
        else
            pila[++tope] = dato;
    }

    int pop() {
        if (tope == -1) {
            cout << "La pila está vacía" << endl;
            return -1;
        }
        return pila[tope--];
    }

    int peek() {
        if (tope == -1) {
            cout << "La pila está vacía" << endl;
            return -1;
        }
        return pila[tope];
    }

    bool isEmpty() {
        return tope == -1;
    }
};

int main() {
    Pila pila(5);
    pila.push(10);
    pila.push(20);
    pila.push(30);
    cout << "Elemento superior: " << pila.peek() << endl;
    cout << "Elemento eliminado: " << pila.pop() << endl;
    cout << "Elemento superior ahora: " << pila.peek() << endl;
}
