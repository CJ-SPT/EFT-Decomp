// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using AnimationSystem.RootMotionTable;
using Il2CppDummyDll;
using UnityEngine;

namespace FastAnimatorSystem.TestAnimatorEnvironment;

[Token(Token = "0x2001400")]
public class TestAnimatorSkeleton : MonoBehaviour
{
    [Token(Token = "0x40079CD")]
    [FieldOffset(Offset = "0x20")]
    public Animator animator;

    [Token(Token = "0x40079CE")]
    [FieldOffset(Offset = "0x28")]
    public RuntimeAnimatorController originalAnimatorController;

    [Token(Token = "0x40079CF")]
    [FieldOffset(Offset = "0x30")]
    public TextAsset fastAnimatorJson;

    [Token(Token = "0x40079D0")]
    [FieldOffset(Offset = "0x38")]
    public RootMotionBlendTable blendTable;

    [Token(Token = "0x40079D1")]
    [FieldOffset(Offset = "0x40")]
    public CharacterClipsKeeper clipsKeeper;

    [Token(Token = "0x40079D2")]
    [FieldOffset(Offset = "0x48")]
    public Camera cam;

    [Token(Token = "0x40079D3")]
    [FieldOffset(Offset = "0x50")]
    public PlayableAnimator playableAnimator;

    [Token(Token = "0x40079D4")]
    [FieldOffset(Offset = "0x58")]
    public bool useFastAnimator;

    [Token(Token = "0x40079D5")]
    [FieldOffset(Offset = "0x59")]
    public bool usePlayableWithFast;

    [Token(Token = "0x40079D6")]
    [FieldOffset(Offset = "0x5C")]
    public float speedMult;

    [Token(Token = "0x40079D7")]
    [FieldOffset(Offset = "0x60")]
    public Vector3 rotateAroundVec;

    [Token(Token = "0x40079D8")]
    [FieldOffset(Offset = "0x6C")]
    public bool applyDeltaPosition;

    [Token(Token = "0x40079D9")]
    [FieldOffset(Offset = "0x6D")]
    public bool isVisible;

    [Token(Token = "0x40079DA")]
    [FieldOffset(Offset = "0x70")]
    private Vector3 _lastDelta;

    [Token(Token = "0x40079DB")]
    [FieldOffset(Offset = "0x80")]
    private IAnimator _animator;

    [Token(Token = "0x40079DC")]
    [FieldOffset(Offset = "0x88")]
    private int _prevState;

    [Token(Token = "0x17001322")]
    public IAnimator Animator
    {
        [Token(Token = "0x6008200")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x06008200 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animator;
        }
    }

    [Token(Token = "0x17001323")]
    public Vector3 LastDelta
    {
        [Token(Token = "0x6008202")]
        [Address(RVA = "0x15E1180", Offset = "0x15DFB80", VA = "0x1815E1180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008202 token=0x6008202 RVA=0x15E1180"); }
        [Token(Token = "0x6008203")]
        [Address(RVA = "0x23443B0", Offset = "0x2342DB0", VA = "0x1823443B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008203 token=0x6008203 RVA=0x23443B0"); }
    }

    [Token(Token = "0x6008201")]
    [Address(RVA = "0x2343E40", Offset = "0x2342840", VA = "0x182343E40")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008201 token=0x6008201 RVA=0x2343E40");
    }

    [Token(Token = "0x6008204")]
    [Address(RVA = "0x23443C0", Offset = "0x2342DC0", VA = "0x1823443C0")]
    public void Process(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008204 token=0x6008204 RVA=0x23443C0");
    }

    [Token(Token = "0x6008205")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void PlaySoundBank(string val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008205 token=0x6008205 RVA=0x6C2000");
    }

    [Token(Token = "0x6008206")]
    [Address(RVA = "0x2344870", Offset = "0x2343270", VA = "0x182344870")]
    public AnimatorStateInfoWrapper GetCurrentState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008206 token=0x6008206 RVA=0x2344870");
    }

    [Token(Token = "0x6008207")]
    [Address(RVA = "0x23448F0", Offset = "0x23432F0", VA = "0x1823448F0")]
    public AnimatorStateInfoWrapper GetNextState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008207 token=0x6008207 RVA=0x23448F0");
    }

    [Token(Token = "0x6008208")]
    [Address(RVA = "0x15E1180", Offset = "0x15DFB80", VA = "0x1815E1180")]
    public Vector3 GetDeltaPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008208 token=0x6008208 RVA=0x15E1180");
    }

    [Token(Token = "0x6008209")]
    [Address(RVA = "0x2344970", Offset = "0x2343370", VA = "0x182344970")]
    public TestAnimatorSkeleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008209 token=0x6008209 RVA=0x2344970");
    }
}
