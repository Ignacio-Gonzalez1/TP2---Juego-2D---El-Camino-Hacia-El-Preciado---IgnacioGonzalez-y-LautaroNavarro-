using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

public class Jugador
{
    // En qué está el jugador en cada momento. Solo puede estar en una de estas cosas a la vez.
    private enum Estado
    {
        Normal,     // quieto, caminando o saltando
        Golpe,      // dando un golpe con el pico
        Cargando,   // cargando el pinchito
        Ulti,       // lanzando la ulti
        Dash        // paso rápido
    }

    // Cada sombra que va quedando atrás durante el dash (el efecto "Sandevistan")
    private class Sombra
    {
        public Animacion Animacion;
        public int Frame;
        public Vector2 Pies;
        public bool Espejar;
        public float Vida;        // segundos que le quedan antes de desaparecer
        public Color Color;

        public void Dibujar(SpriteBatch spriteBatch)
        {
            // Cuanto menos vida le queda, más transparente se ve
            float opacidad = 0.6f * Vida / Configuracion.DuracionSombras;

            ReproductorAnimacion.DibujarFrame(spriteBatch, Animacion, Frame, Pies,
                new Vector2(Configuracion.CentroCuerpoX, Configuracion.TamanoFrame), 1f, Espejar, Color * opacidad);
        }
    }

    // ---------- LO QUE VE EL RESTO DEL JUEGO ----------
    public Vector2 Posicion;       // esquina de arriba a la izquierda de la caja de colisión
    public Vector2 Velocidad;

    // Si es false, el jugador no se mueve ni ataca (por ejemplo mientras habla con Migue)
    public bool PuedeControlar { get; set; } = true;

    // Bordes hasta donde puede caminar (cambian dentro de la cueva)
    public int LimiteIzquierdo { get; set; } = 0;
    public int LimiteDerecho { get; set; } = Configuracion.AnchoMundo;

    public Rectangle Zona =>
        new Rectangle((int)Posicion.X, (int)Posicion.Y, Configuracion.AnchoJugador, Configuracion.AltoJugador);

    // Los pinchitos que están volando (para chequear si le pegan a un enemigo)
    public List<Pinchito> Pinchitos { get; } = new List<Pinchito>();

    // La zona que daña el golpe de pico. Es null cuando no está golpeando
    public Rectangle? ZonaGolpe
    {
        get
        {
            // El golpe pega recién en el segundo frame de la animación
            if (_estado != Estado.Golpe || _cuerpo.NumeroFrame != 1) return null;

            int x = _mirandoDerecha ? Zona.Right : Zona.Left - Configuracion.AlcanceGolpe;
            return new Rectangle(x, Zona.Top, Configuracion.AlcanceGolpe, Zona.Height);
        }
    }

    // Es true UN solo frame: justo cuando la pantalla queda toda blanca. Ahí se mata todo.
    public bool UltiPego { get; private set; }

    // Qué tan blanca está la pantalla por el destello: 0 = nada, 1 = todo blanco
    public float OpacidadDestello
    {
        get
        {
            if (!_destellando) return 0f;

            float tiempoDeSubida = 2 * Configuracion.TiempoFrameUlti;     // llega al blanco total en 2 frames
            float subiendo = _tiempoDestello / tiempoDeSubida;
            float bajando = (Configuracion.DuracionDestello - _tiempoDestello) / Configuracion.TiempoApagadoDestello;

            return MathHelper.Clamp(Math.Min(subiendo, bajando), 0f, 1f);
        }
    }

    // Cuántos segundos faltan para poder usar la ulti otra vez (0 = ya está lista)
    public float SegundosParaUlti => _esperaUlti;

    // ---------- COSAS INTERNAS ----------
    private Estado _estado = Estado.Normal;
    private bool _mirandoDerecha = true;
    private bool _enElPiso;
    private bool _usandoPico = true;         // true = pico, false = pinchito
    private float _tiempoCarga;              // cuánto lleva apretada la tecla de atacar con el pinchito
    private float _esperaUlti;               // empieza en 0, o sea que la ulti está lista de entrada
    private bool _destellando;
    private float _tiempoDestello;

    // Para el dash
    private float _tiempo;                   // tiempo total del juego, para medir el doble toque
    private float _ultimoToqueIzquierda = -100f;
    private float _ultimoToqueDerecha = -100f;
    private int _direccionDash;              // -1 = izquierda, 1 = derecha
    private float _tiempoDash;
    private float _esperaDash;
    private float _tiempoParaSombra;
    private int _cantidadSombras;
    private readonly List<Sombra> _sombras = new List<Sombra>();

    private readonly ReproductorAnimacion _cuerpo = new ReproductorAnimacion();           // el personaje
    private readonly ReproductorAnimacion _pinchitoEnMano = new ReproductorAnimacion();   // el pinchito que se ve en la mano al cargar
    private readonly ReproductorAnimacion _animacionUlti = new ReproductorAnimacion();    // la lucecita

    private Animacion _quietoDerecha, _quietoIzquierda, _quietoPico;
    private Animacion _caminaDerecha, _caminaIzquierda;
    private Animacion _golpe, _lanzar, _ulti;
    private readonly Animacion[] _pinchitos = new Animacion[Configuracion.DanioPorNivel.Length];

    // De acá salen el pinchito y la ulti: es la mano con el brazo estirado
    private Vector2 PosicionMano => new Vector2(
        Zona.Center.X + (_mirandoDerecha ? 1 : -1) * Configuracion.ManoX,
        Zona.Bottom - Configuracion.ManoAltura);

    // Nivel de carga del pinchito: va de 1 hasta el máximo (4)
    private int NivelCarga =>
        Math.Min(_pinchitos.Length, 1 + (int)(_tiempoCarga / Configuracion.TiempoPorNivel));

    public Jugador(Vector2 posicionInicial)
    {
        Posicion = posicionInicial;
    }

    // Se llama desde LoadContent de Game1
    public void Cargar()
    {
        _quietoDerecha = new Animacion(Recursos.Textura("jugador_quieto_derecha"), 1);
        _quietoIzquierda = new Animacion(Recursos.Textura("jugador_quieto_izquierda"), 1);
        _quietoPico = new Animacion(Recursos.Textura("jugador_quieto_pico"), 1, espejarAlMirarIzquierda: true);

        _caminaDerecha = new Animacion(Recursos.Textura("jugador_camina_derecha"), 8, Configuracion.TiempoFrame);
        _caminaIzquierda = new Animacion(Recursos.Textura("jugador_camina_izquierda"), 8, Configuracion.TiempoFrame);

        // Golpe: primero levanta el pico y después lo baja (el daño se hace en el segundo frame)
        _golpe = new Animacion(Recursos.Textura("jugador_golpe"), 2, Configuracion.TiempoFrame,
            repetir: false, espejarAlMirarIzquierda: true);

        // Brazo estirado: se usa para cargar el pinchito y para la ulti
        _lanzar = new Animacion(Recursos.Textura("jugador_lanzar"), 1, espejarAlMirarIzquierda: true);

        // Un pinchito por cada nivel: pinchito_1 (gris), 2 (rojo), 3 (amarillo) y 4 (azul)
        for (int i = 0; i < _pinchitos.Length; i++)
        {
            _pinchitos[i] = new Animacion(Recursos.Textura("pinchito_" + (i + 1)), 3,
                Configuracion.TiempoFrame, espejarAlMirarIzquierda: true);
        }

        _ulti = new Animacion(Recursos.Textura("ulti_lucecita"), Configuracion.FramesUlti,
            Configuracion.TiempoFrameUlti, repetir: false, espejarAlMirarIzquierda: true);

        _cuerpo.Reproducir(_quietoDerecha);
    }

    // Migue lo usa para dejar quieto al jugador cuando empieza la charla
    public void FrenarHorizontal() => Velocidad.X = 0f;

    // yPiso = la altura (y) donde está el piso
    public void Actualizar(float dt, int yPiso)
    {
        if (_esperaUlti > 0f) _esperaUlti -= dt;

        ActualizarDash(dt);
        ActualizarAtaques(dt);
        ActualizarMovimiento(dt, yPiso);
        ActualizarAnimacion(dt);
        ActualizarDestello(dt);

        foreach (Pinchito pinchito in Pinchitos)
            pinchito.Actualizar(dt);
        Pinchitos.RemoveAll(pinchito => !pinchito.Vivo);
    }

    // ---------------------------------------------------------------------
    //  DASH: apretar dos veces seguidas y rápido la misma flecha
    // ---------------------------------------------------------------------
    private void ActualizarDash(float dt)
    {
        _tiempo += dt;
        if (_esperaDash > 0f) _esperaDash -= dt;

        if (_estado == Estado.Normal && PuedeControlar && _esperaDash <= 0f)
        {
            // Si es el segundo toque y llegó rápido, hacemos el dash. Si no, guardamos cuándo fue el toque.
            if (Entrada.RecienApretada(Configuracion.TeclaIzquierda))
            {
                if (_tiempo - _ultimoToqueIzquierda <= Configuracion.TiempoDobleToque) ComenzarDash(-1);
                else _ultimoToqueIzquierda = _tiempo;
            }

            if (Entrada.RecienApretada(Configuracion.TeclaDerecha))
            {
                if (_tiempo - _ultimoToqueDerecha <= Configuracion.TiempoDobleToque) ComenzarDash(1);
                else _ultimoToqueDerecha = _tiempo;
            }
        }

        if (_estado == Estado.Dash)
        {
            _tiempoDash -= dt;
            _tiempoParaSombra -= dt;

            // Cada tanto deja una sombra (celeste o rosa) en el lugar donde está
            if (_tiempoParaSombra <= 0f)
            {
                _tiempoParaSombra = Configuracion.IntervaloSombras;
                AgregarSombra();
            }

            // Termina cuando se acaba el tiempo (o si empieza una charla)
            if (_tiempoDash <= 0f || !PuedeControlar)
            {
                _estado = Estado.Normal;
                _esperaDash = Configuracion.EsperaDash;
            }
        }

        // Las sombras se van apagando hasta desaparecer
        foreach (Sombra sombra in _sombras)
            sombra.Vida -= dt;
        _sombras.RemoveAll(sombra => sombra.Vida <= 0f);
    }

    private void ComenzarDash(int direccion)
    {
        _estado = Estado.Dash;
        _direccionDash = direccion;
        _tiempoDash = Configuracion.DuracionDash;
        _tiempoParaSombra = 0f;
        _mirandoDerecha = direccion > 0;

        // Reiniciamos los toques para que un tercer toque no empiece otro dash enseguida
        _ultimoToqueIzquierda = -100f;
        _ultimoToqueDerecha = -100f;
    }

    private void AgregarSombra()
    {
        _cantidadSombras++;

        _sombras.Add(new Sombra
        {
            Animacion = _cuerpo.Actual,
            Frame = _cuerpo.NumeroFrame,
            Pies = new Vector2(Zona.Center.X, Zona.Bottom),
            Espejar = !_mirandoDerecha && _cuerpo.Actual.EspejarAlMirarIzquierda,
            Vida = Configuracion.DuracionSombras,

            // Una celeste, una rosa, una celeste, una rosa...
            Color = (_cantidadSombras % 2 == 0) ? new Color(0, 255, 255) : new Color(255, 0, 200)
        });
    }

    // ---------------------------------------------------------------------
    //  ATAQUES
    // ---------------------------------------------------------------------
    private void ActualizarAtaques(float dt)
    {
        if (_estado == Estado.Normal)
        {
            if (!PuedeControlar) return;

            if (Entrada.RecienApretada(Configuracion.TeclaCambiarArma))
                _usandoPico = !_usandoPico;

            if (Entrada.RecienApretada(Configuracion.TeclaUlti) && _esperaUlti <= 0f)
            {
                ComenzarUlti();
            }
            else if (Entrada.RecienApretada(Configuracion.TeclaAtacar))
            {
                if (_usandoPico)
                {
                    _estado = Estado.Golpe;
                    _cuerpo.Reproducir(_golpe, reiniciar: true);
                }
                else
                {
                    _estado = Estado.Cargando;
                    _tiempoCarga = 0f;
                }
            }
        }
        else if (_estado == Estado.Golpe)
        {
            if (_cuerpo.Terminada) _estado = Estado.Normal;
        }
        else if (_estado == Estado.Cargando)
        {
            _tiempoCarga += dt;

            if (!PuedeControlar)
                _estado = Estado.Normal;                              // si empieza una charla, se cancela la carga
            else if (!Entrada.Apretada(Configuracion.TeclaAtacar))
                LanzarPinchito();                                     // al soltar la tecla, sale el pinchito
        }
        else if (_estado == Estado.Ulti)
        {
            if (_animacionUlti.Terminada) _estado = Estado.Normal;
        }
    }

    private void ComenzarUlti()
    {
        _estado = Estado.Ulti;
        _animacionUlti.Reproducir(_ulti, reiniciar: true);
        _esperaUlti = Configuracion.EsperaUlti;    // la espera se cuenta desde que la lanzás
        Velocidad.X = 0f;
    }

    private void LanzarPinchito()
    {
        int nivel = NivelCarga;
        int danio = Configuracion.DanioPorNivel[nivel - 1];

        Pinchitos.Add(new Pinchito(_pinchitos[nivel - 1], PosicionMano, _mirandoDerecha, danio));

        _estado = Estado.Normal;
        _tiempoCarga = 0f;
    }

    // El destello blanco de la ulti
    private void ActualizarDestello(float dt)
    {
        UltiPego = false;

        // Arranca unos frames antes de que termine la animación de la ulti
        if (_estado == Estado.Ulti && !_destellando
            && _animacionUlti.NumeroFrame >= Configuracion.FramesUlti - Configuracion.FramesAntesDelDestello)
        {
            _destellando = true;
            _tiempoDestello = 0f;
        }

        if (!_destellando) return;

        float tiempoDeSubida = 2 * Configuracion.TiempoFrameUlti;
        float antes = _tiempoDestello;
        _tiempoDestello += dt;

        // Justo cuando la pantalla llega a blanco total, avisamos para matar todo
        if (antes < tiempoDeSubida && _tiempoDestello >= tiempoDeSubida)
            UltiPego = true;

        if (_tiempoDestello >= Configuracion.DuracionDestello)
            _destellando = false;
    }

    // ---------------------------------------------------------------------
    //  MOVIMIENTO
    // ---------------------------------------------------------------------
    private void ActualizarMovimiento(float dt, int yPiso)
    {
        // Solo camina y salta si no está atacando ni hablando con Migue
        bool puedeCaminar = PuedeControlar && _estado == Estado.Normal;

        float direccion = 0f;
        if (puedeCaminar && Entrada.Apretada(Configuracion.TeclaIzquierda)) direccion -= 1f;
        if (puedeCaminar && Entrada.Apretada(Configuracion.TeclaDerecha)) direccion += 1f;

        Velocidad.X = direccion * Configuracion.VelocidadCaminar;

        // En el dash la velocidad es otra
        if (_estado == Estado.Dash)
            Velocidad.X = _direccionDash * Configuracion.VelocidadDash;

        if (direccion > 0) _mirandoDerecha = true;
        if (direccion < 0) _mirandoDerecha = false;

        // Salto: solo si está apoyado en el piso
        if (puedeCaminar && _enElPiso && Entrada.RecienApretada(Configuracion.TeclaSaltar))
        {
            Velocidad.Y = Configuracion.FuerzaSalto;
            _enElPiso = false;
        }

        Velocidad.Y += Configuracion.Gravedad * dt;
        Posicion += Velocidad * dt;

        // Si se hundió en el piso, lo volvemos a poner arriba
        float yMaxima = yPiso - Configuracion.AltoJugador;
        if (Posicion.Y >= yMaxima)
        {
            Posicion.Y = yMaxima;
            Velocidad.Y = 0f;
            _enElPiso = true;
        }
        else
        {
            _enElPiso = false;
        }

        // No puede salirse de los bordes del mundo
        Posicion.X = MathHelper.Clamp(Posicion.X, LimiteIzquierdo, LimiteDerecho - Configuracion.AnchoJugador);
    }

    // ---------------------------------------------------------------------
    //  ANIMACIONES
    // ---------------------------------------------------------------------
    private void ActualizarAnimacion(float dt)
    {
        if (_estado == Estado.Cargando || _estado == Estado.Ulti)
        {
            _cuerpo.Reproducir(_lanzar);
        }
        else if (_estado == Estado.Dash)
        {
            _cuerpo.Reproducir(_direccionDash > 0 ? _caminaDerecha : _caminaIzquierda);
        }
        else if (_estado == Estado.Normal)
        {
            if (Velocidad.X > 0) _cuerpo.Reproducir(_caminaDerecha);
            else if (Velocidad.X < 0) _cuerpo.Reproducir(_caminaIzquierda);
            else if (_usandoPico) _cuerpo.Reproducir(_quietoPico);
            else _cuerpo.Reproducir(_mirandoDerecha ? _quietoDerecha : _quietoIzquierda);
        }
        // Si está dando un golpe, la animación ya empezó en ActualizarAtaques

        _cuerpo.Actualizar(dt);

        if (_estado == Estado.Cargando)
        {
            _pinchitoEnMano.Reproducir(_pinchitos[NivelCarga - 1]);   // cambia de color cuando sube de nivel
            _pinchitoEnMano.Actualizar(dt);
        }

        if (_estado == Estado.Ulti)
            _animacionUlti.Actualizar(dt);
    }

    public void Dibujar(SpriteBatch spriteBatch)
    {
        foreach (Pinchito pinchito in Pinchitos)
            pinchito.Dibujar(spriteBatch);

        // Las sombras del dash van detrás del personaje
        foreach (Sombra sombra in _sombras)
            sombra.Dibujar(spriteBatch);

        // Los pies del dibujo se apoyan en la parte de abajo de la caja de colisión
        Vector2 pies = new Vector2(Zona.Center.X, Zona.Bottom);
        bool espejar = !_mirandoDerecha && _cuerpo.Actual.EspejarAlMirarIzquierda;

        _cuerpo.Dibujar(spriteBatch, pies,
            new Vector2(Configuracion.CentroCuerpoX, Configuracion.TamanoFrame), 1f, espejar, Color.White);

        // Mientras carga, se ve el pinchito en la mano
        if (_estado == Estado.Cargando)
        {
            Animacion pinchito = _pinchitos[NivelCarga - 1];

            _pinchitoEnMano.Dibujar(spriteBatch, PosicionMano, new Vector2(0, pinchito.AltoFrame / 2f),
                Configuracion.EscalaPinchito, !_mirandoDerecha, Color.White);
        }

        // La lucecita sale de la mano. El centro de su dibujo (58, 58) se apoya justo en la mano.
        if (_estado == Estado.Ulti)
        {
            _animacionUlti.Dibujar(spriteBatch, PosicionMano, new Vector2(58f, 58f),
                Configuracion.EscalaUlti, !_mirandoDerecha, Color.White);
        }
    }
}
