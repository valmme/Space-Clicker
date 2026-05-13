using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;

namespace raylib_clicker.Entity;

public class Background
{
    public Rectangle source;
    public Rectangle dest;
    public Rectangle dest2;
    public Vector2 origin;

    public int size = 5;

    public Texture2D texture = LoadTexture("Assets/space.png");

    public Background()
    {
        this.source = new Rectangle(Vector2.Zero, new Vector2(this.texture.Width, this.texture.Height));
        this.dest = new Rectangle(
            new Vector2(800 / 2 - texture.Width * this.size / 2, 600 / 2 - texture.Height * this.size / 2),
            new Vector2(texture.Width * this.size, texture.Height * this.size));
        
        this.dest2 = new Rectangle(
            new Vector2(800 / 2 - texture.Width * this.size / 2 + 900, 600 / 2 - texture.Height * this.size / 2),
            new Vector2(texture.Width * this.size, texture.Height * this.size));
        this.origin = new Vector2(0, 0);
    }

    public void Draw()
    {
        DrawTexturePro(this.texture, this.source, this.dest, this.origin, 0, Color.White);
        DrawTexturePro(this.texture, this.source, this.dest2, this.origin, 0, Color.White);
    }
}