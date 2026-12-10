using System;
using UnityEngine;

public class EmberwatchHUD
{
    private readonly Texture2D wordmark = Resources.Load<Texture2D>("Emberwatch/wordmark");
    private readonly Color ink = new Color32(29, 29, 50, 245);
    private readonly Color gold = new Color32(255, 204, 138, 255);
    private readonly Color paper = new Color32(255, 236, 206, 255);
    private GUIStyle text;
    private void Box(Rect area, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void Label(Rect area, string value, int size, Color color, bool bold = false)
    {
        text ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, padding = new RectOffset() };
        text.fontSize = size;
        text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        text.normal.textColor = color;
        GUI.Label(area, value, text);
    }

    public void Draw(EmberwatchGame.ScreenState state, int lives, int count, int total, float time, string hint, Action primary)
    {
        float scale = Mathf.Min(Screen.width / 780f, Screen.height / 450f);
        float height = Screen.height / scale;
        var oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        if (state == EmberwatchGame.ScreenState.Playing)
        {
            Box(new Rect(16, 16, 260, 38), ink);
            Label(new Rect(26, 16, 110, 38), "LIFE   " + lives + " / 3", 16, paper, true);
            Label(new Rect(140, 16, 125, 38), "EMBERS   " + count + " / " + total, 16, gold, true);
            if (!string.IsNullOrEmpty(hint))
            {
                Box(new Rect(16, height - 50, 320, 32), ink);
                Label(new Rect(26, height - 50, 300, 32), hint, 16, paper);
            }
        }
        else
        {
            float y = (height - 244) / 2;
            Box(new Rect(28, y, 416, 244), ink);
            Box(new Rect(28, y, 416, 3), gold);
            Label(new Rect(50, y + 17, 370, 22), "THE  ASHEN  CAUSEWAY", 13, gold, true);
            string detail, button;
            if (state == EmberwatchGame.ScreenState.Title)
            {
                GUI.DrawTexture(new Rect(49, y + 49, 369, 48), wordmark, ScaleMode.ScaleToFit);
                detail = "Gather three embers and relight the lighthouse.";
                button = "BEGIN CROSSING";
            }
            else
            {
                bool won = state == EmberwatchGame.ScreenState.Won;
                bool paused = state == EmberwatchGame.ScreenState.Paused;
                Label(new Rect(49, y + 43, 385, 61), paused ? "Paused" : won ? "Beacon restored" : "The light faded", 37, paper, true);
                detail = paused ? "Your crossing will resume here." : won ? $"Three embers returned in {time:0.0} seconds." : "The sea has claimed your last light.";
                button = paused ? "RESUME" : "CROSS AGAIN";
            }
            Label(new Rect(50, y + 105, 380, 29), detail, 16, paper);
            var action = new Rect(50, y + 147, 215, 39);
            Box(action, gold);
            Label(new Rect(action.x + 13, action.y, 200, 39), button + "    [ Enter ]", 14, ink, true);
            if (GUI.Button(action, GUIContent.none, GUIStyle.none)) primary();
            Label(new Rect(50, y + 198, 385, 28), "A / D   Move       Space   Jump       J   Strike       Esc   Pause", 13, paper);
        }
        GUI.matrix = oldMatrix;
    }
}
