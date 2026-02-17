Using GTA;
Using GTA.Native;
Using GTA.Math;
Using System;
Using System.Windows.Forms;

Public Class Player_CrawlTest :  Script
{
    bool isProne = False;

    Public Player_CrawlTest()
    {
        Tick += OnTick;
        KeyDown += OnKeyDown;
        Interval = 50; // check every 50ms
    }

    Private void OnKeyDown(Object sender, KeyEventArgs e)
    {
        Ped player = Game.Player.Character;

        If (e.KeyCode == Keys.Z) // Press Z To go prone
        {
            If (!isProne)
            {
                player.Task.PlayAnimation("move_crawl", "onfront_fwd");
                isProne = true;
                UI.ShowSubtitle("Player is now prone and crawling...", 2000);
            }
        }

        If (e.KeyCode == Keys.X) // Press X To stand up
        {
            If (isProne)
            {
                player.Task.ClearAll();
                isProne = false;
                UI.ShowSubtitle("Player stood up.", 2000);
            }
        }
    }

    Private void OnTick(Object sender, EventArgs e)
    {
        Ped player = Game.Player.Character;

        If (isProne && Game.IsControlPressed(0, Control.MoveUpOnly)) // W key
        {
            // Move forward while crawling
            Vector3 forward = player.ForwardVector * 0.1F;
            player.Position += forward;
        }
    }
}