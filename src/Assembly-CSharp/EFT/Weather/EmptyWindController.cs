// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.SpeedTree;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x200274F")]
public class EmptyWindController : IWindController
{
    [Token(Token = "0x400DBD5")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float CloudWindMultiplier__BackingField;

    [Token(Token = "0x400DBD6")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private Vector2 RainWindMultiplier__BackingField;

    [Token(Token = "0x1700238B")]
    public float CloudWindMultiplier
    {
        [Token(Token = "0x600F576")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F576 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CloudWindMultiplier__BackingField;
        }
        [Token(Token = "0x600F577")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F577 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CloudWindMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x1700238C")]
    public Vector2 RainWindMultiplier
    {
        [Token(Token = "0x600F578")]
        [Address(RVA = "0xE17110", Offset = "0xE15B10", VA = "0x180E17110")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F578 token=0x600F578 RVA=0xE17110"); }
        [Token(Token = "0x600F579")]
        [Address(RVA = "0xE17130", Offset = "0xE15B30", VA = "0x180E17130")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F579 token=0x600F579 RVA=0xE17130"); }
    }

    [Token(Token = "0x600F575")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void SetWind(TreeWind.Settings[] windSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F575 token=0x600F575 RVA=0x6C2000");
    }

    [Token(Token = "0x600F57A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetWind(Vector2 weatherCurveWind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F57A token=0x600F57A RVA=0x6C2000");
    }

    [Token(Token = "0x600F57B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EmptyWindController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F57B token=0x600F57B RVA=0x6C2000");
    }
}
