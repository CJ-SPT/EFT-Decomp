// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200341D")]
public sealed class DialogSwitchDialogAction : DialogNotifiedAction
{
    [Token(Token = "0x4010AD4")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private MongoID DialogId__BackingField;

    [Token(Token = "0x4010AD5")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private MongoID? SplitterId__BackingField;

    [Token(Token = "0x170033AF")]
    [JsonProperty("dialogId")]
    public MongoID DialogId
    {
        [Token(Token = "0x6013C3F")]
        [Address(RVA = "0x7B44A0", Offset = "0x7B2EA0", VA = "0x1807B44A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C3F token=0x6013C3F RVA=0x7B44A0"); }
        [Token(Token = "0x6013C40")]
        [Address(RVA = "0x7B44C0", Offset = "0x7B2EC0", VA = "0x1807B44C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C40 token=0x6013C40 RVA=0x7B44C0"); }
    }

    [Token(Token = "0x170033B0")]
    [JsonProperty("splitterNodeId")]
    public MongoID? SplitterId
    {
        [Token(Token = "0x6013C41")]
        [Address(RVA = "0x7B4530", Offset = "0x7B2F30", VA = "0x1807B4530")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C41 token=0x6013C41 RVA=0x7B4530"); }
        [Token(Token = "0x6013C42")]
        [Address(RVA = "0x7B4550", Offset = "0x7B2F50", VA = "0x1807B4550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C42 token=0x6013C42 RVA=0x7B4550"); }
    }

    [Token(Token = "0x170033B1")]
    public override EActionType Type
    {
        [Token(Token = "0x6013C43")]
        [Address(RVA = "0xDBA9E0", Offset = "0xDB93E0", VA = "0x180DBA9E0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C43 token=0x6013C43 RVA=0xDBA9E0"); }
    }

    [Token(Token = "0x170033B2")]
    public override bool Queued
    {
        [Token(Token = "0x6013C44")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06013C44 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013C3D")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public DialogSwitchDialogAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C3D token=0x6013C3D RVA=0x1298800");
    }

    [Token(Token = "0x6013C3E")]
    [Address(RVA = "0x129A7D0", Offset = "0x12991D0", VA = "0x18129A7D0")]
    public DialogSwitchDialogAction(MongoID dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C3E token=0x6013C3E RVA=0x129A7D0");
    }

    [Token(Token = "0x6013C45")]
    [Address(RVA = "0x129A850", Offset = "0x1299250", VA = "0x18129A850", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C45 token=0x6013C45 RVA=0x129A850");
    }
}
