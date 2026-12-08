// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using AOT;
using EFT;
using Il2CppDummyDll;
using Steamworks;
using UnityEngine;

[Token(Token = "0x2000C52")]
[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour
{
    [Token(Token = "0x2000C53")]
    [CompilerGenerated]
    private sealed class _003CMenuStatusTimerCoroutine_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40049CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40049CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40049CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SteamManager _003C_003E4__this;

        [Token(Token = "0x17000D40")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600566D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600566D token=0x600566D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000D41")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600566F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600566F token=0x600566F RVA=0x765DD0"); }
        }

        [Token(Token = "0x600566A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CMenuStatusTimerCoroutine_003Ed__22(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600566A token=0x600566A RVA=0x6C2010");
        }

        [Token(Token = "0x600566B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600566B token=0x600566B RVA=0x6C2000");
        }

        [Token(Token = "0x600566C")]
        [Address(RVA = "0x1F01C20", Offset = "0x1F00620", VA = "0x181F01C20", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600566C token=0x600566C RVA=0x1F01C20");
        }

        [Token(Token = "0x600566E")]
        [Address(RVA = "0x1F01D40", Offset = "0x1F00740", VA = "0x181F01D40", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600566E token=0x600566E RVA=0x1F01D40");
        }
    }

    [Token(Token = "0x40049BB")]
    private const int MENU_ACTIONS_VARIANTS_COUNT = 6;

    [Token(Token = "0x40049BC")]
    private const int MAP_VARIANTS_COUNT = 3;

    [Token(Token = "0x40049BD")]
    public const string TRADING_RAGFAIR_VARIABLE = "Ragfair";

    [Token(Token = "0x40049BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<EEftStatus, string> _statusTokens;

    [Token(Token = "0x40049BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly Dictionary<EEftStatusVariable, string> _statusVariables;

    [Token(Token = "0x40049C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private UpdateEftStatusEvent _pendingStatusEvent;

    [Token(Token = "0x40049C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private UpdateEftStatusEvent _currentStatusEvent;

    [Token(Token = "0x40049C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Coroutine _menuStatusCoroutine;

    [Token(Token = "0x40049C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private DateTime _menuStatusStartTime;

    [Token(Token = "0x40049C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _enabled;

    [Token(Token = "0x40049C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private float _menuStatusChangeDelaySeconds;

    [Token(Token = "0x40049C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected static bool s_EverInitialized;

    [Token(Token = "0x40049C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected static SteamManager s_instance;

    [Token(Token = "0x40049C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    protected bool m_bInitialized;

    [Token(Token = "0x40049C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    protected SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;

    [Token(Token = "0x17000D3D")]
    public static bool InitializedInternal
    {
        [Token(Token = "0x6005652")]
        [Address(RVA = "0x1EFEC30", Offset = "0x1EFD630", VA = "0x181EFEC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005652 token=0x6005652 RVA=0x1EFEC30"); }
    }

    [Token(Token = "0x17000D3E")]
    public static SteamManager Instance
    {
        [Token(Token = "0x6005660")]
        [Address(RVA = "0x1F00370", Offset = "0x1EFED70", VA = "0x181F00370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005660 token=0x6005660 RVA=0x1F00370"); }
    }

    [Token(Token = "0x17000D3F")]
    public static bool Initialized
    {
        [Token(Token = "0x6005661")]
        [Address(RVA = "0x1F00540", Offset = "0x1EFEF40", VA = "0x181F00540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005661 token=0x6005661 RVA=0x1F00540"); }
    }

    [Token(Token = "0x6005653")]
    [Address(RVA = "0x1EFED60", Offset = "0x1EFD760", VA = "0x181EFED60")]
    public void SubscribeGlobalEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005653 token=0x6005653 RVA=0x1EFED60");
    }

    [Token(Token = "0x6005654")]
    [Address(RVA = "0x1EFEE10", Offset = "0x1EFD810", VA = "0x181EFEE10")]
    public void Init(EEftStatus initialStatus, [Optional] IReadOnlyDictionary<EEftStatusVariable, string> additionalData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005654 token=0x6005654 RVA=0x1EFEE10");
    }

    [Token(Token = "0x6005655")]
    [Address(RVA = "0x1EFEFA0", Offset = "0x1EFD9A0", VA = "0x181EFEFA0")]
    private void SetPlayerInfo(string side, string level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005655 token=0x6005655 RVA=0x1EFEFA0");
    }

    [Token(Token = "0x6005656")]
    [Address(RVA = "0x1EFF010", Offset = "0x1EFDA10", VA = "0x181EFF010")]
    private void OnUpdateSteamStatus(UpdateEftStatusEvent statusEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005656 token=0x6005656 RVA=0x1EFF010");
    }

    [Token(Token = "0x6005657")]
    [Address(RVA = "0x1EFF400", Offset = "0x1EFDE00", VA = "0x181EFF400")]
    private void UpdateStatus(UpdateEftStatusEvent statusEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005657 token=0x6005657 RVA=0x1EFF400");
    }

    [Token(Token = "0x6005658")]
    [Address(RVA = "0x1EFF650", Offset = "0x1EFE050", VA = "0x181EFF650")]
    private void SetVariableText(UpdateEftStatusEvent statusEvent, out bool setPlaceHolder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005658 token=0x6005658 RVA=0x1EFF650");
    }

    [Token(Token = "0x6005659")]
    [Address(RVA = "0x1EFFD10", Offset = "0x1EFE710", VA = "0x181EFFD10")]
    private static void SetStatus(EEftStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005659 token=0x6005659 RVA=0x1EFFD10");
    }

    [Token(Token = "0x600565A")]
    [Address(RVA = "0x1EFFEA0", Offset = "0x1EFE8A0", VA = "0x181EFFEA0")]
    private static void SetStatusVariable(EEftStatusVariable statusVariable, string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600565A token=0x600565A RVA=0x1EFFEA0");
    }

    [Token(Token = "0x600565B")]
    [Address(RVA = "0x1F00030", Offset = "0x1EFEA30", VA = "0x181F00030")]
    private bool IsMenuTimerElapsed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600565B token=0x600565B RVA=0x1F00030");
    }

    [Token(Token = "0x600565C")]
    [Address(RVA = "0x1F00120", Offset = "0x1EFEB20", VA = "0x181F00120")]
    [IteratorStateMachine(typeof(_003CMenuStatusTimerCoroutine_003Ed__22))]
    private IEnumerator MenuStatusTimerCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600565C token=0x600565C RVA=0x1F00120");
    }

    [Token(Token = "0x600565D")]
    [Address(RVA = "0x1F001C0", Offset = "0x1EFEBC0", VA = "0x181F001C0")]
    private void StartMenuStatusTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600565D token=0x600565D RVA=0x1F001C0");
    }

    [Token(Token = "0x600565E")]
    [Address(RVA = "0x1F00330", Offset = "0x1EFED30", VA = "0x181F00330")]
    private void StopMenuStatusTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600565E token=0x600565E RVA=0x1F00330");
    }

    [Token(Token = "0x600565F")]
    [Address(RVA = "0x1F00350", Offset = "0x1EFED50", VA = "0x181F00350")]
    private bool IsMenuStatus(EEftStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600565F token=0x600565F RVA=0x1F00350");
    }

    [Token(Token = "0x6005662")]
    [Address(RVA = "0x1F005A0", Offset = "0x1EFEFA0", VA = "0x181F005A0")]
    [MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
    protected static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005662 token=0x6005662 RVA=0x1F005A0");
    }

    [Token(Token = "0x6005663")]
    [Address(RVA = "0x1F005F0", Offset = "0x1EFEFF0", VA = "0x181F005F0")]
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void InitOnPlayMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005663 token=0x6005663 RVA=0x1F005F0");
    }

    [Token(Token = "0x6005664")]
    [Address(RVA = "0x1F006C0", Offset = "0x1EFF0C0", VA = "0x181F006C0", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005664 token=0x6005664 RVA=0x1F006C0");
    }

    [Token(Token = "0x6005665")]
    [Address(RVA = "0x1F00DA0", Offset = "0x1EFF7A0", VA = "0x181F00DA0", Slot = "5")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005665 token=0x6005665 RVA=0x1F00DA0");
    }

    [Token(Token = "0x6005666")]
    [Address(RVA = "0x1F010E0", Offset = "0x1EFFAE0", VA = "0x181F010E0", Slot = "6")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005666 token=0x6005666 RVA=0x1F010E0");
    }

    [Token(Token = "0x6005667")]
    [Address(RVA = "0x1F01580", Offset = "0x1EFFF80", VA = "0x181F01580", Slot = "7")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005667 token=0x6005667 RVA=0x1F01580");
    }

    [Token(Token = "0x6005668")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SteamManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005668 token=0x6005668 RVA=0x6C3700");
    }

    [Token(Token = "0x6005669")]
    [Address(RVA = "0x1F015E0", Offset = "0x1EFFFE0", VA = "0x181F015E0")]
    static SteamManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005669 token=0x6005669 RVA=0x1F015E0");
    }
}
