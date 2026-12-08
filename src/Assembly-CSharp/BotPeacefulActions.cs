// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200058C")]
public class BotPeacefulActions : BotData
{
    [Token(Token = "0x200058D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4001E84")]
        [FieldOffset(Offset = "0x10")]
        public BotPeacefulActions _003C_003E4__this;

        [Token(Token = "0x4001E85")]
        [FieldOffset(Offset = "0x18")]
        public EInteraction gestus;

        [Token(Token = "0x4001E86")]
        [FieldOffset(Offset = "0x20")]
        public BotsPairData pairData;

        [Token(Token = "0x6002954")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002954 token=0x6002954 RVA=0x6C2000");
        }

        [Token(Token = "0x6002955")]
        [Address(RVA = "0x1B1F750", Offset = "0x1B1E150", VA = "0x181B1F750")]
        internal void _003CSetActiveAction_003Eg__doAction_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002955 token=0x6002955 RVA=0x1B1F750");
        }
    }

    [Token(Token = "0x4001E7D")]
    private const float STANDART_DELAY = 1f;

    [Token(Token = "0x4001E7E")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<EInteraction> _list;

    [Token(Token = "0x4001E7F")]
    [FieldOffset(Offset = "0x20")]
    private float _nextGusture;

    [Token(Token = "0x4001E80")]
    [FieldOffset(Offset = "0x28")]
    private BotsPairData _activeData;

    [Token(Token = "0x4001E81")]
    [FieldOffset(Offset = "0x30")]
    private EInteraction _lastGesture;

    [Token(Token = "0x4001E82")]
    [FieldOffset(Offset = "0x31")]
    private bool _errorInited;

    [Token(Token = "0x4001E83")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<BotsPairData> m_OnStartPeacefulMove;

    [Token(Token = "0x17000673")]
    private BotGlobalPatrolSettings _patrolSettings
    {
        [Token(Token = "0x600294A")]
        [Address(RVA = "0xA5DD90", Offset = "0xA5C790", VA = "0x180A5DD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600294A token=0x600294A RVA=0xA5DD90"); }
    }

    [Token(Token = "0x1400004B")]
    public event Action<BotsPairData> OnStartPeacefulMove
    {
        [Token(Token = "0x6002948")]
        [Address(RVA = "0x1B1DDF0", Offset = "0x1B1C7F0", VA = "0x181B1DDF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002948 token=0x6002948 RVA=0x1B1DDF0"); }
        [Token(Token = "0x6002949")]
        [Address(RVA = "0x1B1DF00", Offset = "0x1B1C900", VA = "0x181B1DF00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002949 token=0x6002949 RVA=0x1B1DF00"); }
    }

    [Token(Token = "0x600294B")]
    [Address(RVA = "0x1B1E010", Offset = "0x1B1CA10", VA = "0x181B1E010")]
    public BotPeacefulActions(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600294B token=0x600294B RVA=0x1B1E010");
    }

    [Token(Token = "0x600294C")]
    [Address(RVA = "0x1B1E340", Offset = "0x1B1CD40", VA = "0x181B1E340")]
    public void StartDo(BotsPairData pairData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600294C token=0x600294C RVA=0x1B1E340");
    }

    [Token(Token = "0x600294D")]
    [Address(RVA = "0x1B1EDB0", Offset = "0x1B1D7B0", VA = "0x181B1EDB0")]
    public void SetActiveAction(BotsPairData pairData, EInteraction gestus, float delay = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600294D token=0x600294D RVA=0x1B1EDB0");
    }

    [Token(Token = "0x600294E")]
    [Address(RVA = "0x1B1EFC0", Offset = "0x1B1D9C0", VA = "0x181B1EFC0")]
    public bool HaveActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600294E token=0x600294E RVA=0x1B1EFC0");
    }

    [Token(Token = "0x600294F")]
    [Address(RVA = "0x1B1F0B0", Offset = "0x1B1DAB0", VA = "0x181B1F0B0")]
    public void UpdateAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600294F token=0x600294F RVA=0x1B1F0B0");
    }

    [Token(Token = "0x6002950")]
    [Address(RVA = "0x1B1F420", Offset = "0x1B1DE20", VA = "0x181B1F420")]
    public void RemovePlayer(IPlayer gamePerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002950 token=0x6002950 RVA=0x1B1F420");
    }

    [Token(Token = "0x6002951")]
    [Address(RVA = "0x1B1F460", Offset = "0x1B1DE60", VA = "0x181B1F460")]
    private void SetActiveData(BotsPairData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002951 token=0x6002951 RVA=0x1B1F460");
    }

    [Token(Token = "0x6002952")]
    [Address(RVA = "0x1B1F660", Offset = "0x1B1E060", VA = "0x181B1F660")]
    private void OnPairDataStops(BotsPairData obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002952 token=0x6002952 RVA=0x1B1F660");
    }

    [Token(Token = "0x6002953")]
    [Address(RVA = "0x1405380", Offset = "0x1403D80", VA = "0x181405380")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002953 token=0x6002953 RVA=0x1405380");
    }
}
