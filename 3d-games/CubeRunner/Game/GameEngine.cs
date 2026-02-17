using System.Numerics;

namespace CubeRunner.Game;

/// <summary>
/// Game logic engine - independent of rendering
/// </summary>
public class GameEngine
{
    public GameState State { get; }

    public GameEngine(GameState state)
    {
        State = state;
    }

    /// <summary>
    /// Update game state based on player movement and collisions
    /// </summary>
    public void Update(float delta, float moveX, float moveZ)
    {
        Vector3 move = new(moveX, 0, moveZ);

        if (move.LengthSquared() > 0)
        {
            move = Vector3.Normalize(move) * GameState.PlayerSpeed * delta;
            Vector3 newPos = State.PlayerPos + move;

            // Clamp to floor bounds
            float half = GameState.FloorSize / 2f - 0.5f;
            newPos.X = Math.Clamp(newPos.X, -half, half);
            newPos.Z = Math.Clamp(newPos.Z, -half, half);

            // Check obstacle collision
            bool blocked = false;
            foreach (var obs in State.Obstacles)
            {
                if (MathF.Abs(newPos.X - obs.X) < (GameState.PlayerSize + GameState.ObstacleSize) / 2f &&
                    MathF.Abs(newPos.Z - obs.Z) < (GameState.PlayerSize + GameState.ObstacleSize) / 2f)
                {
                    blocked = true;
                    break;
                }
            }

            if (!blocked)
                State.PlayerPos = newPos;
        }

        // Check collectible pickup
        for (int i = State.Collectibles.Count - 1; i >= 0; i--)
        {
            var c = State.Collectibles[i];
            if (MathF.Abs(State.PlayerPos.X - c.X) < (GameState.PlayerSize + GameState.CollectibleSize) / 2f &&
                MathF.Abs(State.PlayerPos.Z - c.Z) < (GameState.PlayerSize + GameState.CollectibleSize) / 2f)
            {
                State.Collectibles.RemoveAt(i);
                State.Score++;
                Console.WriteLine($"Score: {State.Score}");

                if (State.Collectibles.Count == 0)
                {
                    Console.WriteLine("All collected! Spawning more...");
                    State.SpawnCollectibles(8);
                }
            }
        }

        // Update camera
        State.CameraPosition = State.PlayerPos + new Vector3(0, 12, 12);
        State.CameraTarget = State.PlayerPos;
    }
}
