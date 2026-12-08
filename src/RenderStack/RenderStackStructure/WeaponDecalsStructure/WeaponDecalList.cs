// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.WeaponDecalsStructure;

[Token(Token = "0x20000DE")]
internal sealed class WeaponDecalList : IDisposable
{
    [Token(Token = "0x40006E0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int LocalToWorldId;

    [Token(Token = "0x40006E1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int WorldToLocalId;

    [Token(Token = "0x40006E2")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ParametersId;

    [Token(Token = "0x40006E3")]
    [FieldOffset(Offset = "0x10")]
    private readonly Storage<WeaponDeferredDecal> _decals;

    [Token(Token = "0x40006E4")]
    [FieldOffset(Offset = "0x18")]
    private readonly GraphicsList<Matrix4x4> _localToWorld;

    [Token(Token = "0x40006E5")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<Matrix4x4> _worldToLocal;

    [Token(Token = "0x40006E6")]
    [FieldOffset(Offset = "0x28")]
    private readonly GraphicsList<Vector4> _parameters;

    [Token(Token = "0x170002A0")]
    public int Count
    {
        [Token(Token = "0x6000603")]
        [Address(RVA = "0x4AB3380", Offset = "0x4AB1D80", VA = "0x184AB3380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000603 token=0x6000603 RVA=0x4AB3380"); }
    }

    [Token(Token = "0x6000604")]
    [Address(RVA = "0x4AB33D0", Offset = "0x4AB1DD0", VA = "0x184AB33D0")]
    public WeaponDecalList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000604 token=0x6000604 RVA=0x4AB33D0");
    }

    [Token(Token = "0x6000605")]
    [Address(RVA = "0x4AB3790", Offset = "0x4AB2190", VA = "0x184AB3790")]
    public bool Add(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000605 token=0x6000605 RVA=0x4AB3790");
    }

    [Token(Token = "0x6000606")]
    [Address(RVA = "0x4AB37F0", Offset = "0x4AB21F0", VA = "0x184AB37F0")]
    public bool Remove(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000606 token=0x6000606 RVA=0x4AB37F0");
    }

    [Token(Token = "0x6000607")]
    [Address(RVA = "0x4AB3850", Offset = "0x4AB2250", VA = "0x184AB3850")]
    public void Changed(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000607 token=0x6000607 RVA=0x4AB3850");
    }

    [Token(Token = "0x6000608")]
    [Address(RVA = "0x4AB38B0", Offset = "0x4AB22B0", VA = "0x184AB38B0")]
    public int RemoveAll(Predicate<WeaponDeferredDecal> match)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000608 token=0x6000608 RVA=0x4AB38B0");
    }

    [Token(Token = "0x6000609")]
    [Address(RVA = "0x4AB3910", Offset = "0x4AB2310", VA = "0x184AB3910")]
    public void Update(out bool gpuBufferChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000609 token=0x6000609 RVA=0x4AB3910");
    }

    [Token(Token = "0x600060A")]
    [Address(RVA = "0x4AB3D70", Offset = "0x4AB2770", VA = "0x184AB3D70")]
    public void Bind(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060A token=0x600060A RVA=0x4AB3D70");
    }

    [Token(Token = "0x600060B")]
    [Address(RVA = "0x4AB3E70", Offset = "0x4AB2870", VA = "0x184AB3E70", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060B token=0x600060B RVA=0x4AB3E70");
    }

    [Token(Token = "0x600060C")]
    [Address(RVA = "0x4AB3F10", Offset = "0x4AB2910", VA = "0x184AB3F10")]
    private void AddInternal(WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060C token=0x600060C RVA=0x4AB3F10");
    }

    [Token(Token = "0x600060D")]
    [Address(RVA = "0x4AB4050", Offset = "0x4AB2A50", VA = "0x184AB4050")]
    private void RemoveInternal(int index, WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060D token=0x600060D RVA=0x4AB4050");
    }

    [Token(Token = "0x600060E")]
    [Address(RVA = "0x4AB40E0", Offset = "0x4AB2AE0", VA = "0x184AB40E0")]
    private void ChangedInternal(int index, WeaponDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060E token=0x600060E RVA=0x4AB40E0");
    }

    [Token(Token = "0x600060F")]
    [Address(RVA = "0x4AB41A0", Offset = "0x4AB2BA0", VA = "0x184AB41A0")]
    static WeaponDecalList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060F token=0x600060F RVA=0x4AB41A0");
    }
}
