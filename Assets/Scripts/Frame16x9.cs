using UnityEngine;

// The camera view is always one 16:9 screen (16 by 9 units).
// The first level is a horizontal strip of that height, so the camera scrolls sideways
// and never shows above or below the frame.
public static class Frame16x9
{
    public const float Width = 16f;
    public const float Height = 9f;
    public const float HalfWidth = 8f;
    public const float HalfHeight = 4.5f;

    public const float LevelLeft = -8f;
    public const float LevelRight = 72f;

    public static bool Contains(Vector2 point)
    {
        return point.x >= LevelLeft && point.x <= LevelRight
            && point.y >= -HalfHeight && point.y <= HalfHeight;
    }
}
