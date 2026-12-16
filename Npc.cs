using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

// El Migue: cuando te acercás arranca la charla y al terminar desaparece.
public class Npc
{
    private enum Estado
    {
        Esperando,       // esperando que el jugador se acerque
        Hablando,        // charla en curso (el jugador queda congelado)
        Desvaneciendo,   // la charla terminó: desaparece de a poco
        Ido              // ya desapareció
    }

    private readonly Rectangle _zona;          // los pies están en _zona.Bottom
    private readonly Rectangle _zonaCharla;    // si el jugador entra acá, empieza la charla
    private Estado _estado = Estado.Esperando;
    private float _opacidad = 1f;              // 1 = se ve, 0 = invisible
    private int _linea;                        // línea de diálogo actual

    private readonly string[] _dialogo =
    {
        "La onda guacho,¿Que onda persona de bajos recursos mentales?",
        "Te acordas de mi ¿No? Soy 'El Migue',",
        "uno de tus mejores amigos, media piila",
        "Bueno bueno, te consegui este mapa para que consigas ese ee",
        "Ese ese, MAPA ahí ta, ese mapa que te dije",
        "Te va a servir para encontrar el preciado ese...",
        "Bueeeenooo, me voy a cierta loma, mucha suerte master"
    };

    private readonly ReproductorAnimacion _reproductor = new ReproductorAnimacion();
    private Animacion _quieto;     // quieto
    private Animacion _hablando;   // gesticula mientras habla

    public bool EstaHablando => _estado == Estado.Hablando;

    public Npc(Rectangle zona, int distanciaCharla)
    {
        _zona = zona;
        _zonaCharla = zona;
        _zonaCharla.Inflate(distanciaCharla, 0);   // agranda la zona hacia los costados
    }

    // Se llama desde LoadContent de Game1
    public void Cargar()
    {
        _quieto = new Animacion(Recursos.Textura("npc_migue_idle"), 1);
        _hablando = new Animacion(Recursos.Textura("npc_migue_talk"), 2, 0.5f);
        _reproductor.Reproducir(_quieto);
    }

    public void Actualizar(float dt, Jugador jugador)
    {
        if (_estado == Estado.Esperando)
        {
            // Al acercarse empieza la charla sola
            if (jugador.Zona.Intersects(_zonaCharla))
            {
                _estado = Estado.Hablando;
                _linea = 0;
                jugador.FrenarHorizontal();
                _reproductor.Reproducir(_hablando);
            }
        }
        else if (_estado == Estado.Hablando)
        {
            // La tecla de interactuar pasa a la siguiente línea
            if (Entrada.RecienApretada(Configuracion.TeclaInteractuar))
            {
                _linea++;
                if (_linea >= _dialogo.Length)
                {
                    _estado = Estado.Desvaneciendo;   // terminó la charla
                    _reproductor.Reproducir(_quieto);
                }
            }
        }
        else if (_estado == Estado.Desvaneciendo)
        {
            _opacidad -= Configuracion.VelocidadDesvanecerNpc * dt;
            if (_opacidad <= 0f)
            {
                _opacidad = 0f;
                _estado = Estado.Ido;
            }
        }

        _reproductor.Actualizar(dt);
    }

    // Se dibuja dentro del mundo (con cámara)
    public void Dibujar(SpriteBatch spriteBatch)
    {
        if (_estado == Estado.Ido) return;

        Vector2 pies = new Vector2(_zona.Center.X, _zona.Bottom);
        _reproductor.Dibujar(spriteBatch, pies,
            new Vector2(Configuracion.CentroCuerpoX, Configuracion.TamanoFrame), 1f, false, Color.White * _opacidad);
    }

    // Se dibuja en la pantalla (sin cámara), abajo
    public void DibujarDialogo(SpriteBatch spriteBatch, Fuente fuente)
    {
        if (!EstaHablando) return;

        Rectangle cuadro = new Rectangle(30, Configuracion.AltoPantalla - 190, Configuracion.AnchoPantalla - 60, 120);
        spriteBatch.Draw(Recursos.Pixel, cuadro, Color.Black * 0.8f);

        fuente.Dibujar(spriteBatch, _dialogo[_linea], new Vector2(cuadro.X + 20, cuadro.Y + 20), Color.White);
        fuente.Dibujar(spriteBatch, "[" + Configuracion.TeclaInteractuar + "] Continuar",
            new Vector2(cuadro.Right - 200, cuadro.Bottom - 35), Color.Gray);
    }
}
