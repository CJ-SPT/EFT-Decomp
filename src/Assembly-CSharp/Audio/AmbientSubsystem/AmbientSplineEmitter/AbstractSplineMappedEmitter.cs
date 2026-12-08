// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012C4")]
public abstract class AbstractSplineMappedEmitter : MonoBehaviour, IPositionTranslator
{
    [Token(Token = "0x17001271")]
    public abstract Vector3 EmitterPosition
    {
        [Token(Token = "0x6007A29")]
        get;
        [Token(Token = "0x6007A2A")]
        protected set;
    }

    [Token(Token = "0x1400014A")]
    public abstract event Action StartEmit;

    [Token(Token = "0x1400014B")]
    public abstract event Action Emitted;

    [Token(Token = "0x1400014C")]
    public abstract event Action Stopped;

    [Token(Token = "0x6007A21")]
    [Address(RVA = "0xD30740", Offset = "0xD2F140", VA = "0x180D30740")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A21 token=0x6007A21 RVA=0xD30740");
    }

    [Token(Token = "0x6007A22")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    protected virtual void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A22 token=0x6007A22 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A2B")]
    public abstract void Translate(Vector3 position);

    [Token(Token = "0x6007A2C")]
    public abstract void SetSpreadRange(Vector2 spreadRange);

    [Token(Token = "0x6007A2D")]
    public abstract void UpdateSpread(float value);

    [Token(Token = "0x6007A2E")]
    public abstract void UpdateSpatialBlend(float value);

    [Token(Token = "0x6007A2F")]
    public abstract void ScaleMaxDistance(float value);

    [Token(Token = "0x6007A30")]
    public abstract void FadeOut(float fadeOutSec);

    [Token(Token = "0x6007A31")]
    public abstract void FadeIn(float fadeInSec);

    [Token(Token = "0x6007A32")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A32 token=0x6007A32 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A33")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected AbstractSplineMappedEmitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A33 token=0x6007A33 RVA=0x6C3700");
    }
}
