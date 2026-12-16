using System;
using Microsoft.Xna.Framework;

namespace _1;

// La cámara sigue al jugador de izquierda a derecha, pero nunca muestra nada fuera del mundo.
public class Camara
{
    // Es la x del borde izquierdo de lo que se ve en pantalla
    public Vector2 Posicion { get; private set; }

    // Se le pasa al SpriteBatch.Begin para que corra todo el mundo de golpe
    public Matrix Transformacion => Matrix.CreateTranslation(-Posicion.X, 0f, 0f);

    public void Seguir(Rectangle objetivo)
    {
        // Primero ponemos al jugador en el centro de la pantalla...
        float x = objetivo.Center.X - Configuracion.AnchoPantalla / 2f;

        // ...pero sin pasarnos de los bordes del mundo
        x = MathHelper.Clamp(x, 0, Configuracion.AnchoMundo - Configuracion.AnchoPantalla);

        Posicion = new Vector2((float)Math.Round(x), 0f);
    }
}
