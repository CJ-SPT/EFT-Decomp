// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003414")]
public abstract class DialogQuestConditionAction : DialogQuestAction
{
    [Token(Token = "0x4010AC7")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private MongoID? ConditionId__BackingField;

    [Token(Token = "0x1700339B")]
    [JsonProperty("conditionId")]
    public MongoID? ConditionId
    {
        [Token(Token = "0x6013C10")]
        [Address(RVA = "0x1299B30", Offset = "0x1298530", VA = "0x181299B30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C10 token=0x6013C10 RVA=0x1299B30"); }
        [Token(Token = "0x6013C11")]
        [Address(RVA = "0x1299B50", Offset = "0x1298550", VA = "0x181299B50")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C11 token=0x6013C11 RVA=0x1299B50"); }
    }

    [Token(Token = "0x6013C12")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    protected DialogQuestConditionAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C12 token=0x6013C12 RVA=0x1298800");
    }
}
