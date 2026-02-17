namespace Shared.Rendering;

public static class Shaders
{
    public const string VertexShader = """
        #version 330 core
        layout (location = 0) in vec3 aPosition;
        layout (location = 1) in vec3 aNormal;
        layout (location = 2) in vec3 aColor;

        uniform mat4 uModel;
        uniform mat4 uView;
        uniform mat4 uProjection;

        out vec3 fragNormal;
        out vec3 fragColor;
        out vec3 fragPos;

        void main()
        {
            fragPos = vec3(uModel * vec4(aPosition, 1.0));
            fragNormal = mat3(transpose(inverse(uModel))) * aNormal;
            fragColor = aColor;
            gl_Position = uProjection * uView * vec4(fragPos, 1.0);
        }
        """;

    public const string FragmentShader = """
        #version 330 core
        in vec3 fragNormal;
        in vec3 fragColor;
        in vec3 fragPos;

        uniform vec3 uLightDir;
        uniform vec3 uLightColor;
        uniform vec3 uAmbientColor;

        out vec4 outColor;

        void main()
        {
            vec3 norm = normalize(fragNormal);
            vec3 lightDir = normalize(-uLightDir);
            float diff = max(dot(norm, lightDir), 0.0);
            vec3 diffuse = diff * uLightColor;
            vec3 result = (uAmbientColor + diffuse) * fragColor;
            outColor = vec4(result, 1.0);
        }
        """;
}
