# Integración con Phoenix

Este archivo muestra cómo integrar CubeRunner in modo EXTERNAL con Phoenix.

## Arquitectura

```
┌─────────────┐         ┌──────────────┐         ┌─────────────┐
│  Teléfono   │         │   SmartTV    │         │   Phoenix   │
│  (Control)  │         │  (Renderer)  │         │  (Broker)   │
└──────┬──────┘         └──────┬───────┘         └──────┬──────┘
       │ WebSocket             │                        │
       └─────────────────────────┼────────────────────────┤
                    handle_in("move")
                    │
                    ▼
          HTTPClient.post(
          "http://localhost:5555/game/action"
          )
                    │
                    ▼
         ┌─────────────────────┐
         │  CubeRunner Process │
         │   (External Mode)   │
         └─────────────────────┘
```

## Paso 1: Crear un Channel (game_channel.ex)

```elixir
defmodule CommunicationWeb.GameChannel do
  use CommunicationWeb, :channel

  def join("game:" <> room_id, _payload, socket) do
    # Validar rol del usuario
    case socket.assigns[:user_role] do
      "player" ->
        # Almacenar room_id en socket assigns
        {:ok, assign(socket, :room_id, room_id)}
      
      "viewer" ->
        # SpectatorTV
        {:ok, assign(socket, :room_id, room_id)}
      
      _ ->
        {:error, %{reason: "unauthorized"}}
    end
  end

  # Cuando un jugador envía movimiento
  def handle_in("move", %{"x" => x, "z" => z}, socket) do
    room_id = socket.assigns.room_id
    
    # Enviar a CubeRunner
    case send_to_game_server(room_id, "move", %{"x" => x, "z" => z}) do
      {:ok, response} ->
        # Broadcast a todos en el room (viewers)
        broadcast(socket, "player_moved", %{x: x, z: z})
        {:noreply, socket}
      
      {:error, reason} ->
        {:reply, {:error, reason}, socket}
    end
  end

  # Evento de parada
  def handle_in("stop", _payload, socket) do
    room_id = socket.assigns.room_id
    send_to_game_server(room_id, "stop", %{})
    broadcast(socket, "player_stopped", %{})
    {:noreply, socket}
  end

  defp send_to_game_server(room_id, action_type, data) do
    # Obtener puerto del game server desde config o ETS
    port = get_game_server_port(room_id)
    url = "http://127.0.0.1:#{port}/game/action"

    payload = %{
      "type" => action_type,
      "x" => Map.get(data, "x", 0),
      "z" => Map.get(data, "z", 0)
    }

    case Finch.post(
      url,
      [{"content-type", "application/json"}],
      Jason.encode!(payload)
    ) do
      {:ok, response} ->
        case response.status do
          200 -> {:ok, response.body}
          _   -> {:error, "Game server error"}
        end
      
      {:error, reason} ->
        {:error, reason}
    end
  end

  defp get_game_server_port(room_id) do
    # Consultar registry/ETS para obtener el puerto del game server
    # Por ahora retornar 5555 por defecto
    5555
  end
end
```

## Paso 2: Agregar route del canal

```elixir
# lib/communication_web/router.ex

defmodule CommunicationWeb.Router do
  use CommunicationWeb, :router

  # ... existing code ...

  socket "/socket", CommunicationWeb.UserSocket

  # ...
end

# lib/communication_web/channels/user_socket.ex
defmodule CommunicationWeb.UserSocket do
  use Phoenix.Socket

  channel "game:*", CommunicationWeb.GameChannel

  def connect(params, socket) do
    # Autenticar user
    {:ok, assign(socket, :user_id, params["user_id"])}
  end

  def id(_socket), do: nil
end
```

## Paso 3: Supervisor que maneja GameServers

```elixir
# lib/communication/game_server_supervisor.ex

defmodule Communication.GameServerSupervisor do
  use DynamicSupervisor

  def start_link(_args) do
    DynamicSupervisor.start_link(__MODULE__, :ok, name: __MODULE__)
  end

  def start_game(room_id, port) do
    child_spec = %{
      id: "game_#{room_id}",
      start: {Communication.GameInstanceManager, :start, [room_id, port]},
      restart: :transient,
      shutdown: 5000
    }

    DynamicSupervisor.start_child(__MODULE__, child_spec)
  end

  def init(:ok) do
    DynamicSupervisor.init(strategy: :one_for_one)
  end
end

# lib/communication/game_instance_manager.ex
defmodule Communication.GameInstanceManager do
  use GenServer

  def start_link(room_id, port) do
    GenServer.start_link(__MODULE__, {room_id, port}, name: {:global, "game_#{room_id}"})
  end

  def init({room_id, port}) do
    # Iniciar el proceso CubeRunner.exe
    cmd = "CubeRunner"
    args = ["--mode", "external", "--port", to_string(port)]

    {:ok, pid} = :erlang.open_port(
      {:spawn_executable, cmd},
      [:binary, {:args, args}]
    )

    # Monitorear el proceso
    {:ok, %{room_id: room_id, port: port, os_pid: pid}}
  end

  def handle_info({port, {:data, data}}, state) do
    # Logs del proceso CubeRunner
    IO.inspect(data, label: "CubeRunner")
    {:noreply, state}
  end

  def handle_info({port, :closed}, state) do
    IO.puts("CubeRunner process #{state.room_id} closed")
    {:stop, :normal, state}
  end

  def terminate(_reason, %{os_pid: pid}) do
    # Cleanup
    :erlang.port_close(pid)
  end
end
```

## Paso 4: Cliente JavaScript (SmartTV/Teléfono)

```javascript
// assets/js/game_controller.js

export class GameController {
  constructor(roomId, userRole = 'player') {
    this.roomId = roomId;
    this.userRole = userRole;
    this.socket = null;
    this.channel = null;
    this.lastInput = { x: 0, z: 0 };
    this.inputQueue = [];
  }

  connect() {
    this.socket = new WebSocket(
      `ws://${window.location.host}/socket?user_id=${Date.now()}`
    );

    this.socket.onopen = () => {
      console.log('[GameController] Connected to Phoenix');
      this.channel = this.socket.channel(`game:${this.roomId}`, {
        user_role: this.userRole
      });

      this.channel.on('player_moved', (data) => {
        console.log('Player moved:', data);
        // Actualizar vista en SmartTV
      });

      this.channel.join()
        .receive('ok', () => console.log('[GameController] Joined room'))
        .receive('error', (e) => console.error('[GameController] Error joining:', e));
    };
  }

  // Para teléfolice (acelerómetro)
  onDeviceSensors(x, z) {
    // Normalizar entre -1 y 1
    const normalizedX = Math.max(-1, Math.min(1, x / 90));
    const normalizedZ = Math.max(-1, Math.min(1, z / 90));

    this.sendMovement(normalizedX, normalizedZ);
  }

  // Para SmartTV (joystick virtual)
  onJoystickInput(x, z) {
    this.sendMovement(x, z);
  }

  sendMovement(x, z) {
    if (this.userRole !== 'player' || !this.channel) return;

    if (x === 0 && z === 0) {
      this.channel.push('stop', {});
    } else {
      this.channel.push('move', { x, z });
    }
  }

  disconnect() {
    if (this.channel) {
      this.channel.leave();
    }
    if (this.socket) {
      this.socket.close();
    }
  }
}

// Uso en HTML
export default class GamePage {
  constructor() {
    this.controller = new GameController('room_123', 'player');
  }

  mounted() {
    this.controller.connect();

    // Detectar si es teléfono o SmartTV
    if (this.isMobileDevice()) {
      this.setupMobileControls();
    } else {
      this.setupTVView();
    }
  }

  setupMobileControls() {
    // Joystick virtual o acelerómetro
    window.addEventListener('devicemotion', (e) => {
      const x = e.accelerationIncludingGravity.x;
      const z = e.accelerationIncludingGravity.z;
      this.controller.onDeviceSensors(x, z);
    });
  }

  setupTVView() {
    // Canvas para renderizar el stream H.264
    const canvas = document.getElementById('game-canvas');
    // ... setup video stream aquí
  }

  isMobileDevice() {
    return /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(
      navigator.userAgent
    );
  }
}
```

## Paso 5: Crear sala y asignar puerto

```elixir
# En controller o context

defmodule Communication.Games do
  def create_game(room_id) do
    # Asignar puerto siguiente
    port = 5555 + :erlang.crc32(room_id)

    # Guardar en ETS o DB para lookup después
    :ets.insert(:game_servers, {room_id, port})

    # Iniciar el GameInstance
    Communication.GameServerSupervisor.start_game(room_id, port)

    {:ok, %{room_id: room_id, port: port}}
  end

  def get_game_port(room_id) do
    case :ets.lookup(:game_servers, room_id) do
      [{_room, port}] -> {:ok, port}
      [] -> {:error, "Game not found"}
    end
  end

  def stop_game(room_id) do
    :global.send("game_#{room_id}", {:shutdown})
    :ets.delete(:game_servers, room_id)
  end
end
```

## Flow completo

1. **Usuario abre app en teléfono**
   - Se conecta vía WebSocket a Phoenix
   - Se une al canal `game:room_123`

2. **Usuario abre SmartTV**
   - Se conecta vía WebSocket a Phoenix
   - Se une al mismo canal `game:room_123` como "viewer"
   - Recibe stream H.264 desde CubeRunner

3. **Usuario mueve teléfono**
   - Joystick envía datos de input
   - WebSocket → `game_channel.handle_in("move", ...)`
   - HTTP POST → `http://localhost:5555/game/action`
   - CubeRunner actualiza posición del jugador
   - CubeRunner renderiza frame
   - Broadcast a SmartTV vía stream

4. **Todos ven cambio en SmartTV**
   - H.264 stream actualizado
   - Broadcast de eventos a viewers
