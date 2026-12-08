// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000367")]
public class BotSmokeGrenade : BotData
{
    [Token(Token = "0x40011D3")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<int> _affectedSmokes;

    [Token(Token = "0x40011D4")]
    [FieldOffset(Offset = "0x20")]
    private BotSettingsInGameModif _smokeModif;

    [Token(Token = "0x40011D5")]
    [FieldOffset(Offset = "0x28")]
    private AISmokeGrenadePlace _lastPlace;

    [Token(Token = "0x40011D6")]
    [FieldOffset(Offset = "0x30")]
    private bool _willShootToSmoke;

    [Token(Token = "0x40011D7")]
    [FieldOffset(Offset = "0x34")]
    private float _nextCheckTime;

    [Token(Token = "0x40011D8")]
    [FieldOffset(Offset = "0x38")]
    private float _smokeEndTime;

    [Token(Token = "0x40011D9")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private bool IsInSmoke__BackingField;

    [Token(Token = "0x170004F8")]
    public bool IsInSmoke
    {
        [Token(Token = "0x6001661")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001661 nativeRVA=0xBD7B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInSmoke__BackingField;
        }
        [Token(Token = "0x6001662")]
        [Address(RVA = "0xC1C790", Offset = "0xC1B190", VA = "0x180C1C790")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001662 nativeRVA=0xC1C790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInSmoke__BackingField = value;
        }
    }

    [Token(Token = "0x170004F9")]
    public Vector3 PlaceToShoot
    {
        [Token(Token = "0x6001663")]
        [Address(RVA = "0xC1C7A0", Offset = "0xC1B1A0", VA = "0x180C1C7A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001663 token=0x6001663 RVA=0xC1C7A0"); }
    }

    [Token(Token = "0x6001664")]
    [Address(RVA = "0xC1C850", Offset = "0xC1B250", VA = "0x180C1C850")]
    public BotSmokeGrenade(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001664 token=0x6001664 RVA=0xC1C850");
    }

    [Token(Token = "0x6001665")]
    [Address(RVA = "0xC1C970", Offset = "0xC1B370", VA = "0x180C1C970")]
    public void SmokeEnter(int throwableId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001665 token=0x6001665 RVA=0xC1C970");
    }

    [Token(Token = "0x6001666")]
    [Address(RVA = "0xC1C9F0", Offset = "0xC1B3F0", VA = "0x180C1C9F0")]
    public void SmokeExit(int throwableId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001666 token=0x6001666 RVA=0xC1C9F0");
    }

    [Token(Token = "0x6001667")]
    [Address(RVA = "0xC1CA60", Offset = "0xC1B460", VA = "0x180C1CA60")]
    public bool ShallShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001667 token=0x6001667 RVA=0xC1CA60");
    }

    [Token(Token = "0x6001668")]
    [Address(RVA = "0xC1D1C0", Offset = "0xC1BBC0", VA = "0x180C1D1C0")]
    public void AddSmokeGrenadeData(AISmokeGrenadePlace place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001668 token=0x6001668 RVA=0xC1D1C0");
    }

    [Token(Token = "0x6001669")]
    [Address(RVA = "0xC1D6C0", Offset = "0xC1C0C0", VA = "0x180C1D6C0")]
    private void CheckSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001669 token=0x6001669 RVA=0xC1D6C0");
    }
}
