// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200030F")]
public class PlayerWarnData
{
    [Token(Token = "0x4000FCC")]
    [FieldOffset(Offset = "0x10")]
    public float ComeInsideTime;

    [Token(Token = "0x4000FCD")]
    [FieldOffset(Offset = "0x14")]
    public float WarnedTime;

    [Token(Token = "0x4000FCE")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float StartWarnedTime__BackingField;

    [Token(Token = "0x4000FCF")]
    [FieldOffset(Offset = "0x1C")]
    private bool comeOut;

    [Token(Token = "0x4000FD0")]
    [FieldOffset(Offset = "0x1D")]
    private bool _startWarnedTimeSet;

    [Token(Token = "0x4000FD1")]
    [FieldOffset(Offset = "0x20")]
    private int comesInsideTimes;

    [Token(Token = "0x4000FD2")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<int, int> _looksDictionary;

    [Token(Token = "0x17000489")]
    public float StartWarnedTime
    {
        [Token(Token = "0x6001384")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001384 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartWarnedTime__BackingField;
        }
        [Token(Token = "0x6001385")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001385 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StartWarnedTime__BackingField = value;
        }
    }

    [Token(Token = "0x6001386")]
    [Address(RVA = "0x8B9AB0", Offset = "0x8B84B0", VA = "0x1808B9AB0")]
    public PlayerWarnData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001386 token=0x6001386 RVA=0x8B9AB0");
    }

    [Token(Token = "0x6001387")]
    [Address(RVA = "0x8B9BB0", Offset = "0x8B85B0", VA = "0x1808B9BB0")]
    public bool ShallAttack(BotOwner boss, IPlayer targetPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001387 token=0x6001387 RVA=0x8B9BB0");
    }

    [Token(Token = "0x6001388")]
    [Address(RVA = "0x8B9E50", Offset = "0x8B8850", VA = "0x1808B9E50")]
    public void ComeAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001388 token=0x6001388 RVA=0x8B9E50");
    }

    [Token(Token = "0x6001389")]
    [Address(RVA = "0x8B9E60", Offset = "0x8B8860", VA = "0x1808B9E60")]
    public void SetStartWarnTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001389 token=0x6001389 RVA=0x8B9E60");
    }

    [Token(Token = "0x600138A")]
    [Address(RVA = "0x8B9EC0", Offset = "0x8B88C0", VA = "0x1808B9EC0")]
    public void Return()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138A token=0x600138A RVA=0x8B9EC0");
    }

    [Token(Token = "0x600138B")]
    [Address(RVA = "0x8B9F30", Offset = "0x8B8930", VA = "0x1808B9F30")]
    private int AddLooks(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138B token=0x600138B RVA=0x8B9F30");
    }

    [Token(Token = "0x600138C")]
    [Address(RVA = "0x8BA090", Offset = "0x8B8A90", VA = "0x1808BA090")]
    private void SetZero(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138C token=0x600138C RVA=0x8BA090");
    }

    [Token(Token = "0x600138D")]
    [Address(RVA = "0x8BA180", Offset = "0x8B8B80", VA = "0x1808BA180")]
    private bool IsLookTooMuch(BotOwner boss, IPlayer targetPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138D token=0x600138D RVA=0x8BA180");
    }

    [Token(Token = "0x600138E")]
    [Address(RVA = "0x8BA2E0", Offset = "0x8B8CE0", VA = "0x1808BA2E0")]
    private bool LookTooMuchSubCheck(IBotOwner bot, IPlayer targetPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138E token=0x600138E RVA=0x8BA2E0");
    }

    [Token(Token = "0x600138F")]
    [Address(RVA = "0x8BA640", Offset = "0x8B9040", VA = "0x1808BA640")]
    private bool CheckLookAtMe(IBotOwner bot, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138F token=0x600138F RVA=0x8BA640");
    }
}
