namespace CubeRunner.Input;

public interface IInputProvider
{
    /// <summary>
    /// Gets the current movement direction (-1 to 1 on each axis)
    /// </summary>
    (float X, float Z) GetMovement();

    /// <summary>
    /// Check if the application should close
    /// </summary>
    bool ShouldClose();

    /// <summary>
    /// Initialize the input provider
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// Cleanup resources
    /// </summary>
    Task CleanupAsync();

    /// <summary>
    /// Update input state for current frame
    /// </summary>
    void Update();
}
