using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace _1;

public class Game1 : Game
{
    private enum Pantalla { Menu, Opciones, Jugando, Victoria, Derrota }

    private GraphicsDeviceManager _graficos;
    private SpriteBatch _spriteBatch;
    private Fuente _fuente;
    private Pantalla _pantalla = Pantalla.Menu;

    // --- Menús ---
    private Menu _menuPrincipal = new Menu(new[] { "Jugar", "Opciones", "Salir" });
    private Menu _menuOpciones = new Menu(new[] { "", "", "Volver" });   // los dos primeros textos se completan en ActualizarOpciones
    private Texture2D _fondoMenu;
    private Texture2D _titulo;

    // --- Opciones ---
    private readonly string[] _nombresTexto = { "Chico", "Normal", "Grande" };
    private readonly float[] _escalasTexto = { 0.8f, 1f, 1.2f };
    private int _tamanoTexto = 1;   // 0 = chico, 1 = normal, 2 = grande
    private int _volumen = 10;    // de 0 a 10

    // --- Juego ---
    private Rectangle _piso;
    private Escenario _escenario = new Escenario();
    private Camara _camara = new Camara();
    private Jugador _jugador;
    private Npc _npc;
    private Interactuable _casa;
    private Interactuable _cueva;
    private MundoCueva _mundoCueva = new MundoCueva();
    private bool _enCueva;                     // true = el jugador está adentro de la cueva

    // Mensaje temporal en pantalla (casa / cueva)
    private string _mensaje = "";
    private float _tiempoMensaje;

    // Segundos que quedan para llegar al objetivo
    private float _tiempoRestante;

    // --- Pantallas finales ---
    private Menu _menuFinal;
    private Texture2D _imagenVictoria;
    private Texture2D _imagenDerrota;

    public Game1()
    {
        _graficos = new GraphicsDeviceManager(this);
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        Window.Title = "El Camino Hacia El Preciado";

        _graficos.PreferredBackBufferWidth = Configuracion.AnchoPantalla;
        _graficos.PreferredBackBufferHeight = Configuracion.AltoPantalla;
        _graficos.ApplyChanges();

        // Piso: ocupa todo el ancho del mundo (solo sirve para las colisiones)
        _piso = new Rectangle(0, Configuracion.YPiso, Configuracion.AnchoMundo, 3 * Configuracion.TamanoBloque);

        base.Initialize();   // esto llama a LoadContent()
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Recursos.Iniciar(GraphicsDevice);
        _fuente = new Fuente();

        _fondoMenu = Recursos.Textura("menu_background");
        _titulo = Recursos.Textura("title");

        _imagenVictoria = Recursos.Textura("victoria");
        _imagenDerrota = Recursos.Textura("derrota");

        _escenario.Cargar();
        _mundoCueva.Cargar();

        // Casa (el tamaño sale del dibujo y se apoya en el piso)
        Texture2D texturaCasa = Recursos.Textura("house");
        int anchoCasa = (int)(texturaCasa.Width * Configuracion.EscalaCasa);
        int altoCasa = (int)(texturaCasa.Height * Configuracion.EscalaCasa);
        _casa = new Interactuable(new Rectangle(600, _piso.Top - altoCasa, anchoCasa, altoCasa), texturaCasa, EntrarCasa);

        // Cueva
        Texture2D texturaCueva = Recursos.Textura("cave");
        int anchoCueva = (int)(texturaCueva.Width * Configuracion.EscalaCueva);
        int altoCueva = (int)(texturaCueva.Height * Configuracion.EscalaCueva);
        _cueva = new Interactuable(new Rectangle(2500, _piso.Top - altoCueva, anchoCueva, altoCueva), texturaCueva, EntrarCueva);

        ReiniciarPartida();
    }

    // Deja todo como al principio: jugador, Migue, reloj, mensaje y cámara
    private void ReiniciarPartida()
    {
        _jugador = new Jugador(new Vector2(100, _piso.Top - Configuracion.AltoJugador));
        _jugador.Cargar();

        _npc = new Npc(new Rectangle(1500, _piso.Top - 100, 40, 100), distanciaCharla: 150);
        _npc.Cargar();

        _tiempoRestante = Configuracion.DuracionPartida;
        _enCueva = false;
        _mundoCueva.Reiniciar();
        _menuFinal = new Menu(new[] { "Jugar de nuevo", "Salir" });   // nuevo, así arranca marcado el primero
        _mensaje = "";
        _tiempoMensaje = 0f;
        _camara.Seguir(_jugador.Zona);
    }

    // =====================================================================
    //  UPDATE
    // =====================================================================
    protected override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        Entrada.Actualizar();

        if (_pantalla == Pantalla.Menu) ActualizarMenu();
        else if (_pantalla == Pantalla.Opciones) ActualizarOpciones();
        else if (_pantalla == Pantalla.Jugando) ActualizarJuego(dt);
        else ActualizarFinal();

        base.Update(gameTime);
    }

    private void ActualizarMenu()
    {
        int eleccion = _menuPrincipal.Actualizar();

        if (eleccion == 0) _pantalla = Pantalla.Jugando;
        else if (eleccion == 1) _pantalla = Pantalla.Opciones;
        else if (eleccion == 2) Exit();
    }

    private void ActualizarOpciones()
    {
        int eleccion = _menuOpciones.Actualizar();       // O
        int cambio = _menuOpciones.Cambio;         // izquierda = -1, derecha = 1

        // Opción 0: tamaño del texto
        if (_menuOpciones.Seleccionado == 0 && cambio != 0)
        {
            _tamanoTexto = Math.Clamp(_tamanoTexto + cambio, 0, _escalasTexto.Length - 1);
            _fuente.EscalaTexto = _escalasTexto[_tamanoTexto];
        }

        // Opción 1: volumen
        if (_menuOpciones.Seleccionado == 1 && cambio != 0)
        {
            _volumen = Math.Clamp(_volumen + cambio, 0, 10);
            SoundEffect.MasterVolume = _volumen / 10f;   // efectos de sonido
            MediaPlayer.Volume = _volumen / 10f;         // música
        }

        _menuOpciones.Textos[0] = "Texto: < " + _nombresTexto[_tamanoTexto] + " >";
        _menuOpciones.Textos[1] = "Volumen: < " + _volumen + " >";

        // Opción 2: volver
        if (eleccion == 2)
            _pantalla = Pantalla.Menu;
    }

    // Pantallas de victoria y derrota: jugar de nuevo o salir
    private void ActualizarFinal()
    {
        int eleccion = _menuFinal.Actualizar();

        if (eleccion == 0)
        {
            ReiniciarPartida();
            _pantalla = Pantalla.Jugando;
        }
        else if (eleccion == 1)
        {
            Exit();
        }
    }

    private void ActualizarJuego(float dt)
    {
        // Esc vuelve al menú (el juego queda como estaba)
        if (Entrada.RecienApretada(Keys.Escape))
        {
            _pantalla = Pantalla.Menu;
            return;
        }

        if (_enCueva)
            ActualizarCueva(dt);
        else
            ActualizarAfuera(dt);

        if (_tiempoMensaje > 0f)
        {
            _tiempoMensaje -= dt;
            if (_tiempoMensaje <= 0f) _mensaje = "";
        }

        // El reloj solo corre mientras se juega. Si llega a 0 y no ganaste, perdés
        _tiempoRestante -= dt;
        if (_tiempoRestante <= 0f && _pantalla == Pantalla.Jugando)
            _pantalla = Pantalla.Derrota;
    }

    // El mundo de afuera: Migue, la casa y la entrada de la cueva
    private void ActualizarAfuera(float dt)
    {
        // Si el NPC está hablando, el jugador no puede moverse ni atacar
        bool estabaHablando = _npc.EstaHablando;
        _npc.Actualizar(dt, _jugador);
        _jugador.PuedeControlar = !_npc.EstaHablando;

        _jugador.Actualizar(dt, _piso.Top);

        // La ulti mata todo lo que ve la cámara
        if (_jugador.UltiPego)
            MatarTodoEnPantalla();

        // La casa y la cueva no funcionan durante la charla
        if (!estabaHablando && !_npc.EstaHablando)
        {
            _casa.Actualizar(_jugador.Zona);
            _cueva.Actualizar(_jugador.Zona);
        }

        if (!_enCueva)
            _camara.Seguir(_jugador.Zona);
    }

    // Adentro de la cueva: romper todas las rocas es ganar
    private void ActualizarCueva(float dt)
    {
        _jugador.LimiteDerecho = _mundoCueva.LimiteDerecho;
        _jugador.Actualizar(dt, _piso.Top);

        if (_jugador.ZonaGolpe.HasValue)
            _mundoCueva.Golpear(_jugador.ZonaGolpe.Value);

        if (_mundoCueva.TodoRoto)
            _pantalla = Pantalla.Victoria;
    }

    private void MatarTodoEnPantalla()
    {
        // Zona que está viendo la cámara
        Rectangle zonaVisible = new Rectangle((int)_camara.Posicion.X, 0, Configuracion.AnchoPantalla, Configuracion.AltoPantalla);

        // TODO: cuando hagas los enemigos, matá a los que estén en 'zonaVisible'. Por ejemplo:
        // foreach (Enemigo enemigo in _enemigos)
        //     if (enemigo.Zona.Intersects(zonaVisible))
        //         enemigo.Matar();
    }

    private void EntrarCasa()
    {
        // TODO: lógica real de la casa
        _mensaje = "Entraste a la casa";
        _tiempoMensaje = 2f;
    }

    private void EntrarCueva()
    {
        // Pasa al mundo de la cueva, parado a la izquierda
        _enCueva = true;
        _jugador.Posicion = new Vector2(120, _piso.Top - Configuracion.AltoJugador);
        _jugador.Velocidad = Vector2.Zero;
        _jugador.LimiteIzquierdo = MundoCueva.Pared;
        _jugador.LimiteDerecho = _mundoCueva.LimiteDerecho;
        _jugador.Pinchitos.Clear();
        _mensaje = "Rompé las rocas con el pico";
        _tiempoMensaje = 4f;
    }

    // =====================================================================
    //  DRAW
    // =====================================================================
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        if (_pantalla == Pantalla.Jugando) DibujarJuego();
        else DibujarMenus();

        base.Draw(gameTime);
    }

    private void DibujarMenus()
    {
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        // Fondo estirado a toda la pantalla
        _spriteBatch.Draw(_fondoMenu, new Rectangle(0, 0, Configuracion.AnchoPantalla, Configuracion.AltoPantalla), Color.White);

        if (_pantalla == Pantalla.Menu)
        {
            // El título va sobre un panel claro para que se lea
            // Si el título es más ancho que 700, se achica sin deformarse
            float escalaTitulo = Math.Min(1f, 700f / _titulo.Width);
            int anchoTitulo = (int)(_titulo.Width * escalaTitulo);
            int altoTitulo = (int)(_titulo.Height * escalaTitulo);
            int xTitulo = (Configuracion.AnchoPantalla - anchoTitulo) / 2;

            _spriteBatch.Draw(Recursos.Pixel,
                new Rectangle(xTitulo - 20, 100, anchoTitulo + 40, altoTitulo + 40), Color.White * 0.7f);
            _spriteBatch.Draw(_titulo, new Rectangle(xTitulo, 120, anchoTitulo, altoTitulo), Color.White);

            _menuPrincipal.Dibujar(_spriteBatch, _fuente, 300);
        }
        else if (_pantalla == Pantalla.Opciones)
        {
            int finPanel = DibujarControles();
            _menuOpciones.Dibujar(_spriteBatch, _fuente, finPanel + 8);
        }
        else
        {
            DibujarFinal();
        }

        _spriteBatch.End();
    }

    // Fondo negro, la imagen del resultado arriba y los dos botones abajo
    private void DibujarFinal()
    {
        Texture2D imagen = _imagenVictoria;
        if (_pantalla == Pantalla.Derrota)
            imagen = _imagenDerrota;

        _spriteBatch.Draw(Recursos.Pixel, new Rectangle(0, 0, Configuracion.AnchoPantalla, Configuracion.AltoPantalla), Color.Black);
        _spriteBatch.Draw(imagen, new Rectangle(0, 0, 800, 450), Color.White);
        _menuFinal.Dibujar(_spriteBatch, _fuente, 450);
    }

    // Dibuja el cuadro con los controles y devuelve en qué altura termina
    private int DibujarControles()
    {
        string[] lineas =
        {
            Configuracion.TeclaIzquierda + " / " + Configuracion.TeclaDerecha + ": moverse, " + Configuracion.TeclaSaltar + ": saltar",
            Configuracion.TeclaInteractuar + ": interactuar (casa, cueva, charla)",
            Configuracion.TeclaCambiarArma + ": cambiar arma (pico / pinchito)",
            Configuracion.TeclaAtacar + ": atacar (pinchito: mantener)",
            Configuracion.TeclaUlti + ": ulti (cada 10 minutos)",
            "Doble toque " + Configuracion.TeclaIzquierda + " / " + Configuracion.TeclaDerecha + ": dash",
            "Opciones: " + Configuracion.TeclaIzquierda + " / " + Configuracion.TeclaDerecha + " cambian el valor",
            "Esc: volver al menú"
        };

        // El alto del cuadro depende del tamaño del texto
        float altoTitulo = _fuente.Medir("A", 2f).Y;
        float altoLinea = _fuente.Medir("A", 1.1f).Y + 6;
        int arriba = 10;
        int altoPanel = (int)(20 + altoTitulo + 10 + lineas.Length * altoLinea + 15);

        _spriteBatch.Draw(Recursos.Pixel, new Rectangle(20, arriba, 760, altoPanel), Color.White * 0.8f);
        _fuente.Dibujar(_spriteBatch, "CONTROLES", new Vector2(40, arriba + 20), Color.Black, 2f);

        float y = arriba + 20 + altoTitulo + 10;
        foreach (string linea in lineas)
        {
            _fuente.Dibujar(_spriteBatch, linea, new Vector2(40, y), Color.Black, 1.1f);
            y += altoLinea;
        }

        return arriba + altoPanel;
    }

    private void DibujarJuego()
    {
        if (_enCueva)
        {
            // La cueva ocupa una sola pantalla: no usa cámara
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            _mundoCueva.Dibujar(_spriteBatch);
            _jugador.Dibujar(_spriteBatch);
            _spriteBatch.End();
        }
        else
        {
            // 1) Fondo (sin cámara; lo lejano se mueve más lento)
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            _escenario.DibujarFondo(_spriteBatch, _camara.Posicion.X);
            _spriteBatch.End();

            // 2) Mundo (con cámara)
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _camara.Transformacion);

            _escenario.DibujarSuelo(_spriteBatch);
            _casa.Dibujar(_spriteBatch);
            _cueva.Dibujar(_spriteBatch);
            _npc.Dibujar(_spriteBatch);
            _jugador.Dibujar(_spriteBatch);

            _spriteBatch.End();
        }

        // 3) Pantalla (fija, sin cámara)
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        _fuente.Dibujar(_spriteBatch, _mensaje, new Vector2(20, 20), Color.White);

        // Reloj en formato minutos:segundos, arriba a la derecha
        int segundos = (int)Math.Ceiling(_tiempoRestante);
        string reloj = (segundos / 60) + ":" + (segundos % 60).ToString("00");
        _fuente.Dibujar(_spriteBatch, reloj, new Vector2(Configuracion.AnchoPantalla - 160, 20), _enCueva ? Color.White : Color.Black, 2f);

        _npc.DibujarDialogo(_spriteBatch, _fuente);

        // Destello blanco de la ulti: tapa toda la pantalla
        _spriteBatch.Draw(Recursos.Pixel, new Rectangle(0, 0, Configuracion.AnchoPantalla, Configuracion.AltoPantalla),
            Color.White * _jugador.OpacidadDestello);

        _spriteBatch.End();
    }
}
