using Silk.NET.OpenGL;

namespace Shared.Rendering;

public class Shader : IDisposable
{
    private readonly GL _gl;
    private readonly uint _handle;

    public Shader(GL gl, string vertexSource, string fragmentSource)
    {
        _gl = gl;

        uint vertex = Compile(ShaderType.VertexShader, vertexSource);
        uint fragment = Compile(ShaderType.FragmentShader, fragmentSource);

        _handle = _gl.CreateProgram();
        _gl.AttachShader(_handle, vertex);
        _gl.AttachShader(_handle, fragment);
        _gl.LinkProgram(_handle);

        _gl.GetProgram(_handle, ProgramPropertyARB.LinkStatus, out int status);
        if (status == 0)
            throw new Exception($"Shader link error: {_gl.GetProgramInfoLog(_handle)}");

        _gl.DetachShader(_handle, vertex);
        _gl.DetachShader(_handle, fragment);
        _gl.DeleteShader(vertex);
        _gl.DeleteShader(fragment);
    }

    public void Use() => _gl.UseProgram(_handle);

    public int GetUniformLocation(string name)
    {
        int location = _gl.GetUniformLocation(_handle, name);
        if (location == -1)
            throw new Exception($"Uniform '{name}' not found in shader.");
        return location;
    }

    public void SetUniform(string name, float value)
        => _gl.Uniform1(GetUniformLocation(name), value);

    public void SetUniform(string name, System.Numerics.Vector3 value)
        => _gl.Uniform3(GetUniformLocation(name), value.X, value.Y, value.Z);

    public unsafe void SetUniform(string name, System.Numerics.Matrix4x4 value)
    {
        _gl.UniformMatrix4(GetUniformLocation(name), 1, false, (float*)&value);
    }

    private uint Compile(ShaderType type, string source)
    {
        uint handle = _gl.CreateShader(type);
        _gl.ShaderSource(handle, source);
        _gl.CompileShader(handle);

        _gl.GetShader(handle, ShaderParameterName.CompileStatus, out int status);
        if (status == 0)
            throw new Exception($"Shader compile error ({type}): {_gl.GetShaderInfoLog(handle)}");

        return handle;
    }

    public void Dispose()
    {
        _gl.DeleteProgram(_handle);
    }
}
