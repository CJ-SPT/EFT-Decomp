// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041CC")]
[Obfuscation(Exclude = true)]
public sealed class ConditionPrestigeLevel : Condition
{
    [Token(Token = "0x4015528")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private EGameMode GameMode__BackingField;

    [Token(Token = "0x17003E99")]
    [JsonProperty("gameMode")]
    public EGameMode GameMode
    {
        [Token(Token = "0x6019095")]
        [Address(RVA = "0x729AB0", Offset = "0x7284B0", VA = "0x180729AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019095 nativeRVA=0x729AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameMode__BackingField;
        }
        [Token(Token = "0x6019096")]
        [Address(RVA = "0x729AC0", Offset = "0x7284C0", VA = "0x180729AC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019096 nativeRVA=0x729AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GameMode__BackingField = value;
        }
    }

    [Token(Token = "0x17003E9A")]
    public override string FormattedDescription
    {
        [Token(Token = "0x6019097")]
        [Address(RVA = "0x19D0EA0", Offset = "0x19CF8A0", VA = "0x1819D0EA0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019097 token=0x6019097 RVA=0x19D0EA0"); }
    }

    [Token(Token = "0x6019098")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionPrestigeLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019098 token=0x6019098 RVA=0x19D0F40");
    }
}
