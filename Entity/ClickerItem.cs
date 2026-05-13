using System.Data;
using System.Diagnostics;
using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using System.Reflection.Metadata;

namespace raylib_clicker.Entity;

public class ClickerItem
{
    public Texture2D texture;

    public Rectangle source;
    public Rectangle dest;
    public Rectangle lineRec;
    
    public Color color1;
    public Color color2;
    public Color tipColor = Color.White;
    public float fullColor = 250f;
    
    public int score = 0;
    public int changePos = 0;
    public float size = 8;

    public List<int> purchasedPlanets = new List<int>();
    public Dictionary<int, bool> collisionPlanets = new Dictionary<int, bool> { { 0, false }, { 1, false }, { 2, false } };
    
    public bool pressed = false;

    
    public ClickerItem()
    {

        this.texture = LoadTexture("Assets/sun.png"); this.color1 = Color.Yellow with {A = 100}; this.color2 = Color.Blank; 

        this.source = new Rectangle(Vector2.Zero, new Vector2(16, 16));
        this.dest = new Rectangle(new Vector2(GetScreenWidth() / 2 - 16 * size / 2, GetScreenHeight() / 2 - 16 * size / 2), new Vector2(16 * size, 16 * size));
        this.lineRec = new Rectangle(new Vector2(this.dest.X + 70, this.dest.Y + 280), new Vector2(1, 70));
    }

    public void Draw()
    {        
        if (IsMouseButtonPressed(MouseButton.Left) && CheckCollisionPointRec(GetMousePosition(), this.dest))
        {
            this.pressed = true;
            this.score++;
        }

        if (IsMouseButtonReleased(MouseButton.Left)) this.pressed = false;

        if (this.pressed) this.source.Position = new Vector2(17, 0);
        else this.source.Position = Vector2.Zero;

        DrawCircleGradient((int)this.dest.X + 64, (int)this.dest.Y + 64, 80, this.color1, this.color2);
        DrawTexturePro(this.texture, this.source, this.dest, Vector2.Zero, 0, Color.White);
        
        DrawCircleLines((int)this.dest.X + 64, (int)this.dest.Y + 64, 250, Color.White);
        
        DrawText($"Click the Sun to farm", 290, 410, 20, this.tipColor);
        
        if (this.score > 0 && this.fullColor > 0) this.fullColor -= (float)GetFrameTime() * 150; this.tipColor = Color.White with { A = (byte)fullColor };
        
        if (this.score > 9 && this.score < 100) this.changePos = 2;
        if (this.score > 99 && this.score < 1000) this.changePos = 5;
        
        DrawRectanglePro(this.lineRec, Vector2.Zero, 0, Color.White);
        this.DrawSolarSystem();
    }


    public void DrawSolarSystem()
    {
        if (this.purchasedPlanets.Contains(0)) this.DrawPlanet("earth", 0.6f, 1, 0);
        if (this.purchasedPlanets.Contains(1)) this.DrawPlanet("mars", 0.5f, 1, 1);
        if (this.purchasedPlanets.Contains(2)) this.DrawPlanet("uranus", 0.3f, 2, 2);
    }


    public void DrawPlanet(string title, float speed, int scoreDrop, int id)
    {
        if (purchasedPlanets.Contains(3)) speed += (float)(speed * 0.5);
        double x = this.dest.X + Math.Cos(GetTime() * speed) * 240 + 30;
        double y = this.dest.Y + Math.Sin(GetTime() * speed) * 240 + 30;

        Rectangle planetSource = new Rectangle(Vector2.Zero, new Vector2(16, 16));
        Rectangle planetDest = new Rectangle(new Vector2((float)x, (float)y), new Vector2(70, 70));
        
        DrawTexturePro(LoadTexture($"Assets/{title}.png"), planetSource, planetDest, Vector2.Zero, 0, Color.White);
        
        if (CheckCollisionRecs(this.lineRec, planetDest) && !this.collisionPlanets[id])
        {
            this.score += scoreDrop;
            this.collisionPlanets[id] = true;
        }
        
        if (!CheckCollisionRecs(this.lineRec, planetDest) && this.collisionPlanets[id]) this.collisionPlanets[id] = false;
    }

}