using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

// El interior de la cueva: fondo, piso, paredes y las rocas que se rompen con el pico.
// Ocupa una sola pantalla, así que se dibuja sin cámara.
public class MundoCueva
{
    public const int Pared = 64;            // tamaño de los bloques de las paredes
    private const int TamanoRoca = 80;
    private const int InicioRocas = 360;    // x donde empieza la sección que se rompe
    private const int Columnas = 4;

    private Texture2D _fondo, _roca;
    private readonly Texture2D[] _pisos = new Texture2D[3];
    private readonly bool[] _rota = new bool[Columnas];     // true = esa columna ya se rompió

    // Parte del dibujo del piso que tiene roca (lo de arriba es transparente)
    private readonly Rectangle _recortePiso = new Rectangle(0, 376, 512, 136);
    private readonly Rectangle _recortePared = new Rectangle(0, 384, 128, 128);

    public bool TodoRoto => _rota[Columnas - 1];

    // Hasta dónde puede caminar el jugador: la primera columna entera, o la pared del fondo
    public int LimiteDerecho
    {
        get
        {
            for (int i = 0; i < Columnas; i++)
                if (!_rota[i]) return InicioRocas + i * TamanoRoca;

            return Configuracion.AnchoPantalla - Pared;
        }
    }

    public void Cargar()
    {
        _fondo = Recursos.Textura("fondo_de_la_cueva3");
        _roca = Recursos.Textura("PiedraCubreCofre");

        for (int i = 0; i < _pisos.Length; i++)
            _pisos[i] = Recursos.Textura("PisosDeCueva" + (i + 1));
    }

    public void Reiniciar()
    {
        for (int i = 0; i < Columnas; i++)
            _rota[i] = false;
    }

    // Si el golpe toca una columna entera, la rompe (una por golpe)
    public void Golpear(Rectangle golpe)
    {
        for (int i = 0; i < Columnas; i++)
        {
            if (_rota[i]) continue;

            Rectangle columna = new Rectangle(InicioRocas + i * TamanoRoca,
                Configuracion.YPiso - 2 * TamanoRoca, TamanoRoca, 2 * TamanoRoca);

            if (golpe.Intersects(columna))
                _rota[i] = true;

            return;   // solo se puede golpear la primera que queda
        }
    }

    public void Dibujar(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_fondo, new Rectangle(0, 0, Configuracion.AnchoPantalla, Configuracion.AltoPantalla), Color.White);

        // Piso: tres filas, cada una con uno de los tres dibujos (cada vez más oscuro)
        for (int fila = 0; fila < 3; fila++)
            for (int x = 0; x < Configuracion.AnchoPantalla; x += 256)
                spriteBatch.Draw(_pisos[fila], new Rectangle(x, Configuracion.YPiso + fila * 64, 256, 64), _recortePiso, Color.White);

        // Paredes de los costados
        for (int y = 0; y < Configuracion.YPiso; y += Pared)
        {
            DibujarPared(spriteBatch, 0, y);
            DibujarPared(spriteBatch, Configuracion.AnchoPantalla - Pared, y);
        }

        // Techo bajo sobre las rocas, para que no quede un hueco arriba
        int techo = Configuracion.YPiso - 2 * TamanoRoca;
        for (int x = InicioRocas; x < InicioRocas + Columnas * TamanoRoca; x += Pared)
            for (int y = 0; y < techo; y += Pared)
                DibujarPared(spriteBatch, x, y);

        // Las rocas que todavía no se rompieron (dos por columna)
        for (int i = 0; i < Columnas; i++)
        {
            if (_rota[i]) continue;

            for (int fila = 0; fila < 2; fila++)
                spriteBatch.Draw(_roca, new Rectangle(InicioRocas + i * TamanoRoca,
                    techo + fila * TamanoRoca, TamanoRoca, TamanoRoca), Color.White);
        }
    }

    // Un bloque de pared, usando uno de los tres dibujos según su posición
    private void DibujarPared(SpriteBatch spriteBatch, int x, int y)
    {
        Texture2D dibujo = _pisos[(x / Pared + y / Pared) % _pisos.Length];
        int alto = Pared;
        if (y + alto > Configuracion.YPiso - 2 * TamanoRoca && x >= InicioRocas && x < InicioRocas + Columnas * TamanoRoca)
            alto = Configuracion.YPiso - 2 * TamanoRoca - y;    // el techo termina justo donde empiezan las rocas

        spriteBatch.Draw(dibujo, new Rectangle(x, y, Pared, alto), _recortePared, Color.White);
    }
}
