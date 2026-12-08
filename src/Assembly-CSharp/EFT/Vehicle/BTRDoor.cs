// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Serializable]
[Token(Token = "0x20031F6")]
public class BTRDoor : IDisposable
{
    [Token(Token = "0x40102C4")]
    [FieldOffset(Offset = "0x10")]
    public Quaternion CloseRotation;

    [Token(Token = "0x40102C5")]
    [FieldOffset(Offset = "0x20")]
    public Quaternion OpenRotation;

    [Token(Token = "0x40102C6")]
    [FieldOffset(Offset = "0x30")]
    public Transform HingeTransform;

    [Token(Token = "0x40102C7")]
    [FieldOffset(Offset = "0x38")]
    public HysteresisFilter Filter;

    [Token(Token = "0x40102C8")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsOpen__BackingField;

    [Token(Token = "0x170030C9")]
    public bool IsOpen
    {
        [Token(Token = "0x6012F40")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012F40 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsOpen__BackingField;
        }
        [Token(Token = "0x6012F41")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06012F41 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsOpen__BackingField = value;
        }
    }

    [Token(Token = "0x6012F42")]
    [Address(RVA = "0x11CD290", Offset = "0x11CBC90", VA = "0x1811CD290")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F42 token=0x6012F42 RVA=0x11CD290");
    }

    [Token(Token = "0x6012F43")]
    [Address(RVA = "0x11CD3C0", Offset = "0x11CBDC0", VA = "0x1811CD3C0")]
    public void Set(bool isOn, bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F43 token=0x6012F43 RVA=0x11CD3C0");
    }

    [Token(Token = "0x6012F44")]
    [Address(RVA = "0x11CD400", Offset = "0x11CBE00", VA = "0x1811CD400", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F44 token=0x6012F44 RVA=0x11CD400");
    }

    [Token(Token = "0x6012F45")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void OnEnd(bool onEnabled, bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F45 token=0x6012F45 RVA=0x6C2000");
    }

    [Token(Token = "0x6012F46")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BTRDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F46 token=0x6012F46 RVA=0x6C2000");
    }

    [Token(Token = "0x6012F47")]
    [Address(RVA = "0x11CD5B0", Offset = "0x11CBFB0", VA = "0x1811CD5B0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__8_0(float x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F47 token=0x6012F47 RVA=0x11CD5B0");
    }
}
