// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.MovingPlatforms;

[Token(Token = "0x20033B5")]
public class Locomotive : MovingPlatform
{
    [Serializable]
    [Token(Token = "0x20033B6")]
    public class SoundEvent
    {
        [Token(Token = "0x4010957")]
        [FieldOffset(Offset = "0x10")]
        public AudioClip Clip;

        [Token(Token = "0x4010958")]
        [FieldOffset(Offset = "0x18")]
        public ETravelState TravelState;

        [Token(Token = "0x4010959")]
        [FieldOffset(Offset = "0x1C")]
        public float RelativeTime;

        [Token(Token = "0x401095A")]
        [FieldOffset(Offset = "0x20")]
        [HideInInspector]
        public float Time;

        [Token(Token = "0x401095B")]
        [FieldOffset(Offset = "0x24")]
        public bool Loop;

        [Token(Token = "0x401095C")]
        [FieldOffset(Offset = "0x28")]
        public float FadeIn;

        [Token(Token = "0x401095D")]
        [FieldOffset(Offset = "0x2C")]
        public bool InterruptsOther;

        [Token(Token = "0x401095E")]
        [FieldOffset(Offset = "0x30")]
        public float OtherSourceFadeOut;

        [Token(Token = "0x401095F")]
        [FieldOffset(Offset = "0x34")]
        [Range(0f, 1f)]
        public float Volume;

        [Token(Token = "0x4010960")]
        [FieldOffset(Offset = "0x38")]
        public int Rolloff;

        [Token(Token = "0x60139E7")]
        [Address(RVA = "0x127A9F0", Offset = "0x12793F0", VA = "0x18127A9F0")]
        public float SetAbsoluteTime(float[] timings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E7 token=0x60139E7 RVA=0x127A9F0");
        }

        [Token(Token = "0x60139E8")]
        [Address(RVA = "0x127AA30", Offset = "0x1279430", VA = "0x18127AA30")]
        public SoundEvent()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E8 token=0x60139E8 RVA=0x127AA30");
        }
    }

    [Token(Token = "0x20033B7")]
    public enum ETravelState
    {
        [Token(Token = "0x4010962")]
        NotStarted,

        [Token(Token = "0x4010963")]
        OnRouteToDestination,

        [Token(Token = "0x4010964")]
        Arrived,

        [Token(Token = "0x4010965")]
        Departing,

        [Token(Token = "0x4010966")]
        OnRouteBack,

        [Token(Token = "0x4010967")]
        Finished,
    }

    [Serializable]
    [Token(Token = "0x20033B8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010968")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010969")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Keyframe, float> _003C_003E9__49_0;

        [Token(Token = "0x60139E9")]
        [Address(RVA = "0x127AA60", Offset = "0x1279460", VA = "0x18127AA60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E9 token=0x60139E9 RVA=0x127AA60");
        }

        [Token(Token = "0x60139EA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139EA token=0x60139EA RVA=0x6C2000");
        }

        [Token(Token = "0x60139EB")]
        [Address(RVA = "0x1276810", Offset = "0x1275210", VA = "0x181276810")]
        internal float _003CCalculateLength_003Eb__49_0(Keyframe x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139EB token=0x60139EB RVA=0x1276810");
        }
    }

    [Token(Token = "0x20033B9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass49_0
    {
        [Token(Token = "0x401096A")]
        [FieldOffset(Offset = "0x10")]
        public float maxDistance;

        [Token(Token = "0x401096B")]
        [FieldOffset(Offset = "0x18")]
        public Locomotive _003C_003E4__this;

        [Token(Token = "0x60139EC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass49_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139EC token=0x60139EC RVA=0x6C2000");
        }

        [Token(Token = "0x60139ED")]
        [Address(RVA = "0x127AB00", Offset = "0x1279500", VA = "0x18127AB00")]
        internal bool _003CCalculateLength_003Eb__1(Keyframe x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139ED token=0x60139ED RVA=0x127AB00");
        }

        [Token(Token = "0x60139EE")]
        [Address(RVA = "0x127AB20", Offset = "0x1279520", VA = "0x18127AB20")]
        internal bool _003CCalculateLength_003Eb__2(Keyframe x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139EE token=0x60139EE RVA=0x127AB20");
        }

        [Token(Token = "0x60139EF")]
        [Address(RVA = "0x127AB20", Offset = "0x1279520", VA = "0x18127AB20")]
        internal bool _003CCalculateLength_003Eb__3(Keyframe x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139EF token=0x60139EF RVA=0x127AB20");
        }
    }

    [Token(Token = "0x20033BA")]
    [CompilerGenerated]
    private sealed class _003CFadeIn_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401096C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401096D")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401096E")]
        [FieldOffset(Offset = "0x20")]
        public Locomotive _003C_003E4__this;

        [Token(Token = "0x401096F")]
        [FieldOffset(Offset = "0x28")]
        public SoundEvent sound;

        [Token(Token = "0x4010970")]
        [FieldOffset(Offset = "0x30")]
        private AudioSource _003Csource_003E5__2;

        [Token(Token = "0x170032FB")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60139F3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F3 token=0x60139F3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032FC")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60139F5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F5 token=0x60139F5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60139F0")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFadeIn_003Ed__38(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F0 token=0x60139F0 RVA=0x6C2010");
        }

        [Token(Token = "0x60139F1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F1 token=0x60139F1 RVA=0x6C2000");
        }

        [Token(Token = "0x60139F2")]
        [Address(RVA = "0x127AB70", Offset = "0x1279570", VA = "0x18127AB70", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F2 token=0x60139F2 RVA=0x127AB70");
        }

        [Token(Token = "0x60139F4")]
        [Address(RVA = "0x127B100", Offset = "0x1279B00", VA = "0x18127B100", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F4 token=0x60139F4 RVA=0x127B100");
        }
    }

    [Token(Token = "0x20033BB")]
    [CompilerGenerated]
    private sealed class _003CFadeOut_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010971")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010972")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010973")]
        [FieldOffset(Offset = "0x20")]
        public Locomotive _003C_003E4__this;

        [Token(Token = "0x4010974")]
        [FieldOffset(Offset = "0x28")]
        public float time;

        [Token(Token = "0x4010975")]
        [FieldOffset(Offset = "0x30")]
        private AudioSource _003Csource_003E5__2;

        [Token(Token = "0x170032FD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60139F9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F9 token=0x60139F9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032FE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60139FB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139FB token=0x60139FB RVA=0x765DD0"); }
        }

        [Token(Token = "0x60139F6")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFadeOut_003Ed__39(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F6 token=0x60139F6 RVA=0x6C2010");
        }

        [Token(Token = "0x60139F7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F7 token=0x60139F7 RVA=0x6C2000");
        }

        [Token(Token = "0x60139F8")]
        [Address(RVA = "0x127B140", Offset = "0x1279B40", VA = "0x18127B140", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139F8 token=0x60139F8 RVA=0x127B140");
        }

        [Token(Token = "0x60139FA")]
        [Address(RVA = "0x127B4C0", Offset = "0x1279EC0", VA = "0x18127B4C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139FA token=0x60139FA RVA=0x127B4C0");
        }
    }

    [Token(Token = "0x4010942")]
    [FieldOffset(Offset = "0x0")]
    private static float ROUTE_BACK_DURATION;

    [Token(Token = "0x4010943")]
    [FieldOffset(Offset = "0xE8")]
    [Header("Directions Cache")]
    [SerializeField]
    private Vector3[] _cachedDirections;

    [Token(Token = "0x4010944")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private float _cachePredictionDistance;

    [Token(Token = "0x4010945")]
    [FieldOffset(Offset = "0xF8")]
    [Header("Sounds")]
    [SerializeField]
    private AudioSource[] Sources;

    [Token(Token = "0x4010946")]
    [FieldOffset(Offset = "0x100")]
    public SoundEvent[] SoundEvents;

    [Token(Token = "0x4010947")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private AudioSource HummingSource;

    [Token(Token = "0x4010948")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private int _hummingSourceRolloff;

    [Token(Token = "0x4010949")]
    [FieldOffset(Offset = "0x118")]
    [Header("Wheels")]
    [SerializeField]
    private Transform[] WheelTransforms;

    [Token(Token = "0x401094A")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private float _wheelRadius;

    [Token(Token = "0x401094B")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private float[] _travelStateTiming;

    [Token(Token = "0x401094C")]
    [FieldOffset(Offset = "0x130")]
    public readonly BindableState<ETravelState> TravelState;

    [Token(Token = "0x401094D")]
    [FieldOffset(Offset = "0x138")]
    public Carriage[] Carriage;

    [Token(Token = "0x401094E")]
    [FieldOffset(Offset = "0x140")]
    public Action Arrived;

    [Token(Token = "0x401094F")]
    [FieldOffset(Offset = "0x148")]
    public Action Departed;

    [Token(Token = "0x4010950")]
    [FieldOffset(Offset = "0x150")]
    public float DepartTMinus;

    [Token(Token = "0x4010951")]
    [FieldOffset(Offset = "0x154")]
    public bool OnRoute;

    [Token(Token = "0x4010952")]
    [FieldOffset(Offset = "0x158")]
    public float SuspensionBlendFactor;

    [Token(Token = "0x4010953")]
    [FieldOffset(Offset = "0x15C")]
    private float _nextEventTime;

    [Token(Token = "0x4010954")]
    [FieldOffset(Offset = "0x160")]
    private Queue<SoundEvent> _soundQueue;

    [Token(Token = "0x4010955")]
    [FieldOffset(Offset = "0x168")]
    private float _travel;

    [Token(Token = "0x4010956")]
    [FieldOffset(Offset = "0x170")]
    private Action _unbind;

    [Token(Token = "0x170032F7")]
    public override Vector3[] CachedDirections
    {
        [Token(Token = "0x60139CE")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0", Slot = "9")]
        get
        {
            // Reimplemented token=0x060139CE nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cachedDirections;
        }
    }

    [Token(Token = "0x170032F8")]
    public float TravelSpeed
    {
        [Token(Token = "0x60139CF")]
        [Address(RVA = "0x1276820", Offset = "0x1275220", VA = "0x181276820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139CF token=0x60139CF RVA=0x1276820"); }
    }

    [Token(Token = "0x170032F9")]
    private AudioSource ActiveSource
    {
        [Token(Token = "0x60139D0")]
        [Address(RVA = "0x1276880", Offset = "0x1275280", VA = "0x181276880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D0 token=0x60139D0 RVA=0x1276880"); }
    }

    [Token(Token = "0x170032FA")]
    private AudioSource FreeSource
    {
        [Token(Token = "0x60139D1")]
        [Address(RVA = "0x1276990", Offset = "0x1275390", VA = "0x181276990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D1 token=0x60139D1 RVA=0x1276990"); }
    }

    [Token(Token = "0x60139D2")]
    [Address(RVA = "0x1276B90", Offset = "0x1275590", VA = "0x181276B90", Slot = "14")]
    public override void Init(DateTime depart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D2 token=0x60139D2 RVA=0x1276B90");
    }

    [Token(Token = "0x60139D3")]
    [Address(RVA = "0x1277280", Offset = "0x1275C80", VA = "0x181277280")]
    private void TravelStateChanged(ETravelState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D3 token=0x60139D3 RVA=0x1277280");
    }

    [Token(Token = "0x60139D4")]
    [Address(RVA = "0x12774B0", Offset = "0x1275EB0", VA = "0x1812774B0", Slot = "23")]
    public override void OnRouteFinished()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D4 token=0x60139D4 RVA=0x12774B0");
    }

    [Token(Token = "0x60139D5")]
    [Address(RVA = "0x12774F0", Offset = "0x1275EF0", VA = "0x1812774F0")]
    public Vector3 FindNearestPointOnLine(Vector3 origin, Vector3 end, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D5 token=0x60139D5 RVA=0x12774F0");
    }

    [Token(Token = "0x60139D6")]
    [Address(RVA = "0x1277820", Offset = "0x1276220", VA = "0x181277820")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D6 token=0x60139D6 RVA=0x1277820");
    }

    [Token(Token = "0x60139D7")]
    [Address(RVA = "0x1277860", Offset = "0x1276260", VA = "0x181277860")]
    private void Wheels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D7 token=0x60139D7 RVA=0x1277860");
    }

    [Token(Token = "0x60139D8")]
    [Address(RVA = "0x1277C50", Offset = "0x1276650", VA = "0x181277C50")]
    private void ManageSoundEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D8 token=0x60139D8 RVA=0x1277C50");
    }

    [Token(Token = "0x60139D9")]
    [Address(RVA = "0x1278370", Offset = "0x1276D70", VA = "0x181278370")]
    [IteratorStateMachine(typeof(_003CFadeIn_003Ed__38))]
    public IEnumerator FadeIn(SoundEvent sound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139D9 token=0x60139D9 RVA=0x1278370");
    }

    [Token(Token = "0x60139DA")]
    [Address(RVA = "0x1278470", Offset = "0x1276E70", VA = "0x181278470")]
    [IteratorStateMachine(typeof(_003CFadeOut_003Ed__39))]
    public IEnumerator FadeOut(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139DA token=0x60139DA RVA=0x1278470");
    }

    [Token(Token = "0x60139DB")]
    [Address(RVA = "0x1278530", Offset = "0x1276F30", VA = "0x181278530")]
    public void CacheDirections()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139DB token=0x60139DB RVA=0x1278530");
    }

    [Token(Token = "0x60139DC")]
    [Address(RVA = "0x1278A00", Offset = "0x1277400", VA = "0x181278A00", Slot = "18")]
    public override void Move(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139DC token=0x60139DC RVA=0x1278A00");
    }

    [Token(Token = "0x60139DD")]
    [Address(RVA = "0x1278F20", Offset = "0x1277920", VA = "0x181278F20")]
    private void UpdateTravelState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139DD token=0x60139DD RVA=0x1278F20");
    }

    [Token(Token = "0x60139DE")]
    [Address(RVA = "0x1278FD0", Offset = "0x12779D0", VA = "0x181278FD0", Slot = "16")]
    [ContextMenu("Start_position")]
    public override void PlaceAtStartPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139DE token=0x60139DE RVA=0x1278FD0");
    }

    [Token(Token = "0x60139DF")]
    [Address(RVA = "0x1279490", Offset = "0x1277E90", VA = "0x181279490")]
    public float GetArrivedTiming()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139DF token=0x60139DF RVA=0x1279490");
    }

    [Token(Token = "0x60139E0")]
    [Address(RVA = "0x12794C0", Offset = "0x1277EC0", VA = "0x1812794C0", Slot = "17")]
    [ContextMenu("End_Position")]
    public override void PlaceAtEndPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E0 token=0x60139E0 RVA=0x12794C0");
    }

    [Token(Token = "0x60139E1")]
    [Address(RVA = "0x1279C00", Offset = "0x1278600", VA = "0x181279C00", Slot = "22")]
    public override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E1 token=0x60139E1 RVA=0x1279C00");
    }

    [Token(Token = "0x60139E2")]
    [Address(RVA = "0x1279E80", Offset = "0x1278880", VA = "0x181279E80")]
    public void SetBoardingTime(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E2 token=0x60139E2 RVA=0x1279E80");
    }

    [Token(Token = "0x60139E3")]
    [Address(RVA = "0x1279F70", Offset = "0x1278970", VA = "0x181279F70")]
    private void MoveKey(int index, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E3 token=0x60139E3 RVA=0x1279F70");
    }

    [Token(Token = "0x60139E4")]
    [Address(RVA = "0x127A1C0", Offset = "0x1278BC0", VA = "0x18127A1C0", Slot = "15")]
    public override void CalculateLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E4 token=0x60139E4 RVA=0x127A1C0");
    }

    [Token(Token = "0x60139E5")]
    [Address(RVA = "0x127A870", Offset = "0x1279270", VA = "0x18127A870")]
    public Locomotive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E5 token=0x60139E5 RVA=0x127A870");
    }

    [Token(Token = "0x60139E6")]
    [Address(RVA = "0x127A9B0", Offset = "0x12793B0", VA = "0x18127A9B0")]
    static Locomotive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139E6 token=0x60139E6 RVA=0x127A9B0");
    }
}
