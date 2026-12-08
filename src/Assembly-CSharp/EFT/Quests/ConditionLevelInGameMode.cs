// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041C5")]
[Obfuscation(Exclude = true)]
public sealed class ConditionLevelInGameMode : Condition
{
    [Token(Token = "0x4015520")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private EGameMode GameMode__BackingField;

    [Token(Token = "0x17003E91")]
    [JsonProperty("gameMode")]
    public EGameMode GameMode
    {
        [Token(Token = "0x6019082")]
        [Address(RVA = "0x729AB0", Offset = "0x7284B0", VA = "0x180729AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019082 nativeRVA=0x729AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameMode__BackingField;
        }
        [Token(Token = "0x6019083")]
        [Address(RVA = "0x729AC0", Offset = "0x7284C0", VA = "0x180729AC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019083 nativeRVA=0x729AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GameMode__BackingField = value;
        }
    }

    [Token(Token = "0x17003E92")]
    public override string FormattedDescription
    {
        [Token(Token = "0x6019084")]
        [Address(RVA = "0x19D0EA0", Offset = "0x19CF8A0", VA = "0x1819D0EA0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019084 token=0x6019084 RVA=0x19D0EA0"); }
    }

    [Token(Token = "0x6019085")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionLevelInGameMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019085 token=0x6019085 RVA=0x19D0F40");
    }
}
