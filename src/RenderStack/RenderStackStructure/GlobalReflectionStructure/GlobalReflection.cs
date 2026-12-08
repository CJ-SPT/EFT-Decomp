// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.GlobalReflectionStructure;

[Token(Token = "0x2000281")]
public class GlobalReflection : IFeature
{
    [Token(Token = "0x4001104")]
    [FieldOffset(Offset = "0x0")]
    public static readonly int MyGlobalReflectionProbeID;

    [Token(Token = "0x4001105")]
    [FieldOffset(Offset = "0x10")]
    private readonly GlobalReflectionProfile _profile;

    [Token(Token = "0x4001106")]
    [FieldOffset(Offset = "0x18")]
    private readonly RenderTexture _cubeRT;

    [Token(Token = "0x4001107")]
    [FieldOffset(Offset = "0x20")]
    private readonly Camera _cubemapCamera;

    [Token(Token = "0x4001108")]
    [FieldOffset(Offset = "0x28")]
    private int _faceNum;

    [Token(Token = "0x4001109")]
    [FieldOffset(Offset = "0x2C")]
    private float _nextRenderTime;

    [Token(Token = "0x60010D6")]
    [Address(RVA = "0x4B5D5A0", Offset = "0x4B5BFA0", VA = "0x184B5D5A0")]
    public GlobalReflection(GlobalReflectionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D6 token=0x60010D6 RVA=0x4B5D5A0");
    }

    [Token(Token = "0x60010D7")]
    [Address(RVA = "0x4B5D7E0", Offset = "0x4B5C1E0", VA = "0x184B5D7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D7 token=0x60010D7 RVA=0x4B5D7E0");
    }

    [Token(Token = "0x60010D8")]
    [Address(RVA = "0x4B5D920", Offset = "0x4B5C320", VA = "0x184B5D920", Slot = "5")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D8 token=0x60010D8 RVA=0x4B5D920");
    }

    [Token(Token = "0x60010D9")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D9 token=0x60010D9 RVA=0x6C36F0");
    }

    [Token(Token = "0x60010DA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DA token=0x60010DA RVA=0x6C2000");
    }

    [Token(Token = "0x60010DB")]
    [Address(RVA = "0x4B5DA80", Offset = "0x4B5C480", VA = "0x184B5DA80", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DB token=0x60010DB RVA=0x4B5DA80");
    }

    [Token(Token = "0x60010DC")]
    [Address(RVA = "0x4B5DC90", Offset = "0x4B5C690", VA = "0x184B5DC90")]
    private void RenderToCubemap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DC token=0x60010DC RVA=0x4B5DC90");
    }

    [Token(Token = "0x60010DD")]
    [Address(RVA = "0x4B5DDC0", Offset = "0x4B5C7C0", VA = "0x184B5DDC0")]
    private Camera CreateCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DD token=0x60010DD RVA=0x4B5DDC0");
    }

    [Token(Token = "0x60010DE")]
    [Address(RVA = "0x4B5E120", Offset = "0x4B5CB20", VA = "0x184B5E120")]
    static GlobalReflection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010DE token=0x60010DE RVA=0x4B5E120");
    }
}
