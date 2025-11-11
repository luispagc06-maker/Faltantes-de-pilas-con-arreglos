class Pila:
    def __init__(self, tamaño):
        self.pila = [0] * tamaño
        self.tope = -1
        self.capacidad = tamaño

    def push(self, dato):
        if self.tope == self.capacidad - 1:
            print("La pila está llena")
        else:
            self.tope += 1
            self.pila[self.tope] = dato

    def pop(self):
        if self.tope == -1:
            print("La pila está vacía")
        else:
            valor = self.pila[self.tope]
            self.tope -= 1
            return valor

    def peek(self):
        if self.tope == -1:
            print("La pila está vacía")
        else:
            return self.pila[self.tope]

# Ejemplo
p = Pila(5)
p.push(10)
p.push(20)
p.push(30)
print("Elemento superior:", p.peek())
print("Elemento eliminado:", p.pop())
print("Elemento superior ahora:", p.peek())
