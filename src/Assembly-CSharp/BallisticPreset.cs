// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000776")]
public sealed class BallisticPreset
{
    [Token(Token = "0x4002C1F")]
    [FieldOffset(Offset = "0x10")]
    public string Name;

    [Token(Token = "0x4002C20")]
    [FieldOffset(Offset = "0x18")]
    public MaterialType MaterialType;

    [Token(Token = "0x4002C21")]
    [FieldOffset(Offset = "0x20")]
    public float[] values;

    [Token(Token = "0x4002C22")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("PenetrationLevel зависит от скейла")]
    public bool DependOnScale;

    [Token(Token = "0x4002C23")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("График множителя PenetrationLevel(value) от скейла(time)")]
    public AnimationCurve ScaleToPenetrationCurve;

    [Token(Token = "0x170008F7")]
    public float this[int i]
    {
        [Token(Token = "0x60035D5")]
        [Address(RVA = "0x1C3DFC0", Offset = "0x1C3C9C0", VA = "0x181C3DFC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035D5 token=0x60035D5 RVA=0x1C3DFC0"); }
        [Token(Token = "0x60035D6")]
        [Address(RVA = "0x1C3DFF0", Offset = "0x1C3C9F0", VA = "0x181C3DFF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035D6 token=0x60035D6 RVA=0x1C3DFF0"); }
    }

    [Token(Token = "0x60035D7")]
    [Address(RVA = "0x1C3E020", Offset = "0x1C3CA20", VA = "0x181C3E020")]
    public void ApplyScaleMult(BallisticCollider ballisticCollider, in Vector3 scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035D7 token=0x60035D7 RVA=0x1C3E020");
    }

    [Token(Token = "0x60035D8")]
    [Address(RVA = "0x1C3E0E0", Offset = "0x1C3CAE0", VA = "0x181C3E0E0")]
    public void ApplyPresetValues(BallisticCollider bCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035D8 token=0x60035D8 RVA=0x1C3E0E0");
    }

    [Token(Token = "0x60035D9")]
    [Address(RVA = "0x1C3E190", Offset = "0x1C3CB90", VA = "0x181C3E190")]
    public bool IsValid(BallisticCollider bCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035D9 token=0x60035D9 RVA=0x1C3E190");
    }

    [Token(Token = "0x60035DA")]
    [Address(RVA = "0x1C3E3D0", Offset = "0x1C3CDD0", VA = "0x181C3E3D0")]
    public BallisticPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060035DA token=0x60035DA RVA=0x1C3E3D0");
    }
}
