using System.Diagnostics;
using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using System.Runtime.CompilerServices;


namespace raylib_clicker.Entity;

public class ShopButton
{
    public Rectangle rec = new Rectangle(new Vector2(680, 10), new Vector2(110, 40));
    public bool shopOpen = false;
    public Shop shop = new Shop();

    public Color color = Color.White;
    public int score;


    
    public void Draw()
    {
        shop.score = this.score;
        this.score = shop.score;
        
        if (CheckCollisionPointRec(GetMousePosition(), this.rec))
        {
            if (IsMouseButtonPressed(MouseButton.Left))
            {
                this.shopOpen = true;
                shop.open = true;
            }
            this.color = Color.Gray;
            DrawRectanglePro(rec, Vector2.Zero, 0, Color.Black with {A = 150});
        }

        else this.color = Color.White;

        if (!shop.open) this.shopOpen = false;
        if (this.shopOpen) { this.shop.Draw(); }
        
        DrawRectangleLinesEx(rec, 2, this.color);
        DrawText("SHOP", (int)rec.X + 29, (int)rec.Y + 11, 20, this.color);
    }
}