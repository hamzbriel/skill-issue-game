using Microsoft.Xna.Framework.Input;

namespace SkillIssue;

public sealed class KeyboardInput
{
    private KeyboardState _current;
    private KeyboardState _previous;
    private bool _wasActive = true;

    public void Update(KeyboardState state, bool isActive)
    {
        if (!isActive)
        {
            _current = default;
            _previous = default;
        }
        else
        {
            _previous = _wasActive ? _current : state;
            _current = state;
        }

        _wasActive = isActive;
    }

    public bool IsDown(Keys key) => _current.IsKeyDown(key);
    public bool IsPressed(Keys key) => _current.IsKeyDown(key) && _previous.IsKeyUp(key);
    public bool IsReleased(Keys key) => _current.IsKeyUp(key) && _previous.IsKeyDown(key);
}
