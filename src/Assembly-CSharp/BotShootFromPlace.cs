// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000366")]
public class BotShootFromPlace : BotData
{
    [Token(Token = "0x40011D0")]
    [FieldOffset(Offset = "0x18")]
    private float _nextPosibleCheck;

    [Token(Token = "0x40011D1")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool CanShootSit__BackingField;

    [Token(Token = "0x40011D2")]
    [FieldOffset(Offset = "0x1D")]
    [CompilerGenerated]
    private bool CanShootLay__BackingField;

    [Token(Token = "0x170004F6")]
    public bool CanShootSit
    {
        [Token(Token = "0x600165B")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600165B nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanShootSit__BackingField;
        }
        [Token(Token = "0x600165C")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600165C nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanShootSit__BackingField = value;
        }
    }

    [Token(Token = "0x170004F7")]
    public bool CanShootLay
    {
        [Token(Token = "0x600165D")]
        [Address(RVA = "0xC1C430", Offset = "0xC1AE30", VA = "0x180C1C430")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600165D nativeRVA=0xC1C430.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanShootLay__BackingField;
        }
        [Token(Token = "0x600165E")]
        [Address(RVA = "0xC1C440", Offset = "0xC1AE40", VA = "0x180C1C440")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600165E nativeRVA=0xC1C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanShootLay__BackingField = value;
        }
    }

    [Token(Token = "0x600165F")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotShootFromPlace(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600165F token=0x600165F RVA=0x700780");
    }

    [Token(Token = "0x6001660")]
    [Address(RVA = "0xC1C450", Offset = "0xC1AE50", VA = "0x180C1C450")]
    public void CheckTarget(Vector3 target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001660 token=0x6001660 RVA=0xC1C450");
    }
}
