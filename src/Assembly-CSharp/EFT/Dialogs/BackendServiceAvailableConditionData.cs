// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D6")]
public sealed class BackendServiceAvailableConditionData : BackendDialogNodeConditionData
{
    [Token(Token = "0x40109E3")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ETraderServiceType ServiceType__BackingField;

    [Token(Token = "0x1700332A")]
    [JsonProperty("serviceType")]
    public ETraderServiceType ServiceType
    {
        [Token(Token = "0x6013A92")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A92 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServiceType__BackingField;
        }
        [Token(Token = "0x6013A93")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013A93 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ServiceType__BackingField = value;
        }
    }

    [Token(Token = "0x1700332B")]
    public override EConditionType Type
    {
        [Token(Token = "0x6013A94")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A94 token=0x6013A94 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x6013A95")]
    [Address(RVA = "0x1283FD0", Offset = "0x12829D0", VA = "0x181283FD0", Slot = "5")]
    public override DialogCondition ToDialogCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A95 token=0x6013A95 RVA=0x1283FD0");
    }

    [Token(Token = "0x6013A96")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendServiceAvailableConditionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A96 token=0x6013A96 RVA=0x6C2000");
    }
}
