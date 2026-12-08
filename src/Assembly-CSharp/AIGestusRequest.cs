// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20002BE")]
public class AIGestusRequest
{
    [Token(Token = "0x4000E1E")]
    [FieldOffset(Offset = "0x10")]
    public IPlayer Requester;

    [Token(Token = "0x4000E1F")]
    [FieldOffset(Offset = "0x18")]
    public EInteraction? GestureByRequester;

    [Token(Token = "0x4000E20")]
    [FieldOffset(Offset = "0x20")]
    public BotOwner Executer;

    [Token(Token = "0x4000E21")]
    [FieldOffset(Offset = "0x28")]
    public AIRequestStage Executing;

    [Token(Token = "0x4000E22")]
    [FieldOffset(Offset = "0x2C")]
    private readonly float _expireTime;

    [Token(Token = "0x4000E23")]
    [FieldOffset(Offset = "0x30")]
    private float _finishExecutedTime;

    [Token(Token = "0x4000E24")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly AIPeaceRequestAnswer Answer__BackingField;

    [Token(Token = "0x1700041D")]
    public AIPeaceRequestAnswer Answer
    {
        [Token(Token = "0x6001055")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001055 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Answer__BackingField;
        }
    }

    [Token(Token = "0x1700041E")]
    public bool ShallDelete
    {
        [Token(Token = "0x6001056")]
        [Address(RVA = "0x243EE20", Offset = "0x243D820", VA = "0x18243EE20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001056 token=0x6001056 RVA=0x243EE20"); }
    }

    [Token(Token = "0x6001057")]
    [Address(RVA = "0x243EED0", Offset = "0x243D8D0", VA = "0x18243EED0")]
    public AIGestusRequest(IPlayer requester, EInteraction? gesture, AIPeaceRequestAnswer answer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001057 token=0x6001057 RVA=0x243EED0");
    }

    [Token(Token = "0x6001058")]
    [Address(RVA = "0x243F060", Offset = "0x243DA60", VA = "0x18243F060")]
    public void StartFirstExecuting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001058 token=0x6001058 RVA=0x243F060");
    }

    [Token(Token = "0x6001059")]
    [Address(RVA = "0x243F130", Offset = "0x243DB30", VA = "0x18243F130")]
    public void StartSecondExecuting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001059 token=0x6001059 RVA=0x243F130");
    }
}
