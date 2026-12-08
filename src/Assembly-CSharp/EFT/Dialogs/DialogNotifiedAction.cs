// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x2003411")]
public abstract class DialogNotifiedAction : DialogAction
{
    [Token(Token = "0x4010AC3")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool Notify__BackingField;

    [Token(Token = "0x17003394")]
    [JsonProperty("needNotification")]
    public bool Notify
    {
        [Token(Token = "0x6013C00")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013C00 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Notify__BackingField;
        }
        [Token(Token = "0x6013C01")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06013C01 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Notify__BackingField = value;
        }
    }

    [Token(Token = "0x6013C02")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    protected DialogNotifiedAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C02 token=0x6013C02 RVA=0x1298800");
    }
}
