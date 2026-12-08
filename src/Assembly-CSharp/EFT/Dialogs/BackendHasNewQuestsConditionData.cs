// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D9")]
public sealed class BackendHasNewQuestsConditionData : BackendDialogNodeConditionData
{
    [Token(Token = "0x40109E7")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private MongoID TraderId__BackingField;

    [Token(Token = "0x40109E8")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool HasHewQuest__BackingField;

    [Token(Token = "0x17003331")]
    [JsonProperty("traderId")]
    public MongoID TraderId
    {
        [Token(Token = "0x6013AA3")]
        [Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AA3 token=0x6013AA3 RVA=0x90B890"); }
        [Token(Token = "0x6013AA4")]
        [Address(RVA = "0x11942C0", Offset = "0x1192CC0", VA = "0x1811942C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AA4 token=0x6013AA4 RVA=0x11942C0"); }
    }

    [Token(Token = "0x17003332")]
    [JsonProperty("value")]
    public bool HasHewQuest
    {
        [Token(Token = "0x6013AA5")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013AA5 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasHewQuest__BackingField;
        }
        [Token(Token = "0x6013AA6")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013AA6 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasHewQuest__BackingField = value;
        }
    }

    [Token(Token = "0x17003333")]
    public override EConditionType Type
    {
        [Token(Token = "0x6013AA7")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AA7 token=0x6013AA7 RVA=0xB5BA30"); }
    }

    [Token(Token = "0x6013AA8")]
    [Address(RVA = "0x12841B0", Offset = "0x1282BB0", VA = "0x1812841B0", Slot = "5")]
    public override DialogCondition ToDialogCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AA8 token=0x6013AA8 RVA=0x12841B0");
    }

    [Token(Token = "0x6013AA9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendHasNewQuestsConditionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AA9 token=0x6013AA9 RVA=0x6C2000");
    }
}
