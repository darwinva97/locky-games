using System.Numerics;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using Shared.Core;
using Shared.Rendering;
using CubeRunner.Input;
using CubeRunner.Game;

// Parse command line arguments
var mode = "local"; // default mode
var port = 5555;

for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--mode" && i + 1 < args.Length)
        mode = args[i + 1];
    if (args[i] == "--port" && i + 1 < args.Length)
        int.TryParse(args[i + 1], out port);
}

Console.WriteLine($"[CubeRunner] Starting in {mode} mode (port: {port})");

// Initialize input provider based on mode
IInputProvider inputProvider = mode == "external"
    ? new ExternalInputProvider(port)
    : new LocalInputProvider();

await inputProvider.InitializeAsync();

var options = WindowOptions.Default with
{
    Size = new Vector2D<int>(1024, 768),
    Title = "CubeRunner 3D",
    API = new GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Core, ContextFlags.ForwardCompatible, new APIVersion(3, 3))
};

IWindow window = Window.Create(options);

GL gl = null!;
Shared.Rendering.Shader shader = null!;
Mesh cubeMesh = null!;
Mesh planeMesh = null!;
Mesh collectibleMesh = null!;
Mesh obstacleMesh = null!;
LocalInputProvider? localInput = inputProvider as LocalInputProvider;
Camera camera = new(new Vector3(0, 12, 12), Vector3.Zero);

// Game state and engine
var gameState = new GameState();
var gameEngine = new GameEngine(gameState);

window.Load += () =>
{
    gl = GL.GetApi(window);
    gl.Enable(EnableCap.DepthTest);
    gl.ClearColor(0.1f, 0.1f, 0.15f, 1.0f);

    shader = new Shared.Rendering.Shader(gl, Shaders.VertexShader, Shaders.FragmentShader);

    // Player: blue cube
    cubeMesh = MeshFactory.CreateCube(gl, 0.2f, 0.4f, 0.9f);
    // Floor: dark green plane
    planeMesh = MeshFactory.CreatePlane(gl, GameState.FloorSize, GameState.FloorSize, 0.15f, 0.35f, 0.15f);
    // Collectibles: yellow cubes
    collectibleMesh = MeshFactory.CreateCube(gl, 1.0f, 0.85f, 0.1f);
    // Obstacles: red cubes
    obstacleMesh = MeshFactory.CreateCube(gl, 0.85f, 0.15f, 0.15f);

    // For local input, set up keyboard
    if (localInput != null)
    {
        IInputContext input = window.CreateInput();
        localInput.SetKeyboard(input.Keyboards[0]);
    }

    Console.WriteLine("=== CubeRunner 3D ===");
    if (mode == "local")
        Console.WriteLine("WASD to move, collect yellow cubes, avoid red ones!");
    else
        Console.WriteLine($"External mode active. Listening on http://127.0.0.1:{port}");
    Console.WriteLine("ESC to quit.");
};

window.Update += (dt) =>
{
    float delta = (float)dt;
    inputProvider.Update();

    // Get movement from input provider
    var (moveX, moveZ) = inputProvider.GetMovement();

    // Update game logic
    gameEngine.Update(delta, moveX, moveZ);

    // Check for close signal
    if (inputProvider.ShouldClose() || mode == "external" && moveX == 0 && moveZ == 0)
    {
        // External mode can't easily detect ESC, so we just let it run
    }
};

window.Render += (dt) =>
{
    gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

    shader.Use();

    float aspect = (float)window.Size.X / window.Size.Y;
    camera.Position = gameState.CameraPosition;
    camera.Target = gameState.CameraTarget;
    var view = camera.GetViewMatrix();
    var projection = camera.GetProjectionMatrix(aspect);

    shader.SetUniform("uView", view);
    shader.SetUniform("uProjection", projection);
    shader.SetUniform("uLightDir", new Vector3(-0.3f, -1.0f, -0.5f));
    shader.SetUniform("uLightColor", new Vector3(1.0f, 0.95f, 0.8f));
    shader.SetUniform("uAmbientColor", new Vector3(0.2f, 0.2f, 0.25f));

    // Draw floor
    var floorTransform = new Transform { Position = new Vector3(0, -0.01f, 0) };
    shader.SetUniform("uModel", floorTransform.GetMatrix());
    planeMesh.Draw();

    // Draw player
    var playerTransform = new Transform
    {
        Position = gameState.PlayerPos + new Vector3(0, 0.5f, 0),
        Scale = new Vector3(GameState.PlayerSize)
    };
    shader.SetUniform("uModel", playerTransform.GetMatrix());
    cubeMesh.Draw();

    // Draw collectibles (rotate them)
    float time = (float)window.Time;
    foreach (var c in gameState.Collectibles)
    {
        var t = new Transform
        {
            Position = c + new Vector3(0, MathF.Sin(time * 3f + c.X) * 0.15f, 0),
            Scale = new Vector3(GameState.CollectibleSize),
            RotationY = time * 2f
        };
        shader.SetUniform("uModel", t.GetMatrix());
        collectibleMesh.Draw();
    }

    // Draw obstacles
    foreach (var o in gameState.Obstacles)
    {
        var t = new Transform
        {
            Position = o,
            Scale = new Vector3(GameState.ObstacleSize)
        };
        shader.SetUniform("uModel", t.GetMatrix());
        obstacleMesh.Draw();
    }
};

window.Closing += async () =>
{
    cubeMesh.Dispose();
    planeMesh.Dispose();
    collectibleMesh.Dispose();
    obstacleMesh.Dispose();
    shader.Dispose();

    await inputProvider.CleanupAsync();
};

window.Run();
