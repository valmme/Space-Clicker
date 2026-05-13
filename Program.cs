using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using raylib_clicker.Entity;

InitWindow(800, 600, "Space Clicker");
SetTargetFPS(60);

Camera2D camera = new Camera2D();
camera.Target = Vector2.Zero;
camera.Offset = new Vector2(0, 0);
camera.Zoom = 1;

ClickerItem clicker = new ClickerItem();
Background bg = new Background();
ShopButton shopButton = new ShopButton();

Rectangle scoreRec = new Rectangle(new Vector2(7, 10), new Vector2(185, 40));
int textX = 0;

Dictionary<int, int> items = new Dictionary<int, int> { { 0, 0 }, { 1, 0 }, { 2, 0 }, { 3, 0 } };


while (!WindowShouldClose())
{
    BeginDrawing();
    ClearBackground(Color.Black);
    BeginMode2D(camera);

    shopButton.score = clicker.score;
    clicker.score = shopButton.score;

    if (shopButton.shop.boughtItems[0] && items[0] == 0)
    {
        clicker.score -= 50;
        items[0] = 1;
        clicker.purchasedPlanets.Add(0);
    }

    if (shopButton.shop.boughtItems[1] && items[1] == 0)
    {
        clicker.score -= 100;
        items[1] = 1;
        clicker.purchasedPlanets.Add(1);
    }
    
    if (shopButton.shop.boughtItems[2] && items[2] == 0)
    {
        clicker.score -= 180;
        items[2] = 1;
        clicker.purchasedPlanets.Add(2);
    }

    if (shopButton.shop.boughtItems[3] && items[3] == 0)
    {
        clicker.score -= 200;
        items[3] = 1;
        clicker.purchasedPlanets.Add(3);
    }
    
    
    
    bg.Draw();
    clicker.Draw();
    shopButton.Draw();

    if (shopButton.shopOpen)
    {
        camera.Offset = new Vector2(-900, 0);
        scoreRec.Position = new Vector2(157, 10);
        textX = 150;
    }

    else
    {
        textX = 0;
        scoreRec.Position = new Vector2(7, 10);
        camera.Offset = new Vector2(0, 0);
    }
    
    EndMode2D();
    
    DrawRectangleLinesEx(scoreRec, 2, Color.White);
    DrawText($"BALANCE: {clicker.score}$", 30 - clicker.changePos + textX, 20, 20, Color.White);
    
    EndDrawing();
}

UnloadTexture(clicker.texture);
UnloadTexture(bg.texture);

CloseWindow();