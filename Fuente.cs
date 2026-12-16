using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

// Fuente hecha con una imagen (Assets/fuente.png). Tiene los caracteres del 32 al 255
// en una grilla de 16 columnas y 14 filas, todos del mismo tamaño.
// La usamos en vez de un SpriteFont para no depender del Content Pipeline.
public class Fuente
{
    private const int Columnas = 16;
    private const int Filas = 14;

    // Tamaño de todo el texto del juego. Se cambia desde Opciones (1 = normal)
    public float EscalaTexto = 1f;

    private readonly Texture2D _textura;
    private readonly int _anchoLetra;
    private readonly int _altoLetra;

    public Fuente()
    {
        _textura = Recursos.Textura("fuente");
        _anchoLetra = _textura.Width / Columnas;
        _altoLetra = _textura.Height / Filas;
    }

    // Cuánto ocupa un texto en pantalla (escala 2 = el doble de grande)
    public Vector2 Medir(string texto, float escala = 1f)
    {
        escala *= EscalaTexto;
        return new Vector2(texto.Length * _anchoLetra * escala, _altoLetra * escala);
    }

    public void Dibujar(SpriteBatch spriteBatch, string texto, Vector2 posicion, Color color, float escala = 1f)
    {
        escala *= EscalaTexto;

        for (int i = 0; i < texto.Length; i++)
        {
            // La imagen empieza en el carácter 32 (el espacio). Si hay uno que no existe, ponemos "?"
            int indice = texto[i] - 32;
            if (indice < 0 || indice >= Columnas * Filas)
                indice = '?' - 32;

            Rectangle recorte = new Rectangle(
                (indice % Columnas) * _anchoLetra, (indice / Columnas) * _altoLetra, _anchoLetra, _altoLetra);

            Vector2 posicionLetra = new Vector2(posicion.X + i * _anchoLetra * escala, posicion.Y);
            spriteBatch.Draw(_textura, posicionLetra, recorte, color, 0f, Vector2.Zero, escala, SpriteEffects.None, 0f);
        }
    }
}
