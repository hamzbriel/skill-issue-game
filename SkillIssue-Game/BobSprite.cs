namespace SkillIssue;

// Original pixel artwork; O = outline, C = cream, E = eye/mouth, . = transparent.
public static class BobSprite
{
    public const int Size = 24;

    public static char Pixel(PlayerAnimationState state, int frame, int x, int y, bool flip)
    {
        if (x < 0 || x >= Size || y < 0 || y >= Size) return '.';
        if (flip) x = Size - 1 - x;
        if (state == PlayerAnimationState.Death)
        {
            int height = Size - System.Math.Clamp(frame, 0, 3) * 5;
            if (y < Size - height) return '.';
            y = (y - (Size - height)) * Size / height;
        }
        if ((y == 0 && x == 10) || (y == 1 && (x == 10 || x == 11)) ||
            (y == 2 && (x == 11 || x == 12)) || (y == 3 && (x == 10 || x == 11))) return 'O';
        if (y >= 4 && y <= 19 && x >= 3 && x <= 20)
        {
            if ((y == 4 || y == 19) && (x < 5 || x > 18)) return '.';
            if (y == 4 || y == 19 || x == 3 || x == 20 || (y == 5 && (x == 4 || x == 19))) return 'O';
            int eyeHeight = state == PlayerAnimationState.Fall ? 3 : state == PlayerAnimationState.Idle && frame == 3 ? 1 : 2;
            if ((x == 8 || x == 15) && y >= 10 && y < 10 + eyeHeight) return 'E';
            if ((x == 11 || x == 12) && y == 15) return 'E';
            return 'C';
        }
        if (y >= 20)
        {
            int shift = state == PlayerAnimationState.Jump || (state == PlayerAnimationState.Run && frame % 2 == 1) ? 2 : 0;
            if ((x >= 5 && x <= 9 && y >= 20 + shift) || (x >= 14 && x <= 18 && y >= 22 - shift)) return y == 23 ? 'O' : 'C';
        }
        return '.';
    }
}
