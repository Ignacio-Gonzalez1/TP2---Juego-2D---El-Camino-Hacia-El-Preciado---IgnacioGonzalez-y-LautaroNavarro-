using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

// Algo del mundo con lo que interactuás parándote encima y apretando la tecla de interactuar.
// Lo usamos para la casa y la cueva.
public class Interactuable
{
    private readonly Rectangle _zona;
    private readonly Texture2D _textura;
    private readonly Action _alInteractuar;     // lo que pasa cuando interactuás

    public Interactuable(Rectangle zona, Texture2D textura, Action alInteractuar)
    {
        _zona = zona;
        _textura = textura;
        _alInteractuar = alInteractuar;
    }

    public void Actualizar(Rectangle jugador)
    {
        if (jugador.Intersects(_zona) && Entrada.RecienApretada(Configuracion.TeclaInteractuar))
            _alInteractuar();
    }

    public void Dibujar(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_textura, _zona, Color.White);
    }
}
