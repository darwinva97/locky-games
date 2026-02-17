using System.Text.Json;
using System.Net;
using System.Text;

namespace CubeRunner.Input;

/// <summary>
/// Receives input from external sources (Phoenix, HTTP endpoints, etc.)
/// </summary>
public class ExternalInputProvider : IInputProvider
{
    private readonly int _port;
    private HttpListener? _listener;
    private Thread? _listenerThread;
    private float _currentX = 0;
    private float _currentZ = 0;
    private bool _shouldClose = false;

    public ExternalInputProvider(int port = 5555)
    {
        _port = port;
    }

    public async Task InitializeAsync()
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://127.0.0.1:{_port}/");

        try
        {
            _listener.Start();
            Console.WriteLine($"[ExternalInput] Listening on http://127.0.0.1:{_port}");

            // Start listener thread
            _listenerThread = new Thread(ListenerThread)
            {
                IsBackground = true
            };
            _listenerThread.Start();

            await Task.Delay(100); // Give thread time to start
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ExternalInput] Error starting listener: {ex.Message}");
            throw;
        }
    }

    private void ListenerThread()
    {
        try
        {
            while (_listener?.IsListening == true)
            {
                var context = _listener.GetContext();
                Task.Run(() => HandleRequest(context));
            }
        }
        catch (ObjectDisposedException)
        {
            // Listener was stopped
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ExternalInput] Listener error: {ex.Message}");
        }
    }

    private async Task HandleRequest(HttpListenerContext context)
    {
        try
        {
            var request = context.Request;
            var response = context.Response;

            if (request.HttpMethod == "POST" && request.Url?.AbsolutePath == "/game/action")
            {
                using (var reader = new StreamReader(request.InputStream))
                {
                    var body = await reader.ReadToEndAsync();
                    var action = JsonSerializer.Deserialize<InputAction>(body);

                    if (action != null)
                    {
                        await ApplyAction(action);
                    }
                }

                SendJsonResponse(response, new { status = "received" });
            }
            else if (request.HttpMethod == "GET" && request.Url?.AbsolutePath == "/game/state")
            {
                SendJsonResponse(response, new
                {
                    movement_x = _currentX,
                    movement_z = _currentZ,
                    timestamp = DateTime.UtcNow
                });
            }
            else if (request.HttpMethod == "POST" && request.Url?.AbsolutePath == "/game/close")
            {
                _shouldClose = true;
                SendJsonResponse(response, new { status = "closing" });
            }
            else
            {
                response.StatusCode = 404;
                SendJsonResponse(response, new { error = "Not found" });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ExternalInput] Request error: {ex.Message}");
        }
    }

    private void SendJsonResponse(HttpListenerResponse response, object data)
    {
        try
        {
            var json = JsonSerializer.Serialize(data);
            var buffer = Encoding.UTF8.GetBytes(json);

            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ExternalInput] Response error: {ex.Message}");
        }
    }

    public (float X, float Z) GetMovement() => (_currentX, _currentZ);

    public bool ShouldClose() => _shouldClose;

    public void Update()
    {
        // Movement values are already updated by HTTP requests
    }

    public async Task CleanupAsync()
    {
        _listener?.Stop();
        _listener?.Close();

        if (_listenerThread != null)
        {
            _listenerThread.Join(1000);
        }

        await Task.CompletedTask;
    }

    private async Task ApplyAction(InputAction action)
    {
        switch (action.Type)
        {
            case "move":
                _currentX = action.X ?? 0;
                _currentZ = action.Z ?? 0;
                break;

            case "move_continuous":
                // For joystick/analog input
                // Blend the input values for smoother movement
                _currentX = _currentX * 0.7f + (action.X ?? 0) * 0.3f;
                _currentZ = _currentZ * 0.7f + (action.Z ?? 0) * 0.3f;
                break;

            case "move_absolute":
                _currentX = action.X ?? 0;
                _currentZ = action.Z ?? 0;
                break;

            case "stop":
                _currentX = 0;
                _currentZ = 0;
                break;
        }

        await Task.CompletedTask;
    }
}

public class InputAction
{
    public string Type { get; set; } = "move"; // move, move_continuous, move_absolute, stop
    public float? X { get; set; }
    public float? Z { get; set; }
}
