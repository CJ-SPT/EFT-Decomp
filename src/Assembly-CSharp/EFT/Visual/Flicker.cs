// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022F3")]
[ExecuteInEditMode]
public class Flicker : MonoBehaviour, IComponent
{
    [Token(Token = "0x20022F4")]
    protected enum ECurveType
    {
        [Token(Token = "0x400C872")]
        SelectTypeForGenerate,

        [Token(Token = "0x400C873")]
        Random,

        [Token(Token = "0x400C874")]
        Sin,

        [Token(Token = "0x400C875")]
        Triangle,

        [Token(Token = "0x400C876")]
        Saw,

        [Token(Token = "0x400C877")]
        Square,
    }

    [Token(Token = "0x400C867")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected float Frequency;

    [Token(Token = "0x400C868")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    protected float Intensity;

    [Token(Token = "0x400C869")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected float IntensityShift;

    [Token(Token = "0x400C86A")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    protected float TimeShift;

    [Token(Token = "0x400C86B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    protected AnimationCurve Curve;

    [Token(Token = "0x400C86C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    protected ECurveType Generate;

    [Token(Token = "0x400C86D")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    protected bool RandomTimeShift;

    [Token(Token = "0x400C86E")]
    [FieldOffset(Offset = "0x3D")]
    [SerializeField]
    protected bool FullRandomCurve;

    [Token(Token = "0x400C86F")]
    [FieldOffset(Offset = "0x40")]
    public float CullingCoef;

    [Token(Token = "0x400C870")]
    [FieldOffset(Offset = "0x44")]
    protected float RandomSeed;

    [Token(Token = "0x600DF82")]
    [Address(RVA = "0xC61770", Offset = "0xC60170", VA = "0x180C61770", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF82 token=0x600DF82 RVA=0xC61770");
    }

    [Token(Token = "0x600DF83")]
    [Address(RVA = "0xC61820", Offset = "0xC60220", VA = "0x180C61820", Slot = "5")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF83 token=0x600DF83 RVA=0xC61820");
    }

    [Token(Token = "0x600DF84")]
    [Address(RVA = "0xC61890", Offset = "0xC60290", VA = "0x180C61890", Slot = "6")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF84 token=0x600DF84 RVA=0xC61890");
    }

    [Token(Token = "0x600DF85")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF85 token=0x600DF85 RVA=0x6C2000");
    }

    [Token(Token = "0x600DF86")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetCurve(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF86 token=0x600DF86 RVA=0x7D5EE0");
    }

    [Token(Token = "0x600DF87")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF87 token=0x600DF87 RVA=0x6C2000");
    }

    [Token(Token = "0x600DF88")]
    [Address(RVA = "0xC61900", Offset = "0xC60300", VA = "0x180C61900")]
    public Flicker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF88 token=0x600DF88 RVA=0xC61900");
    }
}
