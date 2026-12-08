// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x20026AE")]
public class RailCameraMoveSettings
{
    [Token(Token = "0x400D89E")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private float _delta;

    [Token(Token = "0x400D89F")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _defaultNormalizedTime;

    [Token(Token = "0x400D8A0")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Animation _animation;

    [Token(Token = "0x400D8A1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _animationSpeed;

    [Token(Token = "0x1700232D")]
    public float Delta
    {
        [Token(Token = "0x600F265")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x0600F265 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._delta;
        }
    }

    [Token(Token = "0x1700232E")]
    public float DefaultNormalizedTime
    {
        [Token(Token = "0x600F266")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x0600F266 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._defaultNormalizedTime;
        }
    }

    [Token(Token = "0x1700232F")]
    public Animation Animation
    {
        [Token(Token = "0x600F267")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600F267 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animation;
        }
    }

    [Token(Token = "0x17002330")]
    public float AnimationSpeed
    {
        [Token(Token = "0x600F268")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x0600F268 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animationSpeed;
        }
    }

    [Token(Token = "0x600F269")]
    [Address(RVA = "0xDDB450", Offset = "0xDD9E50", VA = "0x180DDB450")]
    public RailCameraMoveSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F269 token=0x600F269 RVA=0xDDB450");
    }
}
