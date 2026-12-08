// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011B6")]
internal class StairsOcclusionTransition
{
    [Token(Token = "0x4006C64")]
    [FieldOffset(Offset = "0x10")]
    private readonly float _smoothingFactor;

    [Token(Token = "0x4006C65")]
    [FieldOffset(Offset = "0x14")]
    private readonly float _threshold;

    [Token(Token = "0x4006C66")]
    [FieldOffset(Offset = "0x18")]
    private float _smoothedEffect;

    [Token(Token = "0x170011E2")]
    public float SmoothedEffect
    {
        [Token(Token = "0x600755E")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x0600755E nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smoothedEffect;
        }
    }

    [Token(Token = "0x170011E3")]
    private bool ShouldApply
    {
        [Token(Token = "0x600755F")]
        [Address(RVA = "0x2217400", Offset = "0x2215E00", VA = "0x182217400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600755F token=0x600755F RVA=0x2217400"); }
    }

    [Token(Token = "0x600755D")]
    [Address(RVA = "0x22173E0", Offset = "0x2215DE0", VA = "0x1822173E0")]
    public StairsOcclusionTransition(float smoothingFactor, float threshold = 0.001f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600755D token=0x600755D RVA=0x22173E0");
    }

    [Token(Token = "0x6007560")]
    [Address(RVA = "0x2217410", Offset = "0x2215E10", VA = "0x182217410")]
    public void Update(bool isInStairs, float rawHeight, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007560 token=0x6007560 RVA=0x2217410");
    }

    [Token(Token = "0x6007561")]
    [Address(RVA = "0x2217460", Offset = "0x2215E60", VA = "0x182217460")]
    public bool TryUpdate(SpatialAudioSystem audioSystem, AudioSourceContainer container, Transform listenerTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007561 token=0x6007561 RVA=0x2217460");
    }
}
