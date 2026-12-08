// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000284")]
public class BotsConnections
{
    [Token(Token = "0x2000285")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4000D02")]
        [FieldOffset(Offset = "0x10")]
        public BotsConnections _003C_003E4__this;

        [Token(Token = "0x4000D03")]
        [FieldOffset(Offset = "0x18")]
        public BotOwner bot;

        [Token(Token = "0x4000D04")]
        [FieldOffset(Offset = "0x20")]
        public Action<IBotOwner, FollowerStatusChange> _003C_003E9__2;

        [Token(Token = "0x6000E9D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9D token=0x6000E9D RVA=0x6C2000");
        }

        [Token(Token = "0x6000E9E")]
        [Address(RVA = "0x22BC9B0", Offset = "0x22BB3B0", VA = "0x1822BC9B0")]
        internal void _003CAddPerson_003Eb__0(IBotOwner follower, FollowerStatusChange status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9E token=0x6000E9E RVA=0x22BC9B0");
        }

        [Token(Token = "0x6000E9F")]
        [Address(RVA = "0x22BC9E0", Offset = "0x22BB3E0", VA = "0x1822BC9E0")]
        internal void _003CAddPerson_003Eb__1(BotOwner owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9F token=0x6000E9F RVA=0x22BC9E0");
        }

        [Token(Token = "0x6000EA0")]
        [Address(RVA = "0x22BC9B0", Offset = "0x22BB3B0", VA = "0x1822BC9B0")]
        internal void _003CAddPerson_003Eb__2(IBotOwner follower, FollowerStatusChange b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA0 token=0x6000EA0 RVA=0x22BC9B0");
        }
    }

    [Token(Token = "0x4000CFA")]
    private const float DELAY_TO_CHECK = 2f;

    [Token(Token = "0x4000CFB")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<BotOwner, List<BotOwner>> _bots;

    [Token(Token = "0x4000CFC")]
    [FieldOffset(Offset = "0x18")]
    private TimerManager.ITimer _timer;

    [Token(Token = "0x4000CFD")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<IPlayer, Dictionary<IPlayer, BotsPairData>> _data;

    [Token(Token = "0x4000CFE")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<BotsPairData> _allPairs;

    [Token(Token = "0x4000CFF")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<IPlayer> _toRemove;

    [Token(Token = "0x4000D00")]
    [FieldOffset(Offset = "0x38")]
    private bool _haveSmtToRemove;

    [Token(Token = "0x4000D01")]
    [FieldOffset(Offset = "0x39")]
    private bool _isActive;

    [Token(Token = "0x6000E90")]
    [Address(RVA = "0x216B430", Offset = "0x2169E30", VA = "0x18216B430")]
    public BotsConnections()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E90 token=0x6000E90 RVA=0x216B430");
    }

    [Token(Token = "0x6000E91")]
    [Address(RVA = "0x216B620", Offset = "0x216A020", VA = "0x18216B620")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E91 token=0x6000E91 RVA=0x216B620");
    }

    [Token(Token = "0x6000E92")]
    [Address(RVA = "0x2137980", Offset = "0x2136380", VA = "0x182137980")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E92 token=0x6000E92 RVA=0x2137980");
    }

    [Token(Token = "0x6000E93")]
    [Address(RVA = "0x216B7C0", Offset = "0x216A1C0", VA = "0x18216B7C0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E93 token=0x6000E93 RVA=0x216B7C0");
    }

    [Token(Token = "0x6000E94")]
    [Address(RVA = "0x216BA70", Offset = "0x216A470", VA = "0x18216BA70")]
    public void AddPerson(IPlayer gamePerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E94 token=0x6000E94 RVA=0x216BA70");
    }

    [Token(Token = "0x6000E95")]
    [Address(RVA = "0x216C050", Offset = "0x216AA50", VA = "0x18216C050")]
    public void Remove(IPlayer gamePerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E95 token=0x6000E95 RVA=0x216C050");
    }

    [Token(Token = "0x6000E96")]
    [Address(RVA = "0x216C0D0", Offset = "0x216AAD0", VA = "0x18216C0D0")]
    [CanBeNull]
    public BotsPairData GetClosest(IPlayer gamePerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E96 token=0x6000E96 RVA=0x216C0D0");
    }

    [Token(Token = "0x6000E97")]
    [Address(RVA = "0x216C300", Offset = "0x216AD00", VA = "0x18216C300")]
    public List<BotsPairData> GetClosest(IPlayer gamePerson, float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E97 token=0x6000E97 RVA=0x216C300");
    }

    [Token(Token = "0x6000E98")]
    [Address(RVA = "0x216C580", Offset = "0x216AF80", VA = "0x18216C580")]
    private void UpdateData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E98 token=0x6000E98 RVA=0x216C580");
    }

    [Token(Token = "0x6000E99")]
    [Address(RVA = "0x216C5B0", Offset = "0x216AFB0", VA = "0x18216C5B0")]
    private void CheckAllBossFollowers(BotOwner boss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E99 token=0x6000E99 RVA=0x216C5B0");
    }

    [Token(Token = "0x6000E9A")]
    [Address(RVA = "0x216C730", Offset = "0x216B130", VA = "0x18216C730")]
    private void RemoveBossAndFollowerInteraction(BotsPairData botsPairData, BotOwner boss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9A token=0x6000E9A RVA=0x216C730");
    }

    [Token(Token = "0x6000E9B")]
    [Address(RVA = "0x216C8E0", Offset = "0x216B2E0", VA = "0x18216C8E0")]
    private void OnFollowerStatusChange(IBotOwner follower, BotOwner boss, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9B token=0x6000E9B RVA=0x216C8E0");
    }

    [Token(Token = "0x6000E9C")]
    [Address(RVA = "0x216CA90", Offset = "0x216B490", VA = "0x18216CA90")]
    private void RemoveInner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9C token=0x6000E9C RVA=0x216CA90");
    }
}
