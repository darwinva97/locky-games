# CubeRunner - Dual Mode Architecture

Este proyecto está diseñado para funcionar en dos modos:

## Modo LOCAL (Desarrollo)

Ejecutar el juego localmente con entrada de teclado:

```bash
dotnet run -- --mode local
```

### Controles
- **WASD**: Movimiento
- **Flechas**: Movimiento alternativo
- **ESC**: Salir

El juego funcionará como un proceso standalone, perfecto para desarrollo y pruebas.

---

## Modo EXTERNAL (Producción)

Ejecutar como servidor que recibe inputs vía HTTP:

```bash
dotnet run -- --mode external --port 5555
```

El servidor escuchará en `http://127.0.0.1:5555` y expondrá los siguientes endpoints:

### POST /game/action
Enviar input del jugador

**Request:**
```json
{
  "type": "move",
  "x": 1.0,
  "z": -1.0
}
```

**Tipos soportados:**
- `"move"` - Movimiento directo
- `"move_continuous"` - Movimiento suave (blended)
- `"move_absolute"` - Posición absoluta
- `"stop"` - Detener movimiento

**Response:**
```json
{
  "status": "received"
}
```

### GET /game/state
Obtener estado actual del juego (debug)

```bash
curl http://127.0.0.1:5555/game/state
```

**Response:**
```json
{
  "movement_x": 0.5,
  "movement_z": -1.0,
  "timestamp": "2026-02-17T10:30:00Z"
}
```

### POST /game/close
Señal de cierre graceful

```bash
curl -X POST http://127.0.0.1:5555/game/close
```

---

## Arquitectura

```
Program.cs
  ├─ Parsea argumentos de línea de comandos
  ├─ Instancia IInputProvider (Local o External)
  ├─ Inicializa GameEngine y GameState
  └─ Loop de renderizado OpenGL
     └─ Renderiza GameState usando Silk.NET
  
Input/IInputProvider.cs (Interfaz)
  ├─ LocalInputProvider.cs - Lee del teclado
  └─ ExternalInputProvider.cs - HTTP server

Game/GameState.cs - Estado del juego
Game/GameEngine.cs - Lógica (update, colisiones, etc.)
```

---

## Flujo desde Phoenix

Cuando Phoenix necesite conectar a una instancia de CubeRunner:

1. **Iniciar el servidor:**
   ```bash
   ./CubeRunner --mode external --port 5555 &
   ```

2. **Jugador conecta:**
   ```elixir
   # En Phoenix, recibir input de teléfono/WebSocket
   handle_in("move", payload, socket)
   
   # Reenviar a CubeRunner
   HTTPClient.post("http://localhost:5555/game/action", %{
     type: "move",
     x: payload["x"],
     z: payload["z"]
   })
   ```

3. **Renderizar en SmartTV:**
   - SmartTV recibe stream H.264 desde el puerto OpenGL
   - Phoenix sincroniza inputs desde teléfonos → CubeRunner

---

## Variables de entorno

No hay variables de entorno requeridas. Configurar mediante argumentos de línea de comandos.

---

## Próximos pasos

1. Agregar encoding H.264 para streaming al SmartTV
2. Crear cliente Phoenix que sincronice inputs desde múltiples players
3. Implementar persistencia de estado (base de datos)
