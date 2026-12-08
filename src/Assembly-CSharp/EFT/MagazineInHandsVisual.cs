// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B93")]
public abstract class MagazineInHandsVisual
{
    [Token(Token = "0x400A064")]
    protected const string PATRON_BONE_NAME = "patron_";

    [Token(Token = "0x400A065")]
    [FieldOffset(Offset = "0x10")]
    protected Magazine _magazine;

    [Token(Token = "0x400A066")]
    [FieldOffset(Offset = "0x18")]
    protected GameObject _gameObject;

    [Token(Token = "0x400A067")]
    [FieldOffset(Offset = "0x20")]
    protected bool _isAnimated;

    [Token(Token = "0x600B474")]
    [Address(RVA = "0x8654B0", Offset = "0x863EB0", VA = "0x1808654B0")]
    public void Init(GameObject gameObject, Magazine magazine, bool isAnimated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B474 token=0x600B474 RVA=0x8654B0");
    }

    [Token(Token = "0x600B475")]
    [Address(RVA = "0x8655A0", Offset = "0x863FA0", VA = "0x1808655A0")]
    public void OnReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B475 token=0x600B475 RVA=0x8655A0");
    }

    [Token(Token = "0x600B476")]
    public abstract void Update();

    [Token(Token = "0x600B477")]
    [Address(RVA = "0x8655E0", Offset = "0x863FE0", VA = "0x1808655E0", Slot = "5")]
    protected virtual void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B477 token=0x600B477 RVA=0x8655E0");
    }

    [Token(Token = "0x600B478")]
    protected abstract void InitializeVisualOnStart();

    [Token(Token = "0x600B479")]
    protected abstract void ReturnVisualPartsToPool();

    [Token(Token = "0x600B47A")]
    protected abstract void CacheDataTransforms();

    [Token(Token = "0x600B47B")]
    protected abstract void RefreshVisualParts();

    [Token(Token = "0x600B47C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected MagazineInHandsVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B47C token=0x600B47C RVA=0x6C2000");
    }
}
