// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000524")]
public class BotMoverStateMachine
{
    [Token(Token = "0x4001C70")]
    [FieldOffset(Offset = "0x10")]
    private BotOwner _owner;

    [Token(Token = "0x4001C71")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private BotMoverState CurrentMoverState__BackingField;

    [Token(Token = "0x4001C72")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<EBotMoverState, BotMoverState> _states;

    [Token(Token = "0x4001C73")]
    [FieldOffset(Offset = "0x28")]
    public Action<BotMoverState> OnStateChanged;

    [Token(Token = "0x17000625")]
    public BotMoverState CurrentMoverState
    {
        [Token(Token = "0x600266A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600266A nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentMoverState__BackingField;
        }
        [Token(Token = "0x600266B")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600266B token=0x600266B RVA=0x759C30"); }
    }

    [Token(Token = "0x17000626")]
    public BotMoverState DefaultMoverState
    {
        [Token(Token = "0x600266C")]
        [Address(RVA = "0x1AD2AD0", Offset = "0x1AD14D0", VA = "0x181AD2AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600266C token=0x600266C RVA=0x1AD2AD0"); }
    }

    [Token(Token = "0x600266D")]
    [Address(RVA = "0x1AD2B20", Offset = "0x1AD1520", VA = "0x181AD2B20")]
    public BotMoverStateMachine(BotOwner owner, BotMover botMover, AICoversData covers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600266D token=0x600266D RVA=0x1AD2B20");
    }

    [Token(Token = "0x600266E")]
    [Address(RVA = "0x1AD2D10", Offset = "0x1AD1710", VA = "0x181AD2D10")]
    private void AddState(BotOwner owner, EBotMoverState state, BotMover botMover, AICoversData covers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600266E token=0x600266E RVA=0x1AD2D10");
    }

    [Token(Token = "0x600266F")]
    [Address(RVA = "0x1AD2E00", Offset = "0x1AD1800", VA = "0x181AD2E00")]
    public void SetState(EBotMoverState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600266F token=0x600266F RVA=0x1AD2E00");
    }
}
