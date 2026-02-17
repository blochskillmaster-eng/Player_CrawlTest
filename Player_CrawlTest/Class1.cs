using GTA;
using GTA.Math;

public class Player_CrawlTest : Script
{
    bool isProne = false;

    public Player_CrawlTest()
    {
        Tick += OnTick;
        KeyDown += OnKeyDown;
        Interval = 50; // check every 50ms
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        Ped player = Game.Player.Character;

        if (e.KeyCode == Keys.Z) // Press Z to go prone
        {
            if (!isProne)
            {
                player.Task.PlayAnimation("move_crawl", "onfront_fwd");
                isProne = true;
                UI.ShowSubtitle("Player is now prone and crawling...", 2000);
            }
        }

        if (e.KeyCode == Keys.X) // Press X to stand up
        {
            if (isProne)
            {
                player.Task.ClearAll();
                isProne = false;
                UI.ShowSubtitle("Player stood up.", 2000);
            }
        }
    }

    private void OnTick(object sender, EventArgs e)
    {
        Ped player = Game.Player.Character;

        if (isProne && Game.IsControlPressed(0, Control.MoveUpOnly)) // W key
        {
            // Move forward while crawling
            Vector3 forward = player.ForwardVector * 0.1f;
            player.Position += forward;
        }
    }
}
