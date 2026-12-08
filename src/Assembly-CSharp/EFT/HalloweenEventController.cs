// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.GlobalEvents;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20018E9")]
public sealed class HalloweenEventController : IDisposable
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018EA")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x40093CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40093CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40093CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HalloweenEventController _003C_003E4__this;

        [Token(Token = "0x40093CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x40093CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009E9B")]
        [Address(RVA = "0x25933E0", Offset = "0x2591DE0", VA = "0x1825933E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E9B token=0x6009E9B RVA=0x25933E0");
        }

        [Token(Token = "0x6009E9C")]
        [Address(RVA = "0x2593900", Offset = "0x2592300", VA = "0x182593900", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E9C token=0x6009E9C RVA=0x2593900");
        }
    }

    [Token(Token = "0x40093B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly CancellationTokenSource _initializeCancellationTokenSource;

    [Token(Token = "0x40093BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private int _eventTime;

    [Token(Token = "0x40093BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private int _secondsToChange;

    [Token(Token = "0x40093BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private WeatherEventSettings _summonSuccessWeather;

    [Token(Token = "0x40093BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private WeatherEventSettings _startEventWeather;

    [Token(Token = "0x40093BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private WeatherEventSettings _summonFailedWeather;

    [Token(Token = "0x40093BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _initialized;

    [Token(Token = "0x40093C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Action _eventStartedUnsubscribe;

    [Token(Token = "0x40093C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Action _eventStateUnsubscribe;

    [Token(Token = "0x40093C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private DateTime _cachedDateTime;

    [Token(Token = "0x40093C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private DateTime _summonStartTime;

    [Token(Token = "0x40093C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private EEventState _eventState;

    [Token(Token = "0x40093C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private Vector3 _ritualPosition;

    [Token(Token = "0x40093C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private bool _dateTimeCached;

    [Token(Token = "0x40093C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private string _exitNameToSave;

    [Token(Token = "0x40093C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private HalloweenEventVisual _halloweenVisual;

    [Token(Token = "0x40093C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Action _eventExitsUnsubscribe;

    [Token(Token = "0x40093CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action m_OnInitialized;

    [Token(Token = "0x1700183D")]
    public static HalloweenEventController Instance
    {
        [Token(Token = "0x6009E83")]
        [Address(RVA = "0x2591C80", Offset = "0x2590680", VA = "0x182591C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E83 token=0x6009E83 RVA=0x2591C80"); }
    }

    [Token(Token = "0x140001A9")]
    public static event Action OnInitialized
    {
        [Token(Token = "0x6009E84")]
        [Address(RVA = "0x2591DD0", Offset = "0x25907D0", VA = "0x182591DD0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E84 token=0x6009E84 RVA=0x2591DD0"); }
        [Token(Token = "0x6009E85")]
        [Address(RVA = "0x2591EE0", Offset = "0x25908E0", VA = "0x182591EE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E85 token=0x6009E85 RVA=0x2591EE0"); }
    }

    [Token(Token = "0x6009E86")]
    [Address(RVA = "0x2591FF0", Offset = "0x25909F0", VA = "0x182591FF0")]
    public HalloweenEventController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E86 token=0x6009E86 RVA=0x2591FF0");
    }

    [Token(Token = "0x6009E87")]
    [Address(RVA = "0x2592150", Offset = "0x2590B50", VA = "0x182592150")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__23))]
    private Task Init(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E87 token=0x6009E87 RVA=0x2592150");
    }

    [Token(Token = "0x6009E88")]
    [Address(RVA = "0x2592350", Offset = "0x2590D50", VA = "0x182592350")]
    private void SyncEventStateHandler(HalloweenSyncStateEvent syncEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E88 token=0x6009E88 RVA=0x2592350");
    }

    [Token(Token = "0x6009E89")]
    [Address(RVA = "0x2592380", Offset = "0x2590D80", VA = "0x182592380")]
    private void CacheCurrentTime(DateTime initialTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E89 token=0x6009E89 RVA=0x2592380");
    }

    [Token(Token = "0x6009E8A")]
    [Address(RVA = "0x2592410", Offset = "0x2590E10", VA = "0x182592410")]
    public void RegisterClientVisual(HalloweenEventVisual container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E8A token=0x6009E8A RVA=0x2592410");
    }

    [Token(Token = "0x6009E8B")]
    [Address(RVA = "0x2592550", Offset = "0x2590F50", VA = "0x182592550")]
    public void HandleReconnect(SyncClientEventState syncEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E8B token=0x6009E8B RVA=0x2592550");
    }

    [Token(Token = "0x6009E8C")]
    [Address(RVA = "0x25926A0", Offset = "0x25910A0", VA = "0x1825926A0")]
    private void UpdateExits(string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E8C token=0x6009E8C RVA=0x25926A0");
    }

    [Token(Token = "0x6009E8D")]
    [Address(RVA = "0x25928F0", Offset = "0x25912F0", VA = "0x1825928F0")]
    private void SyncExitsState(HalloweenSyncExitsEvent exitsEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E8D token=0x6009E8D RVA=0x25928F0");
    }

    [Token(Token = "0x6009E8E")]
    [Address(RVA = "0x2592910", Offset = "0x2591310", VA = "0x182592910")]
    private void RitualStartedHandler(HalloweenSummonStartedEvent halloweenSummonStartedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E8E token=0x6009E8E RVA=0x2592910");
    }

    [Token(Token = "0x6009E8F")]
    [Address(RVA = "0x2592950", Offset = "0x2591350", VA = "0x182592950")]
    public void SetEventState(EEventState eventState, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E8F token=0x6009E8F RVA=0x2592950");
    }

    [Token(Token = "0x6009E90")]
    [Address(RVA = "0x2592A50", Offset = "0x2591450", VA = "0x182592A50")]
    private void StartEvent(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E90 token=0x6009E90 RVA=0x2592A50");
    }

    [Token(Token = "0x6009E91")]
    [Address(RVA = "0x2592B30", Offset = "0x2591530", VA = "0x182592B30")]
    private void StartSummon(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E91 token=0x6009E91 RVA=0x2592B30");
    }

    [Token(Token = "0x6009E92")]
    [Address(RVA = "0x2592D30", Offset = "0x2591730", VA = "0x182592D30")]
    private void SummonEnd(EEventState state, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E92 token=0x6009E92 RVA=0x2592D30");
    }

    [Token(Token = "0x6009E93")]
    [Address(RVA = "0x2592E80", Offset = "0x2591880", VA = "0x182592E80")]
    private void StopEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E93 token=0x6009E93 RVA=0x2592E80");
    }

    [Token(Token = "0x6009E94")]
    [Address(RVA = "0x2592F70", Offset = "0x2591970", VA = "0x182592F70")]
    private void DisableExitsExceptOne()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E94 token=0x6009E94 RVA=0x2592F70");
    }

    [Token(Token = "0x6009E95")]
    [Address(RVA = "0x2592FC0", Offset = "0x25919C0", VA = "0x182592FC0")]
    private void EnableWeatherEvent(WeatherEventSettings desiredWeather, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E95 token=0x6009E95 RVA=0x2592FC0");
    }

    [Token(Token = "0x6009E96")]
    [Address(RVA = "0x25930B0", Offset = "0x2591AB0", VA = "0x1825930B0")]
    private void ResetWeather()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E96 token=0x6009E96 RVA=0x25930B0");
    }

    [Token(Token = "0x6009E97")]
    [Address(RVA = "0x2593160", Offset = "0x2591B60", VA = "0x182593160")]
    private void DisableWeatherEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E97 token=0x6009E97 RVA=0x2593160");
    }

    [Token(Token = "0x6009E98")]
    [Address(RVA = "0x2593280", Offset = "0x2591C80", VA = "0x182593280")]
    public void DebugAllPlaces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E98 token=0x6009E98 RVA=0x2593280");
    }

    [Token(Token = "0x6009E99")]
    [Address(RVA = "0x25932B0", Offset = "0x2591CB0", VA = "0x1825932B0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E99 token=0x6009E99 RVA=0x25932B0");
    }

    [Token(Token = "0x6009E9A")]
    [Address(RVA = "0x2593370", Offset = "0x2591D70", VA = "0x182593370")]
    [CompilerGenerated]
    private bool _003CUpdateExits_003Eb__28_0(ExfiltrationPoint ep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E9A token=0x6009E9A RVA=0x2593370");
    }
}
