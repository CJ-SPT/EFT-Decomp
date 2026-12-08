// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200342F")]
public sealed class ServiceAvailableCondition : DialogCondition
{
    [Token(Token = "0x4010AF9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ETraderServiceType ServiceType__BackingField;

    [Token(Token = "0x170033DC")]
    [JsonProperty("serviceType")]
    public ETraderServiceType ServiceType
    {
        [Token(Token = "0x6013CBA")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013CBA nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServiceType__BackingField;
        }
        [Token(Token = "0x6013CBB")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013CBB nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ServiceType__BackingField = value;
        }
    }

    [Token(Token = "0x170033DD")]
    public override EDialogConditionType Type
    {
        [Token(Token = "0x6013CBC")]
        [Address(RVA = "0xC9E750", Offset = "0xC9D150", VA = "0x180C9E750", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CBC token=0x6013CBC RVA=0xC9E750"); }
    }

    [Token(Token = "0x6013CB8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ServiceAvailableCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CB8 token=0x6013CB8 RVA=0x6C2000");
    }

    [Token(Token = "0x6013CB9")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public ServiceAvailableCondition(ETraderServiceType serviceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CB9 token=0x6013CB9 RVA=0x6C2010");
    }

    [Token(Token = "0x6013CBD")]
    [Address(RVA = "0x129D0F0", Offset = "0x129BAF0", VA = "0x18129D0F0", Slot = "6")]
    public override bool Test(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CBD token=0x6013CBD RVA=0x129D0F0");
    }
}
