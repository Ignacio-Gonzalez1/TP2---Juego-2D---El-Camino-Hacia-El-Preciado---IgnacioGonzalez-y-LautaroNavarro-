using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

// Todo el decorado: cielo, sol, nubes, montañas y bosque de fondo, y el suelo con pasto.
public class Escenario
{
    private Texture2D _cielo, _sol, _nube;
    private Texture2D _montana1, _montana2, _bosque;
    private Texture2D _sueloPasto, _sueloTierra, _sueloProfundo, _pastito;

    // En qué posición (x) del mundo van los pastitos sueltos
    private readonly int[] _posicionesPastitos = { 250, 450, 1000, 1200, 1700, 1900, 2200, 2900 };

    public void Cargar()
    {
        _cielo = Recursos.Textura("cielo");
        _sol = Recursos.Textura("sol");
        _nube = Recursos.Textura("nube");
        _montana1 = Recursos.Textura("montana_1");
        _montana2 = Recursos.Textura("montana_2");
        _bosque = Recursos.Textura("bosque");

        _sueloPasto = Recursos.Textura("suelo_pasto");
        _sueloTierra = Recursos.Textura("suelo_tierra");
        _sueloProfundo = Recursos.Textura("suelo_profundo");
        _pastito = Recursos.Textura("pastito");
    }

    // El fondo se dibuja SIN la cámara. Lo que está lejos se mueve más lento que lo que está cerca,
    // y eso hace que se sienta profundidad (se llama parallax).
    public void DibujarFondo(SpriteBatch spriteBatch, float camaraX)
    {
        // El cielo y el sol quedan quietos
        spriteBatch.Draw(_cielo, new Rectangle(0, 0, Configuracion.AnchoPantalla, Configuracion.AltoPantalla), Color.White);
        spriteBatch.Draw(_sol, new Rectangle(620, 40, 120, 120), Color.White);

        // Nubes: una cada 700 píxeles, a distintas alturas, y se mueven muy despacio
        int anchoNube = (int)(_nube.Width * 0.8f);
        int altoNube = (int)(_nube.Height * 0.8f);
        int desplazamientoNubes = (int)(camaraX * 0.2f);

        for (int i = desplazamientoNubes / 700; i * 700 - desplazamientoNubes < Configuracion.AnchoPantalla; i++)
        {
            Rectangle nube = new Rectangle(i * 700 - desplazamientoNubes, 40 + (i % 3) * 50, anchoNube, altoNube);
            spriteBatch.Draw(_nube, nube, Color.White);
        }

        // Montañas (lejos) y bosque (más cerca), apoyados sobre el suelo
        DibujarRepetido(spriteBatch, new[] { _montana1, _montana2 }, 0.7f, 0.3f, camaraX);
        DibujarRepetido(spriteBatch, new[] { _bosque }, 0.6f, 0.6f, camaraX);
    }

    // Pone las imágenes una al lado de la otra hasta llenar la pantalla.
    // "velocidad" es qué tanto se mueve respecto de la cámara: 0.3 = lento (se ve lejos), 1 = igual que el mundo.
    private void DibujarRepetido(SpriteBatch spriteBatch, Texture2D[] imagenes, float escala, float velocidad, float camaraX)
    {
        int ancho = (int)(imagenes[0].Width * escala);
        int alto = (int)(imagenes[0].Height * escala);
        int desplazamiento = (int)(camaraX * velocidad);

        for (int i = desplazamiento / ancho; i * ancho - desplazamiento < Configuracion.AnchoPantalla; i++)
        {
            Texture2D imagen = imagenes[i % imagenes.Length];
            spriteBatch.Draw(imagen, new Rectangle(i * ancho - desplazamiento, Configuracion.YPiso - alto, ancho, alto), Color.White);
        }
    }

    // El suelo SÍ se dibuja con la cámara: tres filas de bloques y unos pastitos arriba
    public void DibujarSuelo(SpriteBatch spriteBatch)
    {
        int bloque = Configuracion.TamanoBloque;

        for (int x = 0; x < Configuracion.AnchoMundo; x += bloque)
        {
            spriteBatch.Draw(_sueloPasto, new Rectangle(x, Configuracion.YPiso, bloque, bloque), Color.White);
            spriteBatch.Draw(_sueloTierra, new Rectangle(x, Configuracion.YPiso + bloque, bloque, bloque), Color.White);
            spriteBatch.Draw(_sueloProfundo, new Rectangle(x, Configuracion.YPiso + 2 * bloque, bloque, bloque), Color.White);
        }

        int anchoPastito = (int)(_pastito.Width * 0.3f);
        int altoPastito = (int)(_pastito.Height * 0.3f);

        foreach (int x in _posicionesPastitos)
            spriteBatch.Draw(_pastito, new Rectangle(x, Configuracion.YPiso - altoPastito + 8, anchoPastito, altoPastito), Color.White);
    }
}
