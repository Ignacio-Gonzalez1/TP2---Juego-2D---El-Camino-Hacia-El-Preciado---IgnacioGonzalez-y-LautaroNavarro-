using Microsoft.Xna.Framework.Input;

namespace _1;

// Acá están juntos todos los números y las teclas del juego,
// así si querés cambiar algo (una tecla, la velocidad, etc.) lo tocás en un solo lugar.
public static class Configuracion
{
    // ---------- TECLAS ----------
    public const Keys TeclaIzquierda    = Keys.Left;
    public const Keys TeclaDerecha      = Keys.Right;
    public const Keys TeclaSaltar       = Keys.Up;
    public const Keys TeclaInteractuar  = Keys.C;             // casa, cueva y charla con Migue
    public const Keys TeclaAtacar       = Keys.LeftControl;   // pico: un golpe / pinchito: mantener y soltar
    public const Keys TeclaCambiarArma  = Keys.F;             // alterna entre el pico y el pinchito
    public const Keys TeclaUlti         = Keys.G;

    // Teclas de los menús
    public const Keys TeclaMenuArriba   = Keys.Up;
    public const Keys TeclaMenuAbajo    = Keys.Down;
    public const Keys TeclaConfirmar    = Keys.O;

    // ---------- FÍSICA ----------
    public const float VelocidadCaminar = 300f;
    public const float FuerzaSalto      = -650f;   // negativo porque "arriba" es Y más chico
    public const float Gravedad         = 1800f;

    // ---------- PANTALLA Y MUNDO ----------
    public const int AnchoPantalla = 800;
    public const int AltoPantalla  = 600;
    public const int AnchoMundo    = 3200;         // el mundo es más largo que la pantalla

    // ---------- PARTIDA ----------
    public const float DuracionPartida = 150f;     // 2,5 minutos en segundos (poné 10 para probar la derrota)

    // ---------- SUELO ----------
    // Son 3 filas de bloques: pasto, tierra y tierra oscura
    public const int TamanoBloque = 64;
    public const int YPiso        = AltoPantalla - 3 * TamanoBloque;   // acá se paran el jugador y los objetos

    // ---------- JUGADOR ----------
    public const int   AnchoJugador   = 40;        // caja de colisión
    public const int   AltoJugador    = 96;
    public const float CentroCuerpoX  = 60f;       // en qué x del dibujo (de 128 px) está el centro del cuerpo
    public const float TamanoFrame    = 128f;      // los dibujos son de 128x128 y los pies tocan el borde de abajo

    // Cuánto dura cada frame de las animaciones (caminar, golpe, pinchito)
    public const float TiempoFrame = 0.08f;

    // ---------- DASH (doble toque rápido en una flecha) ----------
    public const float TiempoDobleToque  = 0.25f;  // lo máximo que puede pasar entre los dos toques
    public const float VelocidadDash     = 1000f;
    public const float DuracionDash      = 0.25f;
    public const float EsperaDash        = 0.4f;   // hay que esperar un poco para hacer otro
    public const float IntervaloSombras  = 0.03f;  // cada cuánto deja una sombra
    public const float DuracionSombras   = 0.4f;   // cuánto tarda en desaparecer cada sombra

    // ---------- GOLPE DE PICO ----------
    public const int AlcanceGolpe = 70;            // hasta dónde llega el golpe delante del jugador

    // ---------- PINCHITO ----------
    // Cada TiempoPorNivel segundos que mantenés apretado, sube un nivel:
    // 1 gris, 2 rojo, 3 amarillo, 4 azul. Cuanto más nivel, más daño.
    public const float TiempoPorNivel = 0.5f;
    public static readonly int[] DanioPorNivel = { 10, 20, 40, 80 };
    public const float VelocidadPinchito = 700f;
    public const float EscalaPinchito    = 0.6f;

    // Dónde queda la mano cuando estira el brazo (medido desde el centro del cuerpo y desde los pies).
    // De ahí salen el pinchito y la ulti.
    public const float ManoX      = 59f;
    public const float ManoAltura = 84f;

    // ---------- ULTI ----------
    public const float EsperaUlti       = 600f;    // 10 minutos entre una ulti y la otra (poné 5 para probar)
    public const float TiempoFrameUlti  = 0.12f;
    public const int   FramesUlti       = 13;
    public const float EscalaUlti       = 2.5f;

    // El destello blanco arranca unos frames antes de que termine la animación
    public const int   FramesAntesDelDestello = 3;
    public const float DuracionDestello       = 2f;   // segundos en total
    public const float TiempoApagadoDestello  = 1f;   // el último segundo se va apagando

    // ---------- NPC ----------
    public const float VelocidadDesvanecerNpc = 0.5f; // 0.5 = tarda 2 segundos en desaparecer

    // ---------- ESCALA DE LA CASA Y LA CUEVA ----------
    public const float EscalaCasa  = 0.6f;
    public const float EscalaCueva = 0.8f;
}
