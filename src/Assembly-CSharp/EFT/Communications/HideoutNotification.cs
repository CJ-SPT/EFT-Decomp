// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x200240C")]
public abstract class HideoutNotification : InteractiveNotification
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200240D")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400CCBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CCBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CCBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutNotification _003C_003E4__this;

        [Token(Token = "0x400CCBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E3EA")]
        [Address(RVA = "0xCA0CF0", Offset = "0xC9F6F0", VA = "0x180CA0CF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3EA token=0x600E3EA RVA=0xCA0CF0");
        }

        [Token(Token = "0x600E3EB")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3EB token=0x600E3EB RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400CCB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [JsonProperty("alert")]
    public bool Alert;

    [Token(Token = "0x400CCB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    [JsonProperty("eventType")]
    public EHideoutNotificationType EventType;

    [Token(Token = "0x400CCB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool Active__BackingField;

    [Token(Token = "0x170020C1")]
    [JsonIgnore]
    public bool Active
    {
        [Token(Token = "0x600E3E2")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3E2 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Active__BackingField;
        }
        [Token(Token = "0x600E3E3")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E3E3 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Active__BackingField = value;
        }
    }

    [Token(Token = "0x170020C2")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3E4")]
        [Address(RVA = "0xCA0880", Offset = "0xC9F280", VA = "0x180CA0880", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3E4 token=0x600E3E4 RVA=0xCA0880"); }
    }

    [Token(Token = "0x600E3E5")]
    [Address(RVA = "0xCA08A0", Offset = "0xC9F2A0", VA = "0x180CA08A0")]
    protected HideoutNotification(EHideoutNotificationType eventType, Action onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3E5 token=0x600E3E5 RVA=0xCA08A0");
    }

    [Token(Token = "0x600E3E6")]
    [Address(RVA = "0xCA0A30", Offset = "0xC9F430", VA = "0x180CA0A30")]
    public void Init(EHideoutNotificationType eventType, Action onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3E6 token=0x600E3E6 RVA=0xCA0A30");
    }

    [Token(Token = "0x600E3E7")]
    [Address(RVA = "0xCA0AA0", Offset = "0xC9F4A0", VA = "0x180CA0AA0", Slot = "12")]
    public override void OnClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3E7 token=0x600E3E7 RVA=0xCA0AA0");
    }

    [Token(Token = "0x600E3E8")]
    [Address(RVA = "0xCA0B00", Offset = "0xC9F500", VA = "0x180CA0B00")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__11))]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3E8 token=0x600E3E8 RVA=0xCA0B00");
    }

    [Token(Token = "0x600E3E9")]
    [Address(RVA = "0xCA0CC0", Offset = "0xC9F6C0", VA = "0x180CA0CC0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3E9 token=0x600E3E9 RVA=0xCA0CC0");
    }
}
