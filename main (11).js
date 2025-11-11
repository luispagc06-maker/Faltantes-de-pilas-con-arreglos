class Pila {
    constructor(tamaño) {
        this.pila = new Array(tamaño);
        this.tope = -1;
        this.capacidad = tamaño;
    }

    push(dato) {
        if (this.tope === this.capacidad - 1) {
            console.log("La pila está llena");
        } else {
            this.pila[++this.tope] = dato;
        }
    }

    pop() {
        if (this.tope === -1) {
            console.log("La pila está vacía");
            return null;
        }
        return this.pila[this.tope--];
    }

    peek() {
        if (this.tope === -1) {
            console.log("La pila está vacía");
            return null;
        }
        return this.pila[this.tope];
    }

    isEmpty() {
        return this.tope === -1;
    }
}

// Ejemplo
let pila = new Pila(5);
pila.push(10);
pila.push(20);
pila.push(30);
console.log("Elemento superior:", pila.peek());
console.log("Elemento eliminado:", pila.pop());
console.log("Elemento superior ahora:", pila.peek());
