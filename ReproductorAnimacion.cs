using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

// Reproduce una Animacion: cuenta el tiempo, cambia de frame y la dibuja.
public class ReproductorAnimacion
{
    public Animacion Actual { get; private set; }
    public int NumeroFrame { get; private set; }
    public bool Terminada { get; private set; }     // solo pasa con las animaciones que no se repiten

    private float _tiempo;

    // Si ya está sonando esa misma animación no hace nada (para no reiniciarla a cada rato),
    // salvo que pongas reiniciar = true.
    public void Reproducir(Animacion animacion, bool reiniciar = false)
    {
        if (Actual == animacion && !reiniciar) return;

        Actual = animacion;
        NumeroFrame = 0;
        _tiempo = 0f;
        Terminada = false;
    }

    public void Actualizar(float dt)
    {
        if (Actual == null || Terminada) return;

        _tiempo += dt;
        if (_tiempo < Actual.TiempoFrame) return;

        // Pasó el tiempo de este frame: pasamos al siguiente
        _tiempo -= Actual.TiempoFrame;
        NumeroFrame++;

        if (NumeroFrame >= Actual.CantidadFrames)
        {
            if (Actual.Repetir)
            {
                NumeroFrame = 0;
            }
            else
            {
                NumeroFrame = Actual.CantidadFrames - 1;
                Terminada = true;
            }
        }
    }

    public void Dibujar(SpriteBatch spriteBatch, Vector2 posicion, Vector2 origen,
        float escala, bool espejar, Color color)
    {
        DibujarFrame(spriteBatch, Actual, NumeroFrame, posicion, origen, escala, espejar, color);
    }

    // Dibuja un frame de una animación. "origen" es el punto del dibujo que queda justo sobre "posicion"
    // (por ejemplo los pies del personaje).
    public static void DibujarFrame(SpriteBatch spriteBatch, Animacion animacion, int frame, Vector2 posicion,
        Vector2 origen, float escala, bool espejar, Color color)
    {
        // Si damos vuelta el dibujo, el punto de apoyo también se da vuelta
        float origenX = espejar ? animacion.AnchoFrame - origen.X : origen.X;

        spriteBatch.Draw(
            animacion.Textura,
            posicion,
            animacion.ObtenerFrame(frame),
            color,
            0f,
            new Vector2(origenX, origen.Y),
            escala,
            espejar ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
            0f);
    }
}
