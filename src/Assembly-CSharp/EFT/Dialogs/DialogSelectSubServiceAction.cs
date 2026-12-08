// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003419")]
public sealed class DialogSelectSubServiceAction : DialogNotifiedAction
{
    [Token(Token = "0x4010AC9")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private ETraderServiceType ServiceType__BackingField;

    [Token(Token = "0x4010ACA")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private string SubServiceId__BackingField;

    [Token(Token = "0x170033A3")]
    [JsonProperty("serviceType")]
    public ETraderServiceType ServiceType
    {
        [Token(Token = "0x6013C22")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C22 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServiceType__BackingField;
        }
        [Token(Token = "0x6013C23")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013C23 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ServiceType__BackingField = value;
        }
    }

    [Token(Token = "0x170033A4")]
    [JsonProperty("subServiceId")]
    public string SubServiceId
    {
        [Token(Token = "0x6013C24")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C24 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SubServiceId__BackingField;
        }
        [Token(Token = "0x6013C25")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C25 token=0x6013C25 RVA=0x7397B0"); }
    }

    [Token(Token = "0x170033A5")]
    public override EActionType Type
    {
        [Token(Token = "0x6013C26")]
        [Address(RVA = "0xDBAAC0", Offset = "0xDB94C0", VA = "0x180DBAAC0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C26 token=0x6013C26 RVA=0xDBAAC0"); }
    }

    [Token(Token = "0x170033A6")]
    public override bool Queued
    {
        [Token(Token = "0x6013C27")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06013C27 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013C20")]
    [Address(RVA = "0x1299820", Offset = "0x1298220", VA = "0x181299820")]
    public DialogSelectSubServiceAction(ETraderServiceType serviceType, string subServiceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C20 token=0x6013C20 RVA=0x1299820");
    }

    [Token(Token = "0x6013C21")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    [JsonConstructor]
    public DialogSelectSubServiceAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C21 token=0x6013C21 RVA=0x1298800");
    }

    [Token(Token = "0x6013C28")]
    [Address(RVA = "0x1299E30", Offset = "0x1298830", VA = "0x181299E30", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C28 token=0x6013C28 RVA=0x1299E30");
    }
}
