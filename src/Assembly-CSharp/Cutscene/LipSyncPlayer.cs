// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using uLipSync;
using UnityEngine;

namespace Cutscene;

[Token(Token = "0x2001048")]
public class LipSyncPlayer : MonoBehaviour
{
    [Token(Token = "0x2001049")]
    [CompilerGenerated]
    private sealed class _003CPlay_Coroutine_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400651F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006520")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006521")]
        [FieldOffset(Offset = "0x20")]
        public LipSyncPlayer _003C_003E4__this;

        [Token(Token = "0x4006522")]
        [FieldOffset(Offset = "0x28")]
        public float startTime;

        [Token(Token = "0x4006523")]
        [FieldOffset(Offset = "0x2C")]
        private float _003Cduration_003E5__2;

        [Token(Token = "0x4006524")]
        [FieldOffset(Offset = "0x30")]
        private double _003CaudioTime_003E5__3;

        [Token(Token = "0x1700108A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006CA5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA5 token=0x6006CA5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700108B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006CA7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA7 token=0x6006CA7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006CA2")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlay_Coroutine_003Ed__54(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA2 token=0x6006CA2 RVA=0x6C2010");
        }

        [Token(Token = "0x6006CA3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA3 token=0x6006CA3 RVA=0x6C2000");
        }

        [Token(Token = "0x6006CA4")]
        [Address(RVA = "0x2187E80", Offset = "0x2186880", VA = "0x182187E80", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA4 token=0x6006CA4 RVA=0x2187E80");
        }

        [Token(Token = "0x6006CA6")]
        [Address(RVA = "0x21880B0", Offset = "0x2186AB0", VA = "0x1821880B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA6 token=0x6006CA6 RVA=0x21880B0");
        }
    }

    [Token(Token = "0x4006503")]
    [FieldOffset(Offset = "0x20")]
    private SkinnedMeshRenderer skinnedMeshRenderer;

    [Token(Token = "0x4006504")]
    [FieldOffset(Offset = "0x28")]
    private BakedData bakedData;

    [Token(Token = "0x4006505")]
    [FieldOffset(Offset = "0x30")]
    private BakedDataWithCurves.CurveData[] curves;

    [Token(Token = "0x4006506")]
    [FieldOffset(Offset = "0x38")]
    private List<uLipSyncBlendShape.BlendShapeInfo> blendShapes;

    [Token(Token = "0x4006507")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float minVolume;

    [Token(Token = "0x4006508")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float maxVolume;

    [Token(Token = "0x4006509")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float smoothness;

    [Token(Token = "0x400650A")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float timeOffset;

    [Token(Token = "0x400650B")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float playVolume;

    [Token(Token = "0x400650C")]
    [FieldOffset(Offset = "0x58")]
    private AudioClip clip;

    [Token(Token = "0x400650D")]
    [FieldOffset(Offset = "0x60")]
    private AudioSource audioSource;

    [Token(Token = "0x400650E")]
    [FieldOffset(Offset = "0x68")]
    private Animator animator;

    [Token(Token = "0x400650F")]
    [FieldOffset(Offset = "0x70")]
    private bool isAllowPlaySound;

    [Token(Token = "0x4006510")]
    [FieldOffset(Offset = "0x74")]
    private float volume;

    [Token(Token = "0x4006511")]
    [FieldOffset(Offset = "0x78")]
    private float openCloseVelocity;

    [Token(Token = "0x4006512")]
    [FieldOffset(Offset = "0x7C")]
    private bool isSettingsCorrect;

    [Token(Token = "0x4006513")]
    [FieldOffset(Offset = "0x80")]
    private float prevNormalizedTime;

    [Token(Token = "0x4006514")]
    [FieldOffset(Offset = "0x84")]
    private float precessDeltaTime;

    [Token(Token = "0x4006515")]
    [FieldOffset(Offset = "0x88")]
    private float currentPlayTime;

    [Token(Token = "0x4006516")]
    [FieldOffset(Offset = "0x90")]
    private Dictionary<string, int> paramsHashed;

    [Token(Token = "0x4006517")]
    [FieldOffset(Offset = "0x98")]
    private Action<string> currentPlayStartCallback;

    [Token(Token = "0x4006518")]
    [FieldOffset(Offset = "0xA0")]
    private Action currentPlayingCallback;

    [Token(Token = "0x4006519")]
    [FieldOffset(Offset = "0xA8")]
    private Coroutine playingCoroutine;

    [Token(Token = "0x400651A")]
    [FieldOffset(Offset = "0xB0")]
    private LipSyncInfo lastInfo;

    [Token(Token = "0x400651B")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Action m_OnStartPlay;

    [Token(Token = "0x400651C")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Action m_OnStopPlay;

    [Token(Token = "0x400651D")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<string> m_TestOnStartPlay;

    [Token(Token = "0x400651E")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private bool IsPlaying__BackingField;

    [Token(Token = "0x17001088")]
    public bool IsPlaying
    {
        [Token(Token = "0x6006C88")]
        [Address(RVA = "0x7D7860", Offset = "0x7D6260", VA = "0x1807D7860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006C88 nativeRVA=0x7D7860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPlaying__BackingField;
        }
        [Token(Token = "0x6006C89")]
        [Address(RVA = "0xAF52B0", Offset = "0xAF3CB0", VA = "0x180AF52B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006C89 nativeRVA=0xAF52B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPlaying__BackingField = value;
        }
    }

    [Token(Token = "0x17001089")]
    public bool IsAllowPlaySound
    {
        [Token(Token = "0x6006C8A")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        get
        {
            // Reimplemented token=0x06006C8A nativeRVA=0x1194870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.isAllowPlaySound;
        }
        [Token(Token = "0x6006C8B")]
        [Address(RVA = "0x21858B0", Offset = "0x21842B0", VA = "0x1821858B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C8B token=0x6006C8B RVA=0x21858B0"); }
    }

    [Token(Token = "0x14000128")]
    public event Action OnStartPlay
    {
        [Token(Token = "0x6006C82")]
        [Address(RVA = "0x2185250", Offset = "0x2183C50", VA = "0x182185250")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C82 token=0x6006C82 RVA=0x2185250"); }
        [Token(Token = "0x6006C83")]
        [Address(RVA = "0x2185350", Offset = "0x2183D50", VA = "0x182185350")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C83 token=0x6006C83 RVA=0x2185350"); }
    }

    [Token(Token = "0x14000129")]
    public event Action OnStopPlay
    {
        [Token(Token = "0x6006C84")]
        [Address(RVA = "0x2185450", Offset = "0x2183E50", VA = "0x182185450")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C84 token=0x6006C84 RVA=0x2185450"); }
        [Token(Token = "0x6006C85")]
        [Address(RVA = "0x2185550", Offset = "0x2183F50", VA = "0x182185550")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C85 token=0x6006C85 RVA=0x2185550"); }
    }

    [Token(Token = "0x1400012A")]
    public static event Action<string> TestOnStartPlay
    {
        [Token(Token = "0x6006C86")]
        [Address(RVA = "0x2185650", Offset = "0x2184050", VA = "0x182185650")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C86 token=0x6006C86 RVA=0x2185650"); }
        [Token(Token = "0x6006C87")]
        [Address(RVA = "0x2185780", Offset = "0x2184180", VA = "0x182185780")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C87 token=0x6006C87 RVA=0x2185780"); }
    }

    [Token(Token = "0x6006C8C")]
    [Address(RVA = "0x21858C0", Offset = "0x21842C0", VA = "0x1821858C0")]
    public void ApplySettings(GameObject source, GameObject target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C8C token=0x6006C8C RVA=0x21858C0");
    }

    [Token(Token = "0x6006C8D")]
    [Address(RVA = "0x2185EC0", Offset = "0x21848C0", VA = "0x182185EC0")]
    public void StartPlay(BakedData bakedData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C8D token=0x6006C8D RVA=0x2185EC0");
    }

    [Token(Token = "0x6006C8E")]
    [Address(RVA = "0x2186280", Offset = "0x2184C80", VA = "0x182186280")]
    public void UpdatePlay(float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C8E token=0x6006C8E RVA=0x2186280");
    }

    [Token(Token = "0x6006C8F")]
    [Address(RVA = "0x2186630", Offset = "0x2185030", VA = "0x182186630")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C8F token=0x6006C8F RVA=0x2186630");
    }

    [Token(Token = "0x6006C90")]
    [Address(RVA = "0x2186700", Offset = "0x2185100", VA = "0x182186700")]
    public void ApplyBakeFrame(LipSyncInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C90 token=0x6006C90 RVA=0x2186700");
    }

    [Token(Token = "0x6006C91")]
    [Address(RVA = "0x2186770", Offset = "0x2185170", VA = "0x182186770")]
    public void ContinueDetachedPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C91 token=0x6006C91 RVA=0x2186770");
    }

    [Token(Token = "0x6006C92")]
    [Address(RVA = "0x21867F0", Offset = "0x21851F0", VA = "0x1821867F0")]
    public bool StopPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C92 token=0x6006C92 RVA=0x21867F0");
    }

    [Token(Token = "0x6006C93")]
    [Address(RVA = "0x2186970", Offset = "0x2185370", VA = "0x182186970")]
    private void UpdateVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C93 token=0x6006C93 RVA=0x2186970");
    }

    [Token(Token = "0x6006C94")]
    [Address(RVA = "0x21869F0", Offset = "0x21853F0", VA = "0x1821869F0")]
    private void UpdateVowels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C94 token=0x6006C94 RVA=0x21869F0");
    }

    [Token(Token = "0x6006C95")]
    [Address(RVA = "0x2186DC0", Offset = "0x21857C0", VA = "0x182186DC0")]
    private void OnApplyBlendShapes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C95 token=0x6006C95 RVA=0x2186DC0");
    }

    [Token(Token = "0x6006C96")]
    [Address(RVA = "0x2187190", Offset = "0x2185B90", VA = "0x182187190")]
    private void ResetBlendShapes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C96 token=0x6006C96 RVA=0x2187190");
    }

    [Token(Token = "0x6006C97")]
    [Address(RVA = "0x21873A0", Offset = "0x2185DA0", VA = "0x1821873A0")]
    private float SmoothDamp(float value, float target, ref float velocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C97 token=0x6006C97 RVA=0x21873A0");
    }

    [Token(Token = "0x6006C98")]
    [Address(RVA = "0x21873C0", Offset = "0x2185DC0", VA = "0x1821873C0")]
    private void PlayAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C98 token=0x6006C98 RVA=0x21873C0");
    }

    [Token(Token = "0x6006C99")]
    [Address(RVA = "0x2187430", Offset = "0x2185E30", VA = "0x182187430")]
    private void AutoPlay(AnimationTrack data, Action<string> onStart, Action onFinish)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C99 token=0x6006C99 RVA=0x2187430");
    }

    [Token(Token = "0x6006C9A")]
    [Address(RVA = "0x21875B0", Offset = "0x2185FB0", VA = "0x1821875B0")]
    [IteratorStateMachine(typeof(_003CPlay_Coroutine_003Ed__54))]
    private IEnumerator Play_Coroutine(float startTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C9A token=0x6006C9A RVA=0x21875B0");
    }

    [Token(Token = "0x6006C9B")]
    [Address(RVA = "0x2187670", Offset = "0x2186070", VA = "0x182187670")]
    private void StopAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C9B token=0x6006C9B RVA=0x2187670");
    }

    [Token(Token = "0x6006C9C")]
    [Address(RVA = "0x2187710", Offset = "0x2186110", VA = "0x182187710")]
    private void ApplyCurves(float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C9C token=0x6006C9C RVA=0x2187710");
    }

    [Token(Token = "0x6006C9D")]
    [Address(RVA = "0x2187890", Offset = "0x2186290", VA = "0x182187890")]
    private void ResetCurves()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C9D token=0x6006C9D RVA=0x2187890");
    }

    [Token(Token = "0x6006C9E")]
    [Address(RVA = "0x2187970", Offset = "0x2186370", VA = "0x182187970")]
    private int GetHashedAnimatorParam(string param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C9E token=0x6006C9E RVA=0x2187970");
    }

    [Token(Token = "0x6006C9F")]
    [Address(RVA = "0x2187B20", Offset = "0x2186520", VA = "0x182187B20")]
    public static LipSyncPlayer GetPlayer(GameObject target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C9F token=0x6006C9F RVA=0x2187B20");
    }

    [Token(Token = "0x6006CA0")]
    [Address(RVA = "0x2187C60", Offset = "0x2186660", VA = "0x182187C60")]
    public static void Play(AnimationTrack data, GameObject target, Action<string> onStart, Action onFinish)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA0 token=0x6006CA0 RVA=0x2187C60");
    }

    [Token(Token = "0x6006CA1")]
    [Address(RVA = "0x2187E00", Offset = "0x2186800", VA = "0x182187E00")]
    public LipSyncPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA1 token=0x6006CA1 RVA=0x2187E00");
    }
}
