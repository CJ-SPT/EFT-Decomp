// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationEventSystem;

[Serializable]
[Token(Token = "0x200148E")]
public class LActionSetup
{
    [Token(Token = "0x4007CFB")]
    [FieldOffset(Offset = "0x10")]
    public float StartThreshold;

    [Token(Token = "0x4007CFC")]
    [FieldOffset(Offset = "0x18")]
    public AnimationCurve LayerWeight;

    [Token(Token = "0x4007CFD")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _stateHash;

    [Token(Token = "0x17001383")]
    public int StateHash
    {
        [Token(Token = "0x6008445")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06008445 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stateHash;
        }
        [Token(Token = "0x6008446")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        set
        {
            // Reimplemented token=0x06008446 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._stateHash = value;
        }
    }

    [Token(Token = "0x6008444")]
    [Address(RVA = "0x236ABF0", Offset = "0x23695F0", VA = "0x18236ABF0")]
    public LActionSetup(AnimationCurve animationCurve, float startThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008444 token=0x6008444 RVA=0x236ABF0");
    }
}
