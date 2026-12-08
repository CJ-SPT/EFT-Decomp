// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AC5")]
public class AudioGroupResourceMonitor : IAudioGroupResourceMonitor
{
    [Token(Token = "0x2000AC6")]
    private struct ResourceUsageThreshold
    {
        [Token(Token = "0x4004103")]
        [FieldOffset(Offset = "0x0")]
        public readonly float low;

        [Token(Token = "0x4004104")]
        [FieldOffset(Offset = "0x4")]
        public readonly float high;

        [Token(Token = "0x4004105")]
        [FieldOffset(Offset = "0x8")]
        public readonly float critical;

        [Token(Token = "0x6004BBF")]
        [Address(RVA = "0x6E30C0", Offset = "0x6E1AC0", VA = "0x1806E30C0")]
        public ResourceUsageThreshold(float low, float high, float critical)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BBF token=0x6004BBF RVA=0x6E30C0");
        }
    }

    [Token(Token = "0x2000AC7")]
    [CompilerGenerated]
    private sealed class _003CMonitoringCoroutine_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004106")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004107")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004108")]
        [FieldOffset(Offset = "0x20")]
        public AudioGroupResourceMonitor _003C_003E4__this;

        [Token(Token = "0x4004109")]
        [FieldOffset(Offset = "0x28")]
        private WaitForSecondsRealtime _003Cwait_003E5__2;

        [Token(Token = "0x17000BD9")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004BC3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BC3 token=0x6004BC3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000BDA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004BC5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BC5 token=0x6004BC5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004BC0")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CMonitoringCoroutine_003Ed__27(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BC0 token=0x6004BC0 RVA=0x6C2010");
        }

        [Token(Token = "0x6004BC1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BC1 token=0x6004BC1 RVA=0x6C2000");
        }

        [Token(Token = "0x6004BC2")]
        [Address(RVA = "0x1E1E2C0", Offset = "0x1E1CCC0", VA = "0x181E1E2C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BC2 token=0x6004BC2 RVA=0x1E1E2C0");
        }

        [Token(Token = "0x6004BC4")]
        [Address(RVA = "0x1E1E670", Offset = "0x1E1D070", VA = "0x181E1E670", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BC4 token=0x6004BC4 RVA=0x1E1E670");
        }
    }

    [Token(Token = "0x40040F7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ResourceUsageThreshold _defaultThresholdLevels;

    [Token(Token = "0x40040F8")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<BetterAudio.AudioSourceGroupType, ResourceUsageThreshold> _groupThresholds;

    [Token(Token = "0x40040F9")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<BetterAudio.AudioSourceGroupType, EGroupResourcesState> _groupStates;

    [Token(Token = "0x40040FA")]
    [FieldOffset(Offset = "0x20")]
    private readonly BetterAudio _betterAudio;

    [Token(Token = "0x40040FB")]
    [FieldOffset(Offset = "0x28")]
    private float _monitoringInterval;

    [Token(Token = "0x40040FC")]
    [FieldOffset(Offset = "0x2C")]
    private bool _resourcesCritical;

    [Token(Token = "0x40040FD")]
    [FieldOffset(Offset = "0x2D")]
    private bool _monitoringRequested;

    [Token(Token = "0x40040FE")]
    [FieldOffset(Offset = "0x30")]
    private Coroutine _monitoringCoroutine;

    [Token(Token = "0x40040FF")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<BetterAudio.AudioSourceGroupType, float> m_OnLowResources;

    [Token(Token = "0x4004100")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_OnCriticalResources;

    [Token(Token = "0x4004101")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<BetterAudio.AudioSourceGroupType, float> m_OnGroupCriticalResources;

    [Token(Token = "0x4004102")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_OnResourcesRestored;

    [Token(Token = "0x140000DA")]
    public event Action<BetterAudio.AudioSourceGroupType, float> OnLowResources
    {
        [Token(Token = "0x6004BAC")]
        [Address(RVA = "0x1E1CC50", Offset = "0x1E1B650", VA = "0x181E1CC50", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BAC token=0x6004BAC RVA=0x1E1CC50"); }
        [Token(Token = "0x6004BAD")]
        [Address(RVA = "0x1E1CD60", Offset = "0x1E1B760", VA = "0x181E1CD60", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BAD token=0x6004BAD RVA=0x1E1CD60"); }
    }

    [Token(Token = "0x140000DB")]
    public event Action OnCriticalResources
    {
        [Token(Token = "0x6004BAE")]
        [Address(RVA = "0x1E1CE70", Offset = "0x1E1B870", VA = "0x181E1CE70", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BAE token=0x6004BAE RVA=0x1E1CE70"); }
        [Token(Token = "0x6004BAF")]
        [Address(RVA = "0x1E1CF60", Offset = "0x1E1B960", VA = "0x181E1CF60", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BAF token=0x6004BAF RVA=0x1E1CF60"); }
    }

    [Token(Token = "0x140000DC")]
    public event Action<BetterAudio.AudioSourceGroupType, float> OnGroupCriticalResources
    {
        [Token(Token = "0x6004BB0")]
        [Address(RVA = "0x1E1D050", Offset = "0x1E1BA50", VA = "0x181E1D050", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB0 token=0x6004BB0 RVA=0x1E1D050"); }
        [Token(Token = "0x6004BB1")]
        [Address(RVA = "0x1E1D160", Offset = "0x1E1BB60", VA = "0x181E1D160", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB1 token=0x6004BB1 RVA=0x1E1D160"); }
    }

    [Token(Token = "0x140000DD")]
    public event Action OnResourcesRestored
    {
        [Token(Token = "0x6004BB2")]
        [Address(RVA = "0x1E1D270", Offset = "0x1E1BC70", VA = "0x181E1D270", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB2 token=0x6004BB2 RVA=0x1E1D270"); }
        [Token(Token = "0x6004BB3")]
        [Address(RVA = "0x1E1D360", Offset = "0x1E1BD60", VA = "0x181E1D360", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB3 token=0x6004BB3 RVA=0x1E1D360"); }
    }

    [Token(Token = "0x6004BAB")]
    [Address(RVA = "0x1E1C720", Offset = "0x1E1B120", VA = "0x181E1C720")]
    public AudioGroupResourceMonitor(BetterAudio betterAudio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BAB token=0x6004BAB RVA=0x1E1C720");
    }

    [Token(Token = "0x6004BB4")]
    [Address(RVA = "0x1E1D450", Offset = "0x1E1BE50", VA = "0x181E1D450", Slot = "12")]
    public void StartMonitoring(float interval = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB4 token=0x6004BB4 RVA=0x1E1D450");
    }

    [Token(Token = "0x6004BB5")]
    [Address(RVA = "0x1E1D5A0", Offset = "0x1E1BFA0", VA = "0x181E1D5A0", Slot = "13")]
    public void StopMonitoring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB5 token=0x6004BB5 RVA=0x1E1D5A0");
    }

    [Token(Token = "0x6004BB6")]
    [Address(RVA = "0x1E1D910", Offset = "0x1E1C310", VA = "0x181E1D910", Slot = "14")]
    public void SetResourceThreshold(
        BetterAudio.AudioSourceGroupType groupType,
        float lowThreshold,
        float highThreshold,
        float criticalThreshold
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB6 token=0x6004BB6 RVA=0x1E1D910");
    }

    [Token(Token = "0x6004BB7")]
    [Address(RVA = "0x1E1D9C0", Offset = "0x1E1C3C0", VA = "0x181E1D9C0", Slot = "15")]
    public void SetMonitoringInterval(float interval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB7 token=0x6004BB7 RVA=0x1E1D9C0");
    }

    [Token(Token = "0x6004BB8")]
    [Address(RVA = "0x1E1DB30", Offset = "0x1E1C530", VA = "0x181E1DB30")]
    public float GetPoolUsagePercent(BetterAudio.AudioSourceGroupType groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB8 token=0x6004BB8 RVA=0x1E1DB30");
    }

    [Token(Token = "0x6004BB9")]
    [Address(RVA = "0x1E1DBD0", Offset = "0x1E1C5D0", VA = "0x181E1DBD0")]
    [IteratorStateMachine(typeof(_003CMonitoringCoroutine_003Ed__27))]
    private IEnumerator MonitoringCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BB9 token=0x6004BB9 RVA=0x1E1DBD0");
    }

    [Token(Token = "0x6004BBA")]
    [Address(RVA = "0x1E1DC70", Offset = "0x1E1C670", VA = "0x181E1DC70")]
    private EGroupResourcesState GetGroupState(float groupUsagePercent, in ResourceUsageThreshold thresholds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BBA token=0x6004BBA RVA=0x1E1DC70");
    }

    [Token(Token = "0x6004BBB")]
    [Address(RVA = "0x1E1DC90", Offset = "0x1E1C690", VA = "0x181E1DC90")]
    private void ProcessGroupResource(
        BetterAudio.AudioSourceGroupType groupType,
        in ResourceUsageThreshold thresholds,
        ref bool anyCritical
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BBB token=0x6004BBB RVA=0x1E1DC90");
    }

    [Token(Token = "0x6004BBC")]
    [Address(RVA = "0x1E1E080", Offset = "0x1E1CA80", VA = "0x181E1E080")]
    private void CheckOverallCritical(float overallPercent, bool anyCritical)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BBC token=0x6004BBC RVA=0x1E1E080");
    }

    [Token(Token = "0x6004BBD")]
    [Address(RVA = "0x1E1E150", Offset = "0x1E1CB50", VA = "0x181E1E150")]
    private float ComputeOverallPercent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BBD token=0x6004BBD RVA=0x1E1E150");
    }

    [Token(Token = "0x6004BBE")]
    [Address(RVA = "0x1E1E260", Offset = "0x1E1CC60", VA = "0x181E1E260")]
    static AudioGroupResourceMonitor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BBE token=0x6004BBE RVA=0x1E1E260");
    }
}
