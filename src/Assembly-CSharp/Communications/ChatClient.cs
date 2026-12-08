// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ChatShared;
using Comfort.Common;
using Comfort.Communication;
using Comfort.Net;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Communications;

[Token(Token = "0x200105D")]
internal sealed class ChatClient : MonoBehaviourSingleton<ChatClient>, IUnityScheduller
{
    [Serializable]
    [Token(Token = "0x200105E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40065A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40065A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ChatServerState, DateTime> _003C_003E9__20_0;

        [Token(Token = "0x6006D3B")]
        [Address(RVA = "0x2194F10", Offset = "0x2193910", VA = "0x182194F10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D3B token=0x6006D3B RVA=0x2194F10");
        }

        [Token(Token = "0x6006D3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D3C token=0x6006D3C RVA=0x6C2000");
        }

        [Token(Token = "0x6006D3D")]
        [Address(RVA = "0xBB9670", Offset = "0xBB8070", VA = "0x180BB9670")]
        internal DateTime _003CBackEndCallback_003Eb__20_0(ChatServerState item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D3D token=0x6006D3D RVA=0xBB9670");
        }
    }

    [Token(Token = "0x200105F")]
    [CompilerGenerated]
    private sealed class _003CReconnectCoroutine_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40065A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40065A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40065A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ChatClient _003C_003E4__this;

        [Token(Token = "0x170010AA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006D41")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D41 token=0x6006D41 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010AB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006D43")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D43 token=0x6006D43 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006D3E")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReconnectCoroutine_003Ed__22(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D3E token=0x6006D3E RVA=0x6C2010");
        }

        [Token(Token = "0x6006D3F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D3F token=0x6006D3F RVA=0x6C2000");
        }

        [Token(Token = "0x6006D40")]
        [Address(RVA = "0x2194FB0", Offset = "0x21939B0", VA = "0x182194FB0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D40 token=0x6006D40 RVA=0x2194FB0");
        }

        [Token(Token = "0x6006D42")]
        [Address(RVA = "0x21950B0", Offset = "0x2193AB0", VA = "0x1821950B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D42 token=0x6006D42 RVA=0x21950B0");
        }
    }

    [Token(Token = "0x2001060")]
    [CompilerGenerated]
    private sealed class _003CReconnectCoroutune_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40065AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40065AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40065AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ChatClient _003C_003E4__this;

        [Token(Token = "0x170010AC")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006D47")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D47 token=0x6006D47 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010AD")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006D49")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D49 token=0x6006D49 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006D44")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReconnectCoroutune_003Ed__27(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D44 token=0x6006D44 RVA=0x6C2010");
        }

        [Token(Token = "0x6006D45")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D45 token=0x6006D45 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D46")]
        [Address(RVA = "0x21950F0", Offset = "0x2193AF0", VA = "0x1821950F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D46 token=0x6006D46 RVA=0x21950F0");
        }

        [Token(Token = "0x6006D48")]
        [Address(RVA = "0x2195350", Offset = "0x2193D50", VA = "0x182195350", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D48 token=0x6006D48 RVA=0x2195350");
        }
    }

    [Token(Token = "0x400659C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private string _versionId;

    [Token(Token = "0x400659D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private ICommunicator _communicator;

    [Token(Token = "0x400659E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private ITcpClient _tcpClient;

    [Token(Token = "0x400659F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private IEftSession _backEndSession;

    [Token(Token = "0x40065A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private string _connectionPoint;

    [Token(Token = "0x40065A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private int _reconnectCounter;

    [Token(Token = "0x40065A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private IChatsSession Session__BackingField;

    [Token(Token = "0x40065A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private ChatController ChatController__BackingField;

    [Token(Token = "0x40065A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_Event;

    [Token(Token = "0x170010A8")]
    public IChatsSession Session
    {
        [Token(Token = "0x6006D25")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006D25 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Session__BackingField;
        }
        [Token(Token = "0x6006D26")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D26 token=0x6006D26 RVA=0x7226F0"); }
    }

    [Token(Token = "0x170010A9")]
    public ChatController ChatController
    {
        [Token(Token = "0x6006D27")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006D27 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChatController__BackingField;
        }
        [Token(Token = "0x6006D28")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D28 token=0x6006D28 RVA=0x722760"); }
    }

    [Token(Token = "0x1400012D")]
    public event Action Event
    {
        [Token(Token = "0x6006D29")]
        [Address(RVA = "0x2193840", Offset = "0x2192240", VA = "0x182193840", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D29 token=0x6006D29 RVA=0x2193840"); }
        [Token(Token = "0x6006D2A")]
        [Address(RVA = "0x2193930", Offset = "0x2192330", VA = "0x182193930", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D2A token=0x6006D2A RVA=0x2193930"); }
    }

    [Token(Token = "0x6006D24")]
    [Address(RVA = "0x21931A0", Offset = "0x2191BA0", VA = "0x1821931A0")]
    internal static ChatClient Create(
        string versionId,
        [Optional] GameObject gameObject,
        [Optional] CommunicatorFactory communicatorFactory
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D24 token=0x6006D24 RVA=0x21931A0");
    }

    [Token(Token = "0x6006D2B")]
    [Address(RVA = "0x2193A20", Offset = "0x2192420", VA = "0x182193A20")]
    internal void Run(IEftSession backEndSession)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D2B token=0x6006D2B RVA=0x2193A20");
    }

    [Token(Token = "0x6006D2C")]
    [Address(RVA = "0x2193B50", Offset = "0x2192550", VA = "0x182193B50")]
    internal void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D2C token=0x6006D2C RVA=0x2193B50");
    }

    [Token(Token = "0x6006D2D")]
    [Address(RVA = "0x2193BF0", Offset = "0x21925F0", VA = "0x182193BF0")]
    private void BackEndCallback(Result<ChatServerState[]> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D2D token=0x6006D2D RVA=0x2193BF0");
    }

    [Token(Token = "0x6006D2E")]
    [Address(RVA = "0x2193E20", Offset = "0x2192820", VA = "0x182193E20")]
    public void Reconnect(string ip, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D2E token=0x6006D2E RVA=0x2193E20");
    }

    [Token(Token = "0x6006D2F")]
    [Address(RVA = "0x2194010", Offset = "0x2192A10", VA = "0x182194010")]
    [IteratorStateMachine(typeof(_003CReconnectCoroutine_003Ed__22))]
    private IEnumerator ReconnectCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D2F token=0x6006D2F RVA=0x2194010");
    }

    [Token(Token = "0x6006D30")]
    [Address(RVA = "0x21940B0", Offset = "0x2192AB0", VA = "0x1821940B0")]
    private void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D30 token=0x6006D30 RVA=0x21940B0");
    }

    [Token(Token = "0x6006D31")]
    [Address(RVA = "0x21943D0", Offset = "0x2192DD0", VA = "0x1821943D0")]
    private void OnConnect(IConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D31 token=0x6006D31 RVA=0x21943D0");
    }

    [Token(Token = "0x6006D32")]
    [Address(RVA = "0x2194650", Offset = "0x2193050", VA = "0x182194650")]
    private void OnDisconnect(ConnectionStateChangedEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D32 token=0x6006D32 RVA=0x2194650");
    }

    [Token(Token = "0x6006D33")]
    [Address(RVA = "0x2194780", Offset = "0x2193180", VA = "0x182194780")]
    private void OnStatusChangedEvent(StatusChangedEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D33 token=0x6006D33 RVA=0x2194780");
    }

    [Token(Token = "0x6006D34")]
    [Address(RVA = "0x2194AB0", Offset = "0x21934B0", VA = "0x182194AB0")]
    [IteratorStateMachine(typeof(_003CReconnectCoroutune_003Ed__27))]
    private IEnumerator ReconnectCoroutune()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D34 token=0x6006D34 RVA=0x2194AB0");
    }

    [Token(Token = "0x6006D35")]
    [Address(RVA = "0x2194B50", Offset = "0x2193550", VA = "0x182194B50")]
    private void OnCommunicationError(string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D35 token=0x6006D35 RVA=0x2194B50");
    }

    [Token(Token = "0x6006D36")]
    [Address(RVA = "0x14B8F70", Offset = "0x14B7970", VA = "0x1814B8F70")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D36 token=0x6006D36 RVA=0x14B8F70");
    }

    [Token(Token = "0x6006D37")]
    [Address(RVA = "0x2194C50", Offset = "0x2193650", VA = "0x182194C50", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D37 token=0x6006D37 RVA=0x2194C50");
    }

    [Token(Token = "0x6006D38")]
    [Address(RVA = "0x2194D60", Offset = "0x2193760", VA = "0x182194D60")]
    public ChatClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D38 token=0x6006D38 RVA=0x2194D60");
    }

    [Token(Token = "0x6006D39")]
    [Address(RVA = "0x2194DD0", Offset = "0x21937D0", VA = "0x182194DD0", Slot = "8")]
    private Coroutine Comfort_002ECommon_002EIUnityScheduller_002EStartCoroutine(IEnumerator enumerator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D39 token=0x6006D39 RVA=0x2194DD0");
    }

    [Token(Token = "0x6006D3A")]
    [Address(RVA = "0x2194DE0", Offset = "0x21937E0", VA = "0x182194DE0")]
    [CompilerGenerated]
    private void _003COnConnect_003Eb__24_0(object sender, ConnectionClosedEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D3A token=0x6006D3A RVA=0x2194DE0");
    }
}
