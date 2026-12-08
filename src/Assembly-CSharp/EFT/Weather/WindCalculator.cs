// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Weather;

[Token(Token = "0x2002766")]
internal sealed class WindCalculator : IDisposable
{
    [Token(Token = "0x400DCFC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _windCalculatedId;

    [Token(Token = "0x400DCFD")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _windBuffersLength;

    [Token(Token = "0x400DCFE")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _windParamsBufferId;

    [Token(Token = "0x400DCFF")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _windBufferId;

    [Token(Token = "0x400DD00")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _windRWBufferId;

    [Token(Token = "0x400DD01")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _windRestBufferId;

    [Token(Token = "0x400DD02")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _windRestRWBufferId;

    [Token(Token = "0x400DD03")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _windMagnitudeId;

    [Token(Token = "0x400DD04")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _impostorsWindId;

    [Token(Token = "0x400DD05")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _windTimeScaledVectorId;

    [Token(Token = "0x400DD06")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _prevWindTimeScaledVectorId;

    [Token(Token = "0x400DD07")]
    [FieldOffset(Offset = "0x10")]
    private CommandBuffer _commandBuffer;

    [Token(Token = "0x400DD08")]
    [FieldOffset(Offset = "0x18")]
    private ComputeBuffer _windParamsBuffer;

    [Token(Token = "0x400DD09")]
    [FieldOffset(Offset = "0x20")]
    private ComputeBuffer _windBuffer;

    [Token(Token = "0x400DD0A")]
    [FieldOffset(Offset = "0x28")]
    private ComputeBuffer _windRWBuffer;

    [Token(Token = "0x400DD0B")]
    [FieldOffset(Offset = "0x30")]
    private ComputeBuffer _windRestBuffer;

    [Token(Token = "0x400DD0C")]
    [FieldOffset(Offset = "0x38")]
    private ComputeBuffer _windRestRWBuffer;

    [Token(Token = "0x400DD0D")]
    [FieldOffset(Offset = "0x40")]
    private bool _isAdded;

    [Token(Token = "0x400DD0E")]
    [FieldOffset(Offset = "0x48")]
    private Camera _camera;

    [Token(Token = "0x400DD0F")]
    [FieldOffset(Offset = "0x50")]
    private float _impostorsWind;

    [Token(Token = "0x400DD10")]
    [FieldOffset(Offset = "0x54")]
    private float _windIdleSway;

    [Token(Token = "0x400DD11")]
    [FieldOffset(Offset = "0x58")]
    private float _windMagnitude;

    [Token(Token = "0x400DD12")]
    [FieldOffset(Offset = "0x5C")]
    private Vector4 _windFactor;

    [Token(Token = "0x400DD13")]
    [FieldOffset(Offset = "0x6C")]
    private Vector4 _windTimeScaledVector;

    [Token(Token = "0x400DD14")]
    [FieldOffset(Offset = "0x7C")]
    private Vector4 _prevWindTimeScaledVector;

    [Token(Token = "0x170023CA")]
    private static CameraEvent CalculationEvent
    {
        [Token(Token = "0x600F654")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F654 token=0x600F654 RVA=0xB5BA30"); }
    }

    [Token(Token = "0x600F655")]
    [Address(RVA = "0xE29370", Offset = "0xE27D70", VA = "0x180E29370")]
    internal static WindCalculator Create(ComputeShader windShader, WindParamsSet[] windParams, float windIdleSway = 0.3f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F655 token=0x600F655 RVA=0xE29370");
    }

    [Token(Token = "0x600F656")]
    [Address(RVA = "0xE29400", Offset = "0xE27E00", VA = "0x180E29400", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F656 token=0x600F656 RVA=0xE29400");
    }

    [Token(Token = "0x600F657")]
    [Address(RVA = "0xE29560", Offset = "0xE27F60", VA = "0x180E29560")]
    private void Init(ComputeShader windShader, WindParamsSet[] paramsSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F657 token=0x600F657 RVA=0xE29560");
    }

    [Token(Token = "0x600F658")]
    [Address(RVA = "0xE29AD0", Offset = "0xE284D0", VA = "0x180E29AD0")]
    private void OnCameraChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F658 token=0x600F658 RVA=0xE29AD0");
    }

    [Token(Token = "0x600F659")]
    [Address(RVA = "0xE29AF0", Offset = "0xE284F0", VA = "0x180E29AF0")]
    private void AddToCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F659 token=0x600F659 RVA=0xE29AF0");
    }

    [Token(Token = "0x600F65A")]
    [Address(RVA = "0xE29E30", Offset = "0xE28830", VA = "0x180E29E30")]
    private void RemoveFromCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F65A token=0x600F65A RVA=0xE29E30");
    }

    [Token(Token = "0x600F65B")]
    [Address(RVA = "0xE2A180", Offset = "0xE28B80", VA = "0x180E2A180")]
    internal void SetWind(Vector2 wind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F65B token=0x600F65B RVA=0xE2A180");
    }

    [Token(Token = "0x600F65C")]
    [Address(RVA = "0xE2A200", Offset = "0xE28C00", VA = "0x180E2A200")]
    private void OnPreCull(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F65C token=0x600F65C RVA=0xE2A200");
    }

    [Token(Token = "0x600F65D")]
    [Address(RVA = "0xE2A5B0", Offset = "0xE28FB0", VA = "0x180E2A5B0")]
    private void SetupFoliage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F65D token=0x600F65D RVA=0xE2A5B0");
    }

    [Token(Token = "0x600F65E")]
    [Address(RVA = "0xE2A790", Offset = "0xE29190", VA = "0x180E2A790")]
    private void SetupImpostors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F65E token=0x600F65E RVA=0xE2A790");
    }

    [Token(Token = "0x600F65F")]
    [Address(RVA = "0xE2A8A0", Offset = "0xE292A0", VA = "0x180E2A8A0")]
    private void SetupCalculation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F65F token=0x600F65F RVA=0xE2A8A0");
    }

    [Token(Token = "0x600F660")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WindCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F660 token=0x600F660 RVA=0x6C2000");
    }

    [Token(Token = "0x600F661")]
    [Address(RVA = "0xE2AC70", Offset = "0xE29670", VA = "0x180E2AC70")]
    static WindCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F661 token=0x600F661 RVA=0xE2AC70");
    }
}
