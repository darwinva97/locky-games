using Silk.NET.OpenGL;

namespace Shared.Rendering;

public static class MeshFactory
{
    public static Mesh CreateCube(GL gl, float r, float g, float b)
    {
        float[] vertices =
        [
            // Position            Normal             Color
            // Front face
            -0.5f, -0.5f,  0.5f,  0f, 0f, 1f,       r, g, b,
             0.5f, -0.5f,  0.5f,  0f, 0f, 1f,       r, g, b,
             0.5f,  0.5f,  0.5f,  0f, 0f, 1f,       r, g, b,
            -0.5f,  0.5f,  0.5f,  0f, 0f, 1f,       r, g, b,
            // Back face
            -0.5f, -0.5f, -0.5f,  0f, 0f,-1f,       r, g, b,
             0.5f, -0.5f, -0.5f,  0f, 0f,-1f,       r, g, b,
             0.5f,  0.5f, -0.5f,  0f, 0f,-1f,       r, g, b,
            -0.5f,  0.5f, -0.5f,  0f, 0f,-1f,       r, g, b,
            // Top face
            -0.5f,  0.5f,  0.5f,  0f, 1f, 0f,       r, g, b,
             0.5f,  0.5f,  0.5f,  0f, 1f, 0f,       r, g, b,
             0.5f,  0.5f, -0.5f,  0f, 1f, 0f,       r, g, b,
            -0.5f,  0.5f, -0.5f,  0f, 1f, 0f,       r, g, b,
            // Bottom face
            -0.5f, -0.5f,  0.5f,  0f,-1f, 0f,       r, g, b,
             0.5f, -0.5f,  0.5f,  0f,-1f, 0f,       r, g, b,
             0.5f, -0.5f, -0.5f,  0f,-1f, 0f,       r, g, b,
            -0.5f, -0.5f, -0.5f,  0f,-1f, 0f,       r, g, b,
            // Right face
             0.5f, -0.5f,  0.5f,  1f, 0f, 0f,       r, g, b,
             0.5f, -0.5f, -0.5f,  1f, 0f, 0f,       r, g, b,
             0.5f,  0.5f, -0.5f,  1f, 0f, 0f,       r, g, b,
             0.5f,  0.5f,  0.5f,  1f, 0f, 0f,       r, g, b,
            // Left face
            -0.5f, -0.5f,  0.5f, -1f, 0f, 0f,       r, g, b,
            -0.5f, -0.5f, -0.5f, -1f, 0f, 0f,       r, g, b,
            -0.5f,  0.5f, -0.5f, -1f, 0f, 0f,       r, g, b,
            -0.5f,  0.5f,  0.5f, -1f, 0f, 0f,       r, g, b,
        ];

        uint[] indices =
        [
            0,  1,  2,   2,  3,  0,   // Front
            4,  6,  5,   6,  4,  7,   // Back
            8,  9, 10,  10, 11,  8,   // Top
           12, 14, 13,  14, 12, 15,   // Bottom
           16, 17, 18,  18, 19, 16,   // Right
           20, 22, 21,  22, 20, 23,   // Left
        ];

        return new Mesh(gl, vertices, indices);
    }

    public static Mesh CreatePlane(GL gl, float sizeX, float sizeZ, float r, float g, float b)
    {
        float hx = sizeX / 2f;
        float hz = sizeZ / 2f;

        float[] vertices =
        [
            // Position          Normal        Color
            -hx, 0f, -hz,       0f, 1f, 0f,   r, g, b,
             hx, 0f, -hz,       0f, 1f, 0f,   r, g, b,
             hx, 0f,  hz,       0f, 1f, 0f,   r, g, b,
            -hx, 0f,  hz,       0f, 1f, 0f,   r, g, b,
        ];

        uint[] indices = [0, 1, 2, 2, 3, 0];

        return new Mesh(gl, vertices, indices);
    }
}
