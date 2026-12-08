// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001274")]
public class EnvironmentSoundBlendSystem : MonoBehaviour, ISoundBlender, IDisposable
{
    [Token(Token = "0x2001275")]
    [CompilerGenerated]
    private sealed class _003CInOutBlendCoroutine_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4007075")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4007076")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4007077")]
        [FieldOffset(Offset = "0x20")]
        public EnvironmentSoundBlendSystem _003C_003E4__this;

        [Token(Token = "0x4007078")]
        [FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4007079")]
        [FieldOffset(Offset = "0x30")]
        private bool _003CisEnteredNow_003E5__2;

        [Token(Token = "0x400707A")]
        [FieldOffset(Offset = "0x34")]
        private PortalCalculatedData _003CoptimalData_003E5__3;

        [Token(Token = "0x1700124D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60078DE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078DE token=0x60078DE RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700124E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60078E0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078E0 token=0x60078E0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60078DB")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CInOutBlendCoroutine_003Ed__40(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078DB token=0x60078DB RVA=0x6C2010");
        }

        [Token(Token = "0x60078DC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078DC token=0x60078DC RVA=0x6C2000");
        }

        [Token(Token = "0x60078DD")]
        [Address(RVA = "0x224F5F0", Offset = "0x224DFF0", VA = "0x18224F5F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078DD token=0x60078DD RVA=0x224F5F0");
        }

        [Token(Token = "0x60078DF")]
        [Address(RVA = "0x224FB50", Offset = "0x224E550", VA = "0x18224FB50", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078DF token=0x60078DF RVA=0x224FB50");
        }
    }

    [Token(Token = "0x4007058")]
    private const int INVALID_PORTAL_ID = 0;

    [Token(Token = "0x4007059")]
    private const float MAX_MIXER_PARAM_VALUE = 1f;

    [Token(Token = "0x400705A")]
    private const float MIN_MIXER_PARAM_VALUE = 0f;

    [Token(Token = "0x400705B")]
    private const float MAX_LOWPASS_FREQ = 22000f;

    [Token(Token = "0x400705C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AmbientSoundBlender[] _ambientSoundBlenders;

    [Token(Token = "0x400705D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 2f)]
    private float _listenerHeightWeight;

    [Token(Token = "0x400705E")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _depthCalculationMult;

    [Token(Token = "0x400705F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 2f)]
    private float _connectedRoomPenalty;

    [Token(Token = "0x4007060")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _neighborRoomPenalty;

    [Token(Token = "0x4007061")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _ignoreDistanceRatio;

    [Token(Token = "0x4007062")]
    [FieldOffset(Offset = "0x40")]
    private readonly EnvironmentBlenderJobScheduler _jobScheduler;

    [Token(Token = "0x4007063")]
    [FieldOffset(Offset = "0x48")]
    private Coroutine _blendCoroutine;

    [Token(Token = "0x4007064")]
    [FieldOffset(Offset = "0x50")]
    private Transform _listenerTransform;

    [Token(Token = "0x4007065")]
    [FieldOffset(Offset = "0x58")]
    private Vector3 _prevListenerPos;

    [Token(Token = "0x4007066")]
    [FieldOffset(Offset = "0x68")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4007067")]
    [FieldOffset(Offset = "0x70")]
    private EAudioRoomTypeMask _currentRoomType;

    [Token(Token = "0x4007068")]
    [FieldOffset(Offset = "0x74")]
    private float _prevOutdoorFilterValue;

    [Token(Token = "0x4007069")]
    [FieldOffset(Offset = "0x78")]
    private int _currentOutdoorRoomID;

    [Token(Token = "0x400706A")]
    [FieldOffset(Offset = "0x7C")]
    private int _currentIndoorRoomID;

    [Token(Token = "0x400706B")]
    [FieldOffset(Offset = "0x80")]
    private int _prevOutdoorRoomID;

    [Token(Token = "0x400706C")]
    [FieldOffset(Offset = "0x88")]
    private PortalData[] _currentOutPortalsData;

    [Token(Token = "0x400706D")]
    [FieldOffset(Offset = "0x90")]
    private short[] _currentIndoorRoomsIDs;

    [Token(Token = "0x400706E")]
    [FieldOffset(Offset = "0x98")]
    private short[] _currentNeighborRoomIDs;

    [Token(Token = "0x400706F")]
    [FieldOffset(Offset = "0xA0")]
    private readonly List<short> _neighborBuffer;

    [Token(Token = "0x4007070")]
    [FieldOffset(Offset = "0xA8")]
    private bool _isDataUpdated;

    [Token(Token = "0x4007071")]
    [FieldOffset(Offset = "0xB0")]
    private CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x4007072")]
    [FieldOffset(Offset = "0xB8")]
    private float _targetValue;

    [Token(Token = "0x4007073")]
    [FieldOffset(Offset = "0xBC")]
    private float _targetOutdoorLowpassFreq;

    [Token(Token = "0x4007074")]
    [FieldOffset(Offset = "0xC0")]
    private bool _disposed;

    [Token(Token = "0x60078C5")]
    [Address(RVA = "0x224C800", Offset = "0x224B200", VA = "0x18224C800", Slot = "4")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C5 token=0x60078C5 RVA=0x224C800");
    }

    [Token(Token = "0x60078C6")]
    [Address(RVA = "0x224D070", Offset = "0x224BA70", VA = "0x18224D070")]
    private void SetInitialVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C6 token=0x60078C6 RVA=0x224D070");
    }

    [Token(Token = "0x60078C7")]
    [Address(RVA = "0x224D250", Offset = "0x224BC50", VA = "0x18224D250")]
    private void SetInitialRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C7 token=0x60078C7 RVA=0x224D250");
    }

    [Token(Token = "0x60078C8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void ManualUpdate(float dt = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C8 token=0x60078C8 RVA=0x6C2000");
    }

    [Token(Token = "0x60078C9")]
    [Address(RVA = "0x224D400", Offset = "0x224BE00", VA = "0x18224D400")]
    private void OnPlayerRoomChanged(MyPlayerRoomChangedEvent roomChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C9 token=0x60078C9 RVA=0x224D400");
    }

    [Token(Token = "0x60078CA")]
    [Address(RVA = "0x224D430", Offset = "0x224BE30", VA = "0x18224D430")]
    private void OnPlayerRoomChanged(ISpatialAudioRoom room, EAudioRoomTypeMask roomType, int outdoorRoomID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078CA token=0x60078CA RVA=0x224D430");
    }

    [Token(Token = "0x60078CB")]
    [Address(RVA = "0x224D710", Offset = "0x224C110", VA = "0x18224D710")]
    private void OnPlayerRoomChangedToOutdoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078CB token=0x60078CB RVA=0x224D710");
    }

    [Token(Token = "0x60078CC")]
    [Address(RVA = "0x224D8A0", Offset = "0x224C2A0", VA = "0x18224D8A0")]
    private void SetOutPortalsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078CC token=0x60078CC RVA=0x224D8A0");
    }

    [Token(Token = "0x60078CD")]
    [Address(RVA = "0x224DBC0", Offset = "0x224C5C0", VA = "0x18224DBC0")]
    private void OnPortalStateChanged(AudioPortalStateChangedEvent stateEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078CD token=0x60078CD RVA=0x224DBC0");
    }

    [Token(Token = "0x60078CE")]
    [Address(RVA = "0x224DD90", Offset = "0x224C790", VA = "0x18224DD90")]
    private void UpdatePortalsData(int portalID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078CE token=0x60078CE RVA=0x224DD90");
    }

    [Token(Token = "0x60078CF")]
    [Address(RVA = "0x224DF00", Offset = "0x224C900", VA = "0x18224DF00")]
    private void OnPlayerRoomChangedToIndoor(ISpatialAudioRoom newRoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078CF token=0x60078CF RVA=0x224DF00");
    }

    [Token(Token = "0x60078D0")]
    [Address(RVA = "0x224E390", Offset = "0x224CD90", VA = "0x18224E390")]
    [IteratorStateMachine(typeof(_003CInOutBlendCoroutine_003Ed__40))]
    private IEnumerator InOutBlendCoroutine(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D0 token=0x60078D0 RVA=0x224E390");
    }

    [Token(Token = "0x60078D1")]
    [Address(RVA = "0x224E490", Offset = "0x224CE90", VA = "0x18224E490")]
    private void CalculateAndApplyMixerParameters(
        in PortalCalculatedData optimalPortalData,
        float maxOutdoorVolume,
        float maxOutdoorFreq,
        float dt
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D1 token=0x60078D1 RVA=0x224E490");
    }

    [Token(Token = "0x60078D2")]
    [Address(RVA = "0x224E7A0", Offset = "0x224D1A0", VA = "0x18224E7A0")]
    private bool IsListenerPositionIdentical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D2 token=0x60078D2 RVA=0x224E7A0");
    }

    [Token(Token = "0x60078D3")]
    [Address(RVA = "0x224E980", Offset = "0x224D380", VA = "0x18224E980")]
    private void SetOutdoorMixerParams(
        float value,
        float maxOutdoorVolume,
        float lowpassFreq,
        float targetBlendDuration = 0.5f,
        bool force = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D3 token=0x60078D3 RVA=0x224E980");
    }

    [Token(Token = "0x60078D4")]
    [Address(RVA = "0x224EA70", Offset = "0x224D470", VA = "0x18224EA70")]
    private void SetIndoorMixerParams(float value, float targetBlendDuration = 0.5f, bool force = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D4 token=0x60078D4 RVA=0x224EA70");
    }

    [Token(Token = "0x60078D5")]
    [Address(RVA = "0xF72D70", Offset = "0xF71770", VA = "0x180F72D70")]
    private void StopCoroutineIfNotNull(ref Coroutine coroutine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D5 token=0x60078D5 RVA=0xF72D70");
    }

    [Token(Token = "0x60078D6")]
    [Address(RVA = "0x224EB20", Offset = "0x224D520", VA = "0x18224EB20")]
    private bool UpdateNeighborRoomData(int roomID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D6 token=0x60078D6 RVA=0x224EB20");
    }

    [Token(Token = "0x60078D7")]
    [Address(RVA = "0x224EF00", Offset = "0x224D900", VA = "0x18224EF00")]
    private static bool IsNeighborListUnchanged(List<short> buffer, short[] current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D7 token=0x60078D7 RVA=0x224EF00");
    }

    [Token(Token = "0x60078D8")]
    [Address(RVA = "0x224EFD0", Offset = "0x224D9D0", VA = "0x18224EFD0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D8 token=0x60078D8 RVA=0x224EFD0");
    }

    [Token(Token = "0x60078D9")]
    [Address(RVA = "0x224EFD0", Offset = "0x224D9D0", VA = "0x18224EFD0", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078D9 token=0x60078D9 RVA=0x224EFD0");
    }

    [Token(Token = "0x60078DA")]
    [Address(RVA = "0x224F150", Offset = "0x224DB50", VA = "0x18224F150")]
    public EnvironmentSoundBlendSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078DA token=0x60078DA RVA=0x224F150");
    }
}
