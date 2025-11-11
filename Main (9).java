public class Main {
    static class Pila {
        int[] pila;
        int tope;
        int capacidad;

        public Pila(int tamaño) {
            pila = new int[tamaño];
            capacidad = tamaño;
            tope = -1;
        }

        void push(int dato) {
            if (tope == capacidad - 1) {
                System.out.println("La pila está llena");
                return;
            }
            pila[++tope] = dato;
        }

        int pop() {
            if (tope == -1) {
                System.out.println("La pila está vacía");
                return -1;
            }
            return pila[tope--];
        }

        int peek() {
            if (tope == -1) {
                System.out.println("La pila está vacía");
                return -1;
            }
            return pila[tope];
        }

        boolean isEmpty() {
            return tope == -1;
        }
    }

    public static void main(String[] args) {
        Pila pila = new Pila(5);
        pila.push(10);
        pila.push(20);
        pila.push(30);
        System.out.println("Elemento superior: " + pila.peek());
        System.out.println("Elemento eliminado: " + pila.pop());
        System.out.println("Elemento superior ahora: " + pila.peek());
    }
}
