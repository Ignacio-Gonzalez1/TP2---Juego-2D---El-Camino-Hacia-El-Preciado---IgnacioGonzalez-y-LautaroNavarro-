using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

public class Animacion
{
    public Texture2D Textura { get; }
    public int CantidadFrames { get; }
    public float TiempoFrame { get; }          // cuántos segundos dura cada frame
    public bool Repetir { get; }               // si vuelve a empezar cuando termina

    // true si el dibujo original mira a la derecha y hay que darlo vuelta cuando el personaje mira a la izquierda
    public bool EspejarAlMirarIzquierda { get; }

    public int AnchoFrame => Textura.Width / CantidadFrames;
    public int AltoFrame => Textura.Height;

    public Animacion(Texture2D textura, int cantidadFrames, float tiempoFrame = 1f,
        bool repetir = true, bool espejarAlMirarIzquierda = false)
    {
        Textura = textura;
        CantidadFrames = cantidadFrames;
        TiempoFrame = tiempoFrame;
        Repetir = repetir;
        EspejarAlMirarIzquierda = espejarAlMirarIzquierda;
    }

    // El recorte de la imagen que corresponde a un frame
    public Rectangle ObtenerFrame(int numero) =>
        new Rectangle(numero * AnchoFrame, 0, AnchoFrame, AltoFrame);
}
