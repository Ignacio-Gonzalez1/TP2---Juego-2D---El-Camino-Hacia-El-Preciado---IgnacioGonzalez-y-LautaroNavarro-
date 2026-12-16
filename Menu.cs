using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

/// <summary>
/// Lista de botones (uno debajo del otro). Se elige con las teclas de arriba/abajo y se confirma con Enter.
/// </summary>
public class Menu
{
    public string[] Textos;      // el texto de cada botón (se puede cambiar)
    private int _seleccionado;

    public int Seleccionado => _seleccionado;     // botón que está marcado
    public int Cambio { get; private set; }       // -1 si se apretó izquierda, 1 si derecha (para cambiar valores)

    public Menu(string[] textos)
    {
        Textos = textos;
    }

    // Devuelve el número del botón confirmado, o -1 si no se confirmó ninguno
    public int Actualizar()
    {
        Cambio = 0;
        if (Entrada.RecienApretada(Configuracion.TeclaIzquierda)) Cambio = -1;
        if (Entrada.RecienApretada(Configuracion.TeclaDerecha))   Cambio = 1;

        if (Entrada.RecienApretada(Configuracion.TeclaMenuArriba))
            _seleccionado = (_seleccionado + Textos.Length - 1) % Textos.Length;

        if (Entrada.RecienApretada(Configuracion.TeclaMenuAbajo))
            _seleccionado = (_seleccionado + 1) % Textos.Length;

        if (Entrada.RecienApretada(Configuracion.TeclaConfirmar))
            return _seleccionado;

        return -1;
    }

    public void Dibujar(SpriteBatch spriteBatch, Fuente fuente, int yPrimerBoton)
    {
        for (int i = 0; i < Textos.Length; i++)
        {
            Rectangle boton = new Rectangle(Configuracion.AnchoPantalla / 2 - 300, yPrimerBoton + i * 75, 600, 60);

            // Borde amarillo si está seleccionado, negro si no
            Color borde = (i == _seleccionado) ? Color.Yellow : Color.Black;
            spriteBatch.Draw(Recursos.Pixel, boton, borde);
            spriteBatch.Draw(Recursos.Pixel,
                new Rectangle(boton.X + 4, boton.Y + 4, boton.Width - 8, boton.Height - 8), Color.White * 0.85f);

            // Texto centrado en el botón
            Vector2 tamano = fuente.Medir(Textos[i], 1.6f);
            fuente.Dibujar(spriteBatch, Textos[i],
                new Vector2(boton.Center.X - tamano.X / 2f, boton.Center.Y - tamano.Y / 2f), Color.Black, 1.6f);
        }
    }
}
