// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002677")]
public class StashItemModel : MonoBehaviour
{
    [Token(Token = "0x400D786")]
    [FieldOffset(Offset = "0x20")]
    protected GameObject _prefab;

    [Token(Token = "0x400D787")]
    [FieldOffset(Offset = "0x28")]
    protected Transform _rotationPivot;

    [Token(Token = "0x400D788")]
    [FieldOffset(Offset = "0x30")]
    private LODGroup _lodGroup;

    [Token(Token = "0x600F11F")]
    [Address(RVA = "0xDC2AC0", Offset = "0xDC14C0", VA = "0x180DC2AC0", Slot = "4")]
    public virtual void Init(GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F11F token=0x600F11F RVA=0xDC2AC0");
    }

    [Token(Token = "0x600F120")]
    [Address(RVA = "0xDC3400", Offset = "0xDC1E00", VA = "0x180DC3400")]
    private void SetupTransform(GameObject prefab, Transform parent, Quaternion originalRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F120 token=0x600F120 RVA=0xDC3400");
    }

    [Token(Token = "0x600F121")]
    [Address(RVA = "0xDC3900", Offset = "0xDC2300", VA = "0x180DC3900", Slot = "5")]
    protected virtual Quaternion ConfigurePrefabRotation(GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F121 token=0x600F121 RVA=0xDC3900");
    }

    [Token(Token = "0x600F122")]
    [Address(RVA = "0xDC3A70", Offset = "0xDC2470", VA = "0x180DC3A70", Slot = "6")]
    protected virtual Vector3 ConfigurePrefabPosition(Vector3 localBoundsMin, Vector3 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F122 token=0x600F122 RVA=0xDC3A70");
    }

    [Token(Token = "0x600F123")]
    [Address(RVA = "0xDC3AE0", Offset = "0xDC24E0", VA = "0x180DC3AE0", Slot = "7")]
    protected virtual Vector3 ConfigureRotationPivotPosition(Vector3 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F123 token=0x600F123 RVA=0xDC3AE0");
    }

    [Token(Token = "0x600F124")]
    [Address(RVA = "0xDC3B00", Offset = "0xDC2500", VA = "0x180DC3B00", Slot = "8")]
    public virtual void SetRotation(ItemRotation rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F124 token=0x600F124 RVA=0xDC3B00");
    }

    [Token(Token = "0x600F125")]
    [Address(RVA = "0xDC3BE0", Offset = "0xDC25E0", VA = "0x180DC3BE0")]
    private void SetLayerAllChildren(Transform root, int layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F125 token=0x600F125 RVA=0xDC3BE0");
    }

    [Token(Token = "0x600F126")]
    [Address(RVA = "0xDC3E00", Offset = "0xDC2800", VA = "0x180DC3E00")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F126 token=0x600F126 RVA=0xDC3E00");
    }

    [Token(Token = "0x600F127")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public StashItemModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F127 token=0x600F127 RVA=0x6C3700");
    }
}
