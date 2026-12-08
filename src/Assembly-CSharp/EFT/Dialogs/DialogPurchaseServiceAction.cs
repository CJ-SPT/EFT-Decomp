// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003412")]
public sealed class DialogPurchaseServiceAction : DialogNotifiedAction
{
    [Token(Token = "0x4010AC4")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private ETraderServiceType ServiceType__BackingField;

    [Token(Token = "0x4010AC5")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private string SubServiceId__BackingField;

    [Token(Token = "0x17003395")]
    [JsonProperty("serviceType")]
    public ETraderServiceType ServiceType
    {
        [Token(Token = "0x6013C05")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C05 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServiceType__BackingField;
        }
        [Token(Token = "0x6013C06")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013C06 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ServiceType__BackingField = value;
        }
    }

    [Token(Token = "0x17003396")]
    [JsonProperty("subServiceId")]
    public string SubServiceId
    {
        [Token(Token = "0x6013C07")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C07 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SubServiceId__BackingField;
        }
        [Token(Token = "0x6013C08")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C08 token=0x6013C08 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17003397")]
    public override EActionType Type
    {
        [Token(Token = "0x6013C09")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C09 token=0x6013C09 RVA=0xB5BA30"); }
    }

    [Token(Token = "0x17003398")]
    public override bool Queued
    {
        [Token(Token = "0x6013C0A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06013C0A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013C03")]
    [Address(RVA = "0x1299820", Offset = "0x1298220", VA = "0x181299820")]
    public DialogPurchaseServiceAction(ETraderServiceType serviceType, string subServiceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C03 token=0x6013C03 RVA=0x1299820");
    }

    [Token(Token = "0x6013C04")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public DialogPurchaseServiceAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C04 token=0x6013C04 RVA=0x1298800");
    }

    [Token(Token = "0x6013C0B")]
    [Address(RVA = "0x12998B0", Offset = "0x12982B0", VA = "0x1812998B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C0B token=0x6013C0B RVA=0x12998B0");
    }
}
