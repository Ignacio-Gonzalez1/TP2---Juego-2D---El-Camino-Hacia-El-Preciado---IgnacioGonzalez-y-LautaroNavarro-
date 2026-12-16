using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

// El pinchito una vez lanzado. Según cuánto lo cargaste tiene otro color y otro daño.
public class Pinchito
{
    public int Danio { get; }
    public bool Vivo { get; private set; } = true;

    private readonly Animacion _animacion;
    private readonly ReproductorAnimacion _reproductor = new ReproductorAnimacion();
    private readonly bool _haciaDerecha;
    private Vector2 _posicion;    // la cola del pinchito (el punto de donde salió, la mano)

    // La zona que daña. Sirve para chequear si le pegó a un enemigo
    public Rectangle Zona
    {
        get
        {
            int ancho = (int)(_animacion.AnchoFrame * Configuracion.EscalaPinchito);
            int alto = (int)(_animacion.AltoFrame * Configuracion.EscalaPinchito);
            int x = _haciaDerecha ? (int)_posicion.X : (int)_posicion.X - ancho;
            return new Rectangle(x, (int)_posicion.Y - alto / 2, ancho, alto);
        }
    }

    public Pinchito(Animacion animacion, Vector2 posicion, bool haciaDerecha, int danio)
    {
        _animacion = animacion;
        _posicion = posicion;
        _haciaDerecha = haciaDerecha;
        Danio = danio;
        _reproductor.Reproducir(animacion);
    }

    public void Actualizar(float dt)
    {
        _posicion.X += (_haciaDerecha ? 1f : -1f) * Configuracion.VelocidadPinchito * dt;
        _reproductor.Actualizar(dt);

        // Cuando se sale del mundo, desaparece
        if (_posicion.X < 0 || _posicion.X > Configuracion.AnchoMundo)
            Vivo = false;
    }

    public void Dibujar(SpriteBatch spriteBatch)
    {
        _reproductor.Dibujar(spriteBatch, _posicion, new Vector2(0, _animacion.AltoFrame / 2f),
            Configuracion.EscalaPinchito, !_haciaDerecha, Color.White);
    }
}
