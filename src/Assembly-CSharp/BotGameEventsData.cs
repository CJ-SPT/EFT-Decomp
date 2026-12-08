// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200032F")]
public class BotGameEventsData : BotData
{
    [Token(Token = "0x400108B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly KhorovodBotGameEvent KhorovodGameEvent__BackingField;

    [Token(Token = "0x400108C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly BotHalloweenWithZombiesGameEvent HalloweenGameEvent__BackingField;

    [Token(Token = "0x170004B5")]
    public KhorovodBotGameEvent KhorovodGameEvent
    {
        [Token(Token = "0x6001474")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001474 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KhorovodGameEvent__BackingField;
        }
    }

    [Token(Token = "0x170004B6")]
    public BotHalloweenWithZombiesGameEvent HalloweenGameEvent
    {
        [Token(Token = "0x6001475")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001475 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HalloweenGameEvent__BackingField;
        }
    }

    [Token(Token = "0x6001476")]
    [Address(RVA = "0x8CE460", Offset = "0x8CCE60", VA = "0x1808CE460")]
    public BotGameEventsData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001476 token=0x6001476 RVA=0x8CE460");
    }
}
