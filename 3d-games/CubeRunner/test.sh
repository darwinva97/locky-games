#!/bin/bash

# Script para probar CubeRunner en ambos modos

set -e

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$PROJECT_DIR"

echo "╔════════════════════════════════════════════╗"
echo "║      CubeRunner - Dual Mode Tester        ║"
echo "╚════════════════════════════════════════════╝"
echo ""

# Compilar
echo "[1/3] Compilando proyecto..."
dotnet build -q

echo "[2/3] Opciones de prueba:"
echo ""
echo "  1) Modo LOCAL (teclado, desarrollo)"
echo "  2) Modo EXTERNAL (HTTP server, producción)"
echo "  3) Test HTTP (enviar requests a servidor externo)"
echo ""
read -p "Selecciona opción (1-3): " choice

case $choice in
    1)
        echo ""
        echo "[3/3] Iniciando en MODO LOCAL..."
        echo "Controles: WASD para mover, ESC para salir"
        echo ""
        dotnet run -- --mode local
        ;;
    2)
        echo ""
        echo "[3/3] Iniciando en MODO EXTERNAL..."
        echo "URL: http://127.0.0.1:5555"
        echo "Endpoints disponibles:"
        echo "  POST /game/action"
        echo "  GET  /game/state"
        echo "  POST /game/close"
        echo ""
        dotnet run -- --mode external --port 5555
        ;;
    3)
        echo ""
        echo "Iniciando servidor en background..."
        dotnet run -- --mode external --port 5555 &
        SERVER_PID=$!
        sleep 2
        
        echo ""
        echo "[TEST] Enviando controles..."
        echo ""
        
        # Mover adelante
        echo "→ Movimiento hacia adelante:"
        curl -s -X POST http://127.0.0.1:5555/game/action \
          -H "Content-Type: application/json" \
          -d '{"type":"move","x":0,"z":-1}' | jq .
        sleep 1
        
        # Mover a la izquierda
        echo ""
        echo "→ Movimiento a la izquierda:"
        curl -s -X POST http://127.0.0.1:5555/game/action \
          -H "Content-Type: application/json" \
          -d '{"type":"move","x":-1,"z":0}' | jq .
        sleep 1
        
        # Obtener estado
        echo ""
        echo "→ Estado actual:"
        curl -s http://127.0.0.1:5555/game/state | jq .
        sleep 1
        
        # Movimiento suave
        echo ""
        echo "→ Movimiento diagonal suave:"
        for i in {1..5}; do
            curl -s -X POST http://127.0.0.1:5555/game/action \
              -H "Content-Type: application/json" \
              -d '{"type":"move_continuous","x":0.5,"z":-0.5}' > /dev/null
            sleep 0.2
        done
        echo "✓ Enviados 5 inputs suaves"
        
        # Detener
        echo ""
        echo "→ Deteniendo movimiento:"
        curl -s -X POST http://127.0.0.1:5555/game/action \
          -H "Content-Type: application/json" \
          -d '{"type":"stop"}' | jq .
        sleep 1
        
        # Cerrar
        echo ""
        echo "→ Enviando señal de cierre..."
        curl -s -X POST http://127.0.0.1:5555/game/close | jq .
        
        sleep 1
        kill $SERVER_PID 2>/dev/null || true
        
        echo ""
        echo "✓ Tests completados"
        ;;
    *)
        echo "Opción inválida"
        exit 1
        ;;
esac
