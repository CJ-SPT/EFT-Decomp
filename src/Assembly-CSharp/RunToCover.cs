// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200019E")]
public class RunToCover : MoveNode<MoveToCoverActionResultData>
{
    [Token(Token = "0x400089B")]
    [FieldOffset(Offset = "0x28")]
    public bool CanChangeDecision;

    [Token(Token = "0x17000286")]
    protected virtual bool UseZigZag
    {
        [Token(Token = "0x60009D7")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x060009D7 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60009D8")]
    [Address(RVA = "0x1CE5F20", Offset = "0x1CE4920", VA = "0x181CE5F20")]
    public RunToCover(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009D8 token=0x60009D8 RVA=0x1CE5F20");
    }

    [Token(Token = "0x60009D9")]
    [Address(RVA = "0x1CE5F80", Offset = "0x1CE4980", VA = "0x181CE5F80", Slot = "7")]
    public override void UpdateNodeByBrain(MoveToCoverActionResultData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009D9 token=0x60009D9 RVA=0x1CE5F80");
    }
}
