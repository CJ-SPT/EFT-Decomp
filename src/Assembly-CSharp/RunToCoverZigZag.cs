// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200019F")]
public class RunToCoverZigZag : RunToCover
{
    [Token(Token = "0x17000287")]
    protected override bool UseZigZag
    {
        [Token(Token = "0x60009DA")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x060009DA nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60009DB")]
    [Address(RVA = "0x1CE5F20", Offset = "0x1CE4920", VA = "0x181CE5F20")]
    public RunToCoverZigZag(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009DB token=0x60009DB RVA=0x1CE5F20");
    }
}
