using Microsoft.Xna.Framework.Input;

namespace _1;

// Se encarga del teclado. Guarda cómo estaba el teclado ahora y cómo estaba
// en el frame anterior, así podemos saber si una tecla se acaba de apretar.
public static class Entrada
{
    private static KeyboardState _actual;
    private static KeyboardState _anterior;

    // Se llama una vez por frame, al principio del Update de Game1
    public static void Actualizar()
    {
        _anterior = _actual;
        _actual = Keyboard.GetState();
    }

    // true todo el tiempo que la tecla esté apretada
    public static bool Apretada(Keys tecla) => _actual.IsKeyDown(tecla);

    // true solo en el frame en que la apretaste (si la dejás apretada, ya no)
    public static bool RecienApretada(Keys tecla) =>
        _actual.IsKeyDown(tecla) && _anterior.IsKeyUp(tecla);
}
