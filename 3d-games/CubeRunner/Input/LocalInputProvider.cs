using Silk.NET.Input;

namespace CubeRunner.Input;

public class LocalInputProvider : IInputProvider
{
    private IKeyboard? _keyboard;
    private bool _shouldClose;

    public async Task InitializeAsync()
    {
        // Keyboard will be initialized from the Silk.NET window context
        await Task.CompletedTask;
    }

    public void SetKeyboard(IKeyboard keyboard)
    {
        _keyboard = keyboard;
    }

    public (float X, float Z) GetMovement()
    {
        if (_keyboard == null)
            return (0, 0);

        float x = 0;
        float z = 0;

        if (_keyboard.IsKeyPressed(Key.W) || _keyboard.IsKeyPressed(Key.Up))
            z -= 1;
        if (_keyboard.IsKeyPressed(Key.S) || _keyboard.IsKeyPressed(Key.Down))
            z += 1;
        if (_keyboard.IsKeyPressed(Key.A) || _keyboard.IsKeyPressed(Key.Left))
            x -= 1;
        if (_keyboard.IsKeyPressed(Key.D) || _keyboard.IsKeyPressed(Key.Right))
            x += 1;

        if (_keyboard.IsKeyPressed(Key.Escape))
            _shouldClose = true;

        return (x, z);
    }

    public bool ShouldClose() => _shouldClose;

    public void Update()
    {
        // Keyboard updates are handled by Silk.NET automatically
    }

    public async Task CleanupAsync()
    {
        await Task.CompletedTask;
    }
}
