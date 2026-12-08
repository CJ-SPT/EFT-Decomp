// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x20000FC")]
public class Underwater
{
    [Token(Token = "0x40007C6")]
    [FieldOffset(Offset = "0x10")]
    private readonly Water _feature;

    [Token(Token = "0x40007C7")]
    [FieldOffset(Offset = "0x18")]
    private readonly UnderwaterSettings _settings;

    [Token(Token = "0x40007C8")]
    [FieldOffset(Offset = "0x20")]
    private readonly Vector3[] _frustumCorners;

    [Token(Token = "0x40007C9")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _waterMaskMaterial;

    [Token(Token = "0x40007CA")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _underwaterMaterial;

    [Token(Token = "0x40007CB")]
    [FieldOffset(Offset = "0x38")]
    private readonly Material _blurMaterial;

    [Token(Token = "0x40007CC")]
    [FieldOffset(Offset = "0x40")]
    private GraphicsFormat _colorFormat;

    [Token(Token = "0x40007CD")]
    [FieldOffset(Offset = "0x44")]
    private Matrix4x4 _frustumCornersArray;

    [Token(Token = "0x40007CE")]
    [FieldOffset(Offset = "0x84")]
    private int _lastBlurIteration;

    [Token(Token = "0x40007CF")]
    [FieldOffset(Offset = "0x88")]
    private int _activeBlurIteration;

    [Token(Token = "0x40007D0")]
    [FieldOffset(Offset = "0x90")]
    private int[] _downsampleTextureIds;

    [Token(Token = "0x40007D1")]
    [FieldOffset(Offset = "0x98")]
    private int[] _upsampleTextureIds;

    [Token(Token = "0x40007D2")]
    [FieldOffset(Offset = "0xA0")]
    private int _width;

    [Token(Token = "0x40007D3")]
    [FieldOffset(Offset = "0xA4")]
    private int _height;

    [Token(Token = "0x170002FB")]
    private bool IsValid
    {
        [Token(Token = "0x60006E7")]
        [Address(RVA = "0x4AC2510", Offset = "0x4AC0F10", VA = "0x184AC2510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006E7 token=0x60006E7 RVA=0x4AC2510"); }
    }

    [Token(Token = "0x170002FC")]
    public bool Enabled
    {
        [Token(Token = "0x60006E8")]
        [Address(RVA = "0x4AC2560", Offset = "0x4AC0F60", VA = "0x184AC2560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006E8 token=0x60006E8 RVA=0x4AC2560"); }
    }

    [Token(Token = "0x60006E9")]
    [Address(RVA = "0x4AC2590", Offset = "0x4AC0F90", VA = "0x184AC2590")]
    public Underwater(Water feature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006E9 token=0x60006E9 RVA=0x4AC2590");
    }

    [Token(Token = "0x60006EA")]
    [Address(RVA = "0x4AC28F0", Offset = "0x4AC12F0", VA = "0x184AC28F0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006EA token=0x60006EA RVA=0x4AC28F0");
    }

    [Token(Token = "0x60006EB")]
    [Address(RVA = "0x4AC2970", Offset = "0x4AC1370", VA = "0x184AC2970")]
    public void Prepare(RenderTextureDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006EB token=0x60006EB RVA=0x4AC2970");
    }

    [Token(Token = "0x60006EC")]
    [Address(RVA = "0x4AC29A0", Offset = "0x4AC13A0", VA = "0x184AC29A0")]
    public void Render(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006EC token=0x60006EC RVA=0x4AC29A0");
    }

    [Token(Token = "0x60006ED")]
    [Address(RVA = "0x4AC2C90", Offset = "0x4AC1690", VA = "0x184AC2C90")]
    private void Configure(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006ED token=0x60006ED RVA=0x4AC2C90");
    }

    [Token(Token = "0x60006EE")]
    [Address(RVA = "0x4AC2CF0", Offset = "0x4AC16F0", VA = "0x184AC2CF0")]
    private void Update(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006EE token=0x60006EE RVA=0x4AC2CF0");
    }

    [Token(Token = "0x60006EF")]
    [Address(RVA = "0x4AC2D50", Offset = "0x4AC1750", VA = "0x184AC2D50")]
    private void RenderMask(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006EF token=0x60006EF RVA=0x4AC2D50");
    }

    [Token(Token = "0x60006F0")]
    [Address(RVA = "0x4AC3290", Offset = "0x4AC1C90", VA = "0x184AC3290")]
    private void UnderwaterFog(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F0 token=0x60006F0 RVA=0x4AC3290");
    }

    [Token(Token = "0x60006F1")]
    [Address(RVA = "0x4AC3420", Offset = "0x4AC1E20", VA = "0x184AC3420")]
    private void Cleanup(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F1 token=0x60006F1 RVA=0x4AC3420");
    }

    [Token(Token = "0x60006F2")]
    [Address(RVA = "0x4AC36D0", Offset = "0x4AC20D0", VA = "0x184AC36D0")]
    private void UpdateUnderwaterColor(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F2 token=0x60006F2 RVA=0x4AC36D0");
    }

    [Token(Token = "0x60006F3")]
    [Address(RVA = "0x4AC3A80", Offset = "0x4AC2480", VA = "0x184AC3A80")]
    private void UpdateUnderwaterDepth(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F3 token=0x60006F3 RVA=0x4AC3A80");
    }

    [Token(Token = "0x60006F4")]
    [Address(RVA = "0x4AC3F30", Offset = "0x4AC2930", VA = "0x184AC3F30")]
    private void UpdateUnderwaterScattering(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F4 token=0x60006F4 RVA=0x4AC3F30");
    }

    [Token(Token = "0x60006F5")]
    [Address(RVA = "0x4AC4200", Offset = "0x4AC2C00", VA = "0x184AC4200")]
    private void UpdateUnderwaterAbsorption(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F5 token=0x60006F5 RVA=0x4AC4200");
    }

    [Token(Token = "0x60006F6")]
    [Address(RVA = "0x4AC4530", Offset = "0x4AC2F30", VA = "0x184AC4530")]
    private void UpdateUnderwaterRefraction(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F6 token=0x60006F6 RVA=0x4AC4530");
    }

    [Token(Token = "0x60006F7")]
    [Address(RVA = "0x4AC4720", Offset = "0x4AC3120", VA = "0x184AC4720")]
    private void SetupMatrix(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F7 token=0x60006F7 RVA=0x4AC4720");
    }

    [Token(Token = "0x60006F8")]
    [Address(RVA = "0x4AC4B00", Offset = "0x4AC3500", VA = "0x184AC4B00")]
    private void SetupFrustum(Camera camera, CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F8 token=0x60006F8 RVA=0x4AC4B00");
    }

    [Token(Token = "0x60006F9")]
    [Address(RVA = "0x4AC5210", Offset = "0x4AC3C10", VA = "0x184AC5210")]
    private void SetupCameraColorTarget(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006F9 token=0x60006F9 RVA=0x4AC5210");
    }

    [Token(Token = "0x60006FA")]
    [Address(RVA = "0x4AC5460", Offset = "0x4AC3E60", VA = "0x184AC5460")]
    private void BlurCameraColorTarget(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FA token=0x60006FA RVA=0x4AC5460");
    }

    [Token(Token = "0x60006FB")]
    [Address(RVA = "0x4AC5F80", Offset = "0x4AC4980", VA = "0x184AC5F80")]
    private void ReleaseBlurTargets(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FB token=0x60006FB RVA=0x4AC5F80");
    }

    [Token(Token = "0x60006FC")]
    [Address(RVA = "0x4AC6130", Offset = "0x4AC4B30", VA = "0x184AC6130")]
    private void EnsureBlurIds(int iterations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FC token=0x60006FC RVA=0x4AC6130");
    }
}
