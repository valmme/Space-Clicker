using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;

namespace raylib_clicker.Entity;

public class Shop
{
    public Rectangle backBtn = new Rectangle(new Vector2(910, 10), new Vector2(140, 40));
    public Rectangle backBtnCollision = new Rectangle(new Vector2(10, 10), new Vector2(140, 40));

    public Rectangle shopUI = new Rectangle(new Vector2(910, 60), new Vector2(710, 525));
    
    public Color color;
    public List<Color> colors = new List<Color>{Color.White, Color.SkyBlue, Color.Green, Color.Red, Color.Yellow, Color.Orange, Color.Magenta};
    public Color colorText = Color.White;
    public bool open = false;

    public Random rand = new Random();
    public int timer = 0;
    public double endTime = 0;

    public int score = 0;
    
    public Dictionary<int, bool> boughtItems = new Dictionary<int, bool>
    {
        {0, false},
        {1, false},
        {2, false},
        {3, false}
    };  
    
    
    public void Draw()
    { 
        if (this.open)
        {
            this.DrawBackSystem();
            this.DrawShopUI();
        }
    }

    
    public void DrawBackSystem()
    {
        if (CheckCollisionPointRec(GetMousePosition(), this.backBtnCollision))
        {
            if (IsMouseButtonPressed(MouseButton.Left)) this.open = false;

            this.color = Color.Gray;
            DrawRectanglePro(this.backBtn, Vector2.Zero, 0, Color.Black with { A = 150 });
        }
        else this.color = Color.White;

        DrawRectangleLinesEx(this.backBtn, 2, this.color);
        DrawText("<- BACK", 940, 20, 20, this.color);
    }


    public void DrawShopUI()
    {
        DrawRectanglePro(this.shopUI, Vector2.Zero, 0, Color.Black with {A = 150});
        DrawRectangleLinesEx(this.shopUI, 2, Color.White);
        
        this.DrawShopItems("Earth", 0, 50, 1, 0.6f, new Vector2(0, 0));
        this.DrawShopItems("Mars", 1, 100, 1, 0.5f, new Vector2(170, 0));
        this.DrawShopItems("Uranus", 2, 180, 2, 0.3f, new Vector2(340, 0));
        this.DrawShopItems("speed_icon", 3, 200, 0, 0f, new Vector2(510, 0));
        
        this.DrawShopItems("???", 0, 0, 0, 0, new Vector2(0, 200));
        this.DrawShopItems("???", 0, 0, 0, 0, new Vector2(170, 200));
        this.DrawShopItems("???", 0, 0, 0, 0, new Vector2(340, 200));
        this.DrawShopItems("???", 0, 0, 0, 0, new Vector2(510, 200));


        double currentTime = GetTime();
        
        if (this.timer == 0)
        {
            this.endTime = currentTime + 0.3;
            this.timer = 1;
        }

        if (this.endTime <= currentTime)
        {
            int r = rand.Next(colors.Count);
            this.colorText = colors[r];
            this.timer = 0;
        }
        
        DrawText("THE SHOP", 925, 75, 80, this.colorText);
        DrawText("Buy planets and upgrades for the Solar System", 935, 150, 20, this.colorText);

    }   


    
    public void DrawShopItems(string title, int id, int price, int multiply, float speed, Vector2 sort)
    {
        int size = 6;
        
        Rectangle rec = new Rectangle(new Vector2(935, 185) + sort, new Vector2(150, 180));
        Rectangle recBounds = new Rectangle(new Vector2(35, 185) + sort, new Vector2(150, 180));
        
        Rectangle source = new Rectangle(Vector2.Zero, new Vector2(16, 16));
        Rectangle dest = new Rectangle(new Vector2(962, 205) + sort, new Vector2(16 * size, 16 * size));
        
        if (title == "???") title = "unknown";
        
        if (this.boughtItems[id] && title != "unknown" && title != "speed_icon")
        {
            DrawRectanglePro(rec, Vector2.Zero, 0, Color.Green with {A = 50});
            DrawRectangleLinesEx(rec, 2, Color.White);
            DrawTexturePro(LoadTexture($"Assets/{title.ToLower()}.png"), source, dest, Vector2.Zero, 0, Color.Green with {A = 100});
            DrawText("Purchased", (int)dest.X + 5, (int)dest.Y + 118, 17, Color.Green);
            DrawText($"Speed {speed}", (int)dest.X + 20, (int)dest.Y + 135, 13, Color.Green);
            
            int x = 0;

            switch (title)
            {
                case "Earth": x = 14; break;
                case "Uranus": x = 6; break;
                case "Mars": x = 18; break;
                case "???": x = 25; break;
            }
            
            DrawText(title, (int)(dest.X + x), (int)dest.Y + 95, 25, Color.Green);
        }
        
        
        else if (title == "speed_icon")
        {
            if (boughtItems[3])
            {
                
                DrawRectanglePro(rec, Vector2.Zero, 0, Color.Green with {A = 50});
                DrawRectangleLinesEx(rec, 2, Color.White);
                DrawText("Purchased", (int)dest.X + 5, (int)dest.Y + 118, 17, Color.Green);

                DrawText("+50% Speed", (int)(dest.X + -15), (int)dest.Y + 95, 21, Color.Green);
                
                dest = new Rectangle(new Vector2(dest.Position.X - 1, dest.Position.Y), new Vector2(dest.Size.X, dest.Size.Y));
                DrawTexturePro(LoadTexture($"Assets/{title}.png"), source, dest, Vector2.Zero, 0, Color.Green with {A = 100});
            }
            
            else
            {
                DrawRectangleLinesEx(rec, 2, Color.White);

                int x = 0;

                if (price < 10) x = 43;
                if (price > 9 && price < 100) x = 34;
                if (price > 99 && price < 1000) x = 36;

                DrawText("+50% Speed", (int)(dest.X + -15), (int)dest.Y + 95, 21, Color.White);
                DrawText($"{price}$", (int)dest.X + x, (int)dest.Y + 118, 17, Color.White);
                
                dest = new Rectangle(new Vector2(dest.Position.X - 1, dest.Position.Y), new Vector2(dest.Size.X, dest.Size.Y));
                DrawTexturePro(LoadTexture($"Assets/{title}.png"), source, dest, Vector2.Zero, 0, Color.Green with {A = 100});
            }
        }
        

            
        else
        {
            DrawRectangleLinesEx(rec, 2, Color.White);
            DrawTexturePro(LoadTexture($"Assets/{title.ToLower()}.png"), source, dest, Vector2.Zero, 0, Color.White);
            
            if (title != "unknown")
            {
                DrawTexturePro(LoadTexture("Assets/multiply_icon.png"), source, dest, Vector2.Zero, 0, Color.White);
                DrawText($"{multiply}x", (int)dest.X + 65, (int)dest.Y + 8, 23, Color.White);

                int x = 0;
                
                switch (title)
                {
                    case "Earth": x = 13; break;
                    case "Uranus": x = 6; break;
                    case "Mars": x = 18; break; 
                    case "???": x = 25; break;
                }
                
                DrawText(title, (int)(dest.X + x), (int)dest.Y + 95, 25, Color.White);
                
                if (price < 10) x = 43;
                if (price > 9 && price < 100) x = 34;
                if (price > 99 && price < 1000) x = 36;
                
                DrawText($"{price}$", (int)dest.X + x, (int)dest.Y + 118, 17, Color.White);
                DrawText($"Speed {speed}", (int)dest.X + 20, (int)dest.Y + 135, 13, Color.Yellow);
            }
        }

        dest = new Rectangle(new Vector2(dest.Position.X + 10, dest.Position.Y - 10), dest.Size);

  
        if (this.score >= price) 
        {
            if (CheckCollisionPointRec(GetMousePosition(), recBounds))
            {
                DrawRectanglePro(rec, Vector2.Zero, 0, Color.White with { A = 100 });
                if (IsMouseButtonPressed(MouseButton.Left) && title != "unknown" && !this.boughtItems[id])
                {
                    if (this.score >= price)
                    {
                        this.boughtItems[id] = true;
                        this.score -= price;
                    }
                }
            }
        }

        else if (this.score < price && boughtItems[id] == false)
        {
            DrawRectanglePro(rec, Vector2.Zero, 0, Color.Black with { A = 230 });

            dest = new Rectangle(new Vector2(dest.Position.X - 10, dest.Position.Y + 30), new Vector2(dest.Size.X, dest.Size.Y));

            DrawTexturePro(LoadTexture("Assets/lock.png"), source, dest, Vector2.Zero, 0, Color.White with {A = 170});
        }
    }
}