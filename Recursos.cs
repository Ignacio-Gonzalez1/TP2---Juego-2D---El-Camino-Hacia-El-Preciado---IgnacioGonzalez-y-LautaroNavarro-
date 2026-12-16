using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace _1;

// Carga las imágenes (.png)que están en la carpeta "Assets".
// Ejemplo: Recursos.Textura("casa") carga Assets/casa.png
public static class Recursos
{
    private static GraphicsDevice _dispositivo;

    // Una textura blanca de 1x1 píxel. Estirada y pintada sirve para dibujar rectángulos de colores.
    public static Texture2D Pixel { get; private set; }

    // Hay que llamarlo una sola vez, al principio de LoadContent
    public static void Iniciar(GraphicsDevice dispositivo)
    {
        _dispositivo = dispositivo;

        Pixel = new Texture2D(dispositivo, 1, 1);
        Pixel.SetData(new[] { Color.White });
    }

    public static Texture2D Textura(string nombre)
    {
        string ruta = Path.Combine(AppContext.BaseDirectory, "Assets", nombre + ".png");

        Texture2D textura;
        using (FileStream archivo = File.OpenRead(ruta))
            textura = Texture2D.FromStream(_dispositivo, archivo);

        // MonoGame espera los colores ya multiplicados por la transparencia
        // (si no, las imágenes se ven con bordes raros)
        Color[] colores = new Color[textura.Width * textura.Height];
        textura.GetData(colores);
        for (int i = 0; i < colores.Length; i++)
            colores[i] = Color.FromNonPremultiplied(colores[i].R, colores[i].G, colores[i].B, colores[i].A);
        textura.SetData(colores);

        return textura;
    }
}
