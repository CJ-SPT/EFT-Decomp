// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200342B")]
public sealed class HasNewQuestsCondition : DialogCondition
{
    [Token(Token = "0x4010AED")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool Value__BackingField;

    [Token(Token = "0x4010AEE")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private MongoID TraderId__BackingField;

    [Token(Token = "0x170033CD")]
    [JsonProperty("Value")]
    public bool Value
    {
        [Token(Token = "0x6013C8D")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C8D nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
        [Token(Token = "0x6013C8E")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013C8E nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Value__BackingField = value;
        }
    }

    [Token(Token = "0x170033CE")]
    [JsonProperty("TraderId")]
    public MongoID TraderId
    {
        [Token(Token = "0x6013C8F")]
        [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C8F token=0x6013C8F RVA=0x760320"); }
        [Token(Token = "0x6013C90")]
        [Address(RVA = "0x760340", Offset = "0x75ED40", VA = "0x180760340")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C90 token=0x6013C90 RVA=0x760340"); }
    }

    [Token(Token = "0x170033CF")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013C91")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C91 token=0x6013C91 RVA=0xB5BA30"); }
    }

    [Token(Token = "0x6013C8B")]
    [Address(RVA = "0x129BF00", Offset = "0x129A900", VA = "0x18129BF00")]
    public HasNewQuestsCondition(MongoID traderId, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C8B token=0x6013C8B RVA=0x129BF00");
    }

    [Token(Token = "0x6013C8C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HasNewQuestsCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C8C token=0x6013C8C RVA=0x6C2000");
    }

    [Token(Token = "0x6013C92")]
    [Address(RVA = "0x129BF70", Offset = "0x129A970", VA = "0x18129BF70", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C92 token=0x6013C92 RVA=0x129BF70");
    }

    [Token(Token = "0x6013C93")]
    [Address(RVA = "0x129C030", Offset = "0x129AA30", VA = "0x18129C030", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C93 token=0x6013C93 RVA=0x129C030");
    }
}
