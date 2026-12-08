// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Communications;

[Token(Token = "0x200239C")]
public sealed class NotificationManager
{
    [Token(Token = "0x200239D")]
    private sealed class NotificationLogger : AbstractLogger
    {
        [Token(Token = "0x400CC25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static NotificationLogger _instance;

        [Token(Token = "0x17002040")]
        public static NotificationLogger Instance
        {
            [Token(Token = "0x600E2AA")]
            [Address(RVA = "0xC95D70", Offset = "0xC94770", VA = "0x180C95D70")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2AA token=0x600E2AA RVA=0xC95D70"); }
        }

        [Token(Token = "0x600E2AB")]
        [Address(RVA = "0xC95EB0", Offset = "0xC948B0", VA = "0x180C95EB0")]
        private NotificationLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2AB token=0x600E2AB RVA=0xC95EB0");
        }
    }

    [Token(Token = "0x200239E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x400CC26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public NotificationManager _003C_003E4__this;

        [Token(Token = "0x400CC27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string result;

        [Token(Token = "0x400CC28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool sessionDestroyed;

        [Token(Token = "0x600E2AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2AC token=0x600E2AC RVA=0x6C2000");
        }

        [Token(Token = "0x600E2AD")]
        [Address(RVA = "0xC960C0", Offset = "0xC94AC0", VA = "0x180C960C0")]
        internal void _003CProcessMessages_003Eb__0(NotificationProcessResult processResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2AD token=0x600E2AD RVA=0xC960C0");
        }
    }

    [Token(Token = "0x200239F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x400CC29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action<NotificationProcessResult> onProcessed;

        [Token(Token = "0x600E2AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2AE token=0x600E2AE RVA=0x6C2000");
        }

        [Token(Token = "0x600E2AF")]
        [Address(RVA = "0xC962A0", Offset = "0xC94CA0", VA = "0x180C962A0")]
        internal void _003CProcessLegacyPayload_003Eb__0(string rawResult, NotificationProcessResult processResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2AF token=0x600E2AF RVA=0xC962A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20023A0")]
    [CompilerGenerated]
    private struct _003CActivateAsync_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x400CC2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CC2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CC2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NotificationManager _003C_003E4__this;

        [Token(Token = "0x400CC2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IClientSession backEndSession;

        [Token(Token = "0x400CC2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ENotificationTransportType transportType;

        [Token(Token = "0x400CC2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E2B0")]
        [Address(RVA = "0xC963D0", Offset = "0xC94DD0", VA = "0x180C963D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2B0 token=0x600E2B0 RVA=0xC963D0");
        }

        [Token(Token = "0x600E2B1")]
        [Address(RVA = "0xC96770", Offset = "0xC95170", VA = "0x180C96770", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2B1 token=0x600E2B1 RVA=0xC96770");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20023A1")]
    [CompilerGenerated]
    private struct _003CActivateAsync_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400CC30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CC31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CC32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NotificationManager _003C_003E4__this;

        [Token(Token = "0x400CC33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E2B2")]
        [Address(RVA = "0xC967D0", Offset = "0xC951D0", VA = "0x180C967D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2B2 token=0x600E2B2 RVA=0xC967D0");
        }

        [Token(Token = "0x600E2B3")]
        [Address(RVA = "0xC96B90", Offset = "0xC95590", VA = "0x180C96B90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2B3 token=0x600E2B3 RVA=0xC96B90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20023A2")]
    [CompilerGenerated]
    private struct _003CEnsureActiveAsync_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x400CC34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CC35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CC36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IClientSession backEndSession;

        [Token(Token = "0x400CC37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public NotificationManager _003C_003E4__this;

        [Token(Token = "0x400CC38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ENotificationTransportType transportType;

        [Token(Token = "0x400CC39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E2B4")]
        [Address(RVA = "0xC96BF0", Offset = "0xC955F0", VA = "0x180C96BF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2B4 token=0x600E2B4 RVA=0xC96BF0");
        }

        [Token(Token = "0x600E2B5")]
        [Address(RVA = "0xC971B0", Offset = "0xC95BB0", VA = "0x180C971B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2B5 token=0x600E2B5 RVA=0xC971B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20023A3")]
    [CompilerGenerated]
    private struct _003CRebindActiveSessionAsync_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x400CC3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CC3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CC3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NotificationManager _003C_003E4__this;

        [Token(Token = "0x400CC3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IClientSession backEndSession;

        [Token(Token = "0x400CC3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ENotificationTransportType transportType;

        [Token(Token = "0x400CC3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E2B6")]
        [Address(RVA = "0xC97210", Offset = "0xC95C10", VA = "0x180C97210", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2B6 token=0x600E2B6 RVA=0xC97210");
        }

        [Token(Token = "0x600E2B7")]
        [Address(RVA = "0xC97630", Offset = "0xC96030", VA = "0x180C97630", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2B7 token=0x600E2B7 RVA=0xC97630");
        }
    }

    [Token(Token = "0x400CC1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly NotificationInbox _inbox;

    [Token(Token = "0x400CC20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly LobbyNotificationsChannel _lobbyChannel;

    [Token(Token = "0x400CC21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly LegacyNotifierChannel _legacyChannel;

    [Token(Token = "0x400CC22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly NotificationMessageProcessor _messageProcessor;

    [Token(Token = "0x400CC23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private IClientSession _backEndSession;

    [Token(Token = "0x400CC24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool Activated__BackingField;

    [Token(Token = "0x1700203B")]
    public static AbstractLogger Logger
    {
        [Token(Token = "0x600E28D")]
        [Address(RVA = "0xC93980", Offset = "0xC92380", VA = "0x180C93980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E28D token=0x600E28D RVA=0xC93980"); }
    }

    [Token(Token = "0x1700203C")]
    private bool Activated
    {
        [Token(Token = "0x600E28E")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E28E nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Activated__BackingField;
        }
        [Token(Token = "0x600E28F")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600E28F nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Activated__BackingField = value;
        }
    }

    [Token(Token = "0x1700203D")]
    private bool IsLegacyNotifierChannelEnabled
    {
        [Token(Token = "0x600E290")]
        [Address(RVA = "0xC93AC0", Offset = "0xC924C0", VA = "0x180C93AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E290 token=0x600E290 RVA=0xC93AC0"); }
    }

    [Token(Token = "0x1700203E")]
    public List<ProfileChangeEventNotification> ProfileChangeNotifications
    {
        [Token(Token = "0x600E291")]
        [Address(RVA = "0xC93B80", Offset = "0xC92580", VA = "0x180C93B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E291 token=0x600E291 RVA=0xC93B80"); }
    }

    [Token(Token = "0x1700203F")]
    public List<Notification> Notifications
    {
        [Token(Token = "0x600E292")]
        [Address(RVA = "0xC93BA0", Offset = "0xC925A0", VA = "0x180C93BA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E292 token=0x600E292 RVA=0xC93BA0"); }
    }

    [Token(Token = "0x1400028C")]
    public event Action<Notification> OnNotificationReceived
    {
        [Token(Token = "0x600E293")]
        [Address(RVA = "0xC93BC0", Offset = "0xC925C0", VA = "0x180C93BC0")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E293 token=0x600E293 RVA=0xC93BC0"); }
        [Token(Token = "0x600E294")]
        [Address(RVA = "0xC93CE0", Offset = "0xC926E0", VA = "0x180C93CE0")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E294 token=0x600E294 RVA=0xC93CE0"); }
    }

    [Token(Token = "0x600E295")]
    [Address(RVA = "0xC93E00", Offset = "0xC92800", VA = "0x180C93E00")]
    public NotificationManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E295 token=0x600E295 RVA=0xC93E00");
    }

    [Token(Token = "0x600E296")]
    [Address(RVA = "0xC94590", Offset = "0xC92F90", VA = "0x180C94590")]
    [AsyncStateMachine(typeof(_003CActivateAsync_003Ed__22))]
    public Task ActivateAsync(IClientSession backEndSession, ENotificationTransportType transportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E296 token=0x600E296 RVA=0xC94590");
    }

    [Token(Token = "0x600E297")]
    [Address(RVA = "0xC947B0", Offset = "0xC931B0", VA = "0x180C947B0")]
    [AsyncStateMachine(typeof(_003CActivateAsync_003Ed__23))]
    public Task ActivateAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E297 token=0x600E297 RVA=0xC947B0");
    }

    [Token(Token = "0x600E298")]
    [Address(RVA = "0xC94960", Offset = "0xC93360", VA = "0x180C94960")]
    [AsyncStateMachine(typeof(_003CEnsureActiveAsync_003Ed__24))]
    public Task EnsureActiveAsync(IClientSession backEndSession, ENotificationTransportType transportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E298 token=0x600E298 RVA=0xC94960");
    }

    [Token(Token = "0x600E299")]
    [Address(RVA = "0xC94B80", Offset = "0xC93580", VA = "0x180C94B80")]
    public void Deactivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E299 token=0x600E299 RVA=0xC94B80");
    }

    [Token(Token = "0x600E29A")]
    [Address(RVA = "0xC94C80", Offset = "0xC93680", VA = "0x180C94C80")]
    public void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E29A token=0x600E29A RVA=0xC94C80");
    }

    [Token(Token = "0x600E29B")]
    [Address(RVA = "0xC94D10", Offset = "0xC93710", VA = "0x180C94D10")]
    public void ChangeTransport(ENotificationTransportType transportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E29B token=0x600E29B RVA=0xC94D10");
    }

    [Token(Token = "0x600E29C")]
    [Address(RVA = "0xC94D90", Offset = "0xC93790", VA = "0x180C94D90")]
    private void ProcessLobbyMessages(
        string result,
        string[] messages,
        [Optional] ENotificationType? notificationType,
        [Optional] string eventId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E29C token=0x600E29C RVA=0xC94D90");
    }

    [Token(Token = "0x600E29D")]
    [Address(RVA = "0xC94E50", Offset = "0xC93850", VA = "0x180C94E50")]
    private void ProcessMessages(string result, string[] messages, ENotificationType? notificationType, string eventId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E29D token=0x600E29D RVA=0xC94E50");
    }

    [Token(Token = "0x600E29E")]
    [Address(RVA = "0xC950C0", Offset = "0xC93AC0", VA = "0x180C950C0")]
    [AsyncStateMachine(typeof(_003CRebindActiveSessionAsync_003Ed__30))]
    private Task RebindActiveSessionAsync(IClientSession backEndSession, ENotificationTransportType transportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E29E token=0x600E29E RVA=0xC950C0");
    }

    [Token(Token = "0x600E29F")]
    [Address(RVA = "0xC952E0", Offset = "0xC93CE0", VA = "0x180C952E0")]
    private void InitChannels(IClientSession backEndSession, ENotificationTransportType transportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E29F token=0x600E29F RVA=0xC952E0");
    }

    [Token(Token = "0x600E2A0")]
    [Address(RVA = "0xC95560", Offset = "0xC93F60", VA = "0x180C95560")]
    private void ProcessLegacyPayload(byte[] payload, Action<NotificationProcessResult> onProcessed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2A0 token=0x600E2A0 RVA=0xC95560");
    }

    [Token(Token = "0x600E2A1")]
    [Address(RVA = "0xC957D0", Offset = "0xC941D0", VA = "0x180C957D0")]
    private void HandleExternalProcessResult(string result, NotificationProcessResult processResult, bool sessionDestroyed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2A1 token=0x600E2A1 RVA=0xC957D0");
    }

    [Token(Token = "0x600E2A2")]
    [Address(RVA = "0xC95990", Offset = "0xC94390", VA = "0x180C95990")]
    private void AddNotification(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2A2 token=0x600E2A2 RVA=0xC95990");
    }

    [Token(Token = "0x600E2A3")]
    [Address(RVA = "0xC959B0", Offset = "0xC943B0", VA = "0x180C959B0")]
    public static void DisplayMessageNotification(
        string message,
        [Optional] [DefaultParameterValue(0)] ENotificationDurationType duration,
        [Optional] [DefaultParameterValue(0)] ENotificationIconType iconType,
        [Optional] Color? textColor,
        bool rawText = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2A3 token=0x600E2A3 RVA=0xC959B0");
    }

    [Token(Token = "0x600E2A4")]
    [Address(RVA = "0xC95AD0", Offset = "0xC944D0", VA = "0x180C95AD0")]
    public static void DisplayWarningNotification(string message, ENotificationDurationType duration = ENotificationDurationType.Default)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2A4 token=0x600E2A4 RVA=0xC95AD0");
    }

    [Token(Token = "0x600E2A5")]
    [Address(RVA = "0xC95B70", Offset = "0xC94570", VA = "0x180C95B70")]
    public static void DisplaySingletonWarningNotification(
        string message,
        ENotificationDurationType duration = ENotificationDurationType.Default
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2A5 token=0x600E2A5 RVA=0xC95B70");
    }

    [Token(Token = "0x600E2A6")]
    [Address(RVA = "0xC95C30", Offset = "0xC94630", VA = "0x180C95C30")]
    public static void DisplaySingletonNotification(string message, ENotificationDurationType duration = ENotificationDurationType.Default)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2A6 token=0x600E2A6 RVA=0xC95C30");
    }

    [Token(Token = "0x600E2A7")]
    [Address(RVA = "0xC95CA0", Offset = "0xC946A0", VA = "0x180C95CA0")]
    public static void DisplayNotification(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2A7 token=0x600E2A7 RVA=0xC95CA0");
    }

    [Token(Token = "0x600E2A8")]
    [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__21_0()
    {
        // Reimplemented token=0x0600E2A8 nativeRVA=0x73CB70.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.Activated__BackingField;
    }

    [Token(Token = "0x600E2A9")]
    [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__21_1()
    {
        // Reimplemented token=0x0600E2A9 nativeRVA=0x73CB70.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.Activated__BackingField;
    }
}
