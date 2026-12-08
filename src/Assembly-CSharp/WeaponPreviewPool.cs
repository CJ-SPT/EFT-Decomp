// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.UI.WeaponModding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000CD5")]
public class WeaponPreviewPool : MonoBehaviour
{
    [Token(Token = "0x4004C5B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private WeaponPreview _weaponPreviewTemplate;

    [Token(Token = "0x4004C5C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _count;

    [Token(Token = "0x4004C5D")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<WeaponPreview> _availableWeaponPreviews;

    [Token(Token = "0x60058A0")]
    [Address(RVA = "0x1F2DC80", Offset = "0x1F2C680", VA = "0x181F2DC80")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058A0 token=0x60058A0 RVA=0x1F2DC80");
    }

    [Token(Token = "0x60058A1")]
    [Address(RVA = "0x1F2E190", Offset = "0x1F2CB90", VA = "0x181F2E190")]
    [CanBeNull]
    public WeaponPreview GetWeaponPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058A1 token=0x60058A1 RVA=0x1F2E190");
    }

    [Token(Token = "0x60058A2")]
    [Address(RVA = "0x1F2E310", Offset = "0x1F2CD10", VA = "0x181F2E310")]
    public void ReturnToPool(WeaponPreview weaponPreview)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058A2 token=0x60058A2 RVA=0x1F2E310");
    }

    [Token(Token = "0x60058A3")]
    [Address(RVA = "0x1F2E390", Offset = "0x1F2CD90", VA = "0x181F2E390")]
    public WeaponPreviewPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058A3 token=0x60058A3 RVA=0x1F2E390");
    }
}
