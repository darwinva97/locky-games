using System.Numerics;

namespace CubeRunner.Game;

public class GameState
{
    public Vector3 PlayerPos { get; set; } = Vector3.Zero;
    public int Score { get; set; } = 0;
    public List<Vector3> Collectibles { get; set; } = [];
    public List<Vector3> Obstacles { get; set; } = [];

    // Game constants
    public const float PlayerSpeed = 5f;
    public const float FloorSize = 20f;
    public const float PlayerSize = 0.8f;
    public const float CollectibleSize = 0.5f;
    public const float ObstacleSize = 0.7f;

    // Camera
    public Vector3 CameraPosition { get; set; } = new(0, 12, 12);
    public Vector3 CameraTarget { get; set; } = Vector3.Zero;

    private Random _rng = new();

    public GameState()
    {
        ResetGame();
    }

    public void ResetGame()
    {
        PlayerPos = Vector3.Zero;
        Score = 0;
        Collectibles.Clear();
        Obstacles.Clear();

        SpawnCollectibles(8);
        SpawnObstacles(10);
    }

    public void SpawnCollectibles(int count)
    {
        for (int i = 0; i < count; i++)
        {
            float x = (float)(_rng.NextDouble() * (FloorSize - 2) - (FloorSize - 2) / 2);
            float z = (float)(_rng.NextDouble() * (FloorSize - 2) - (FloorSize - 2) / 2);
            Collectibles.Add(new Vector3(x, 0.4f, z));
        }
    }

    public void SpawnObstacles(int count)
    {
        for (int i = 0; i < count; i++)
        {
            float x = (float)(_rng.NextDouble() * (FloorSize - 2) - (FloorSize - 2) / 2);
            float z = (float)(_rng.NextDouble() * (FloorSize - 2) - (FloorSize - 2) / 2);
            if (MathF.Abs(x) < 2f && MathF.Abs(z) < 2f) continue; // Don't spawn near player start
            Obstacles.Add(new Vector3(x, 0.5f, z));
        }
    }
}
