// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CD3")]
public struct EffectInfoStorage
{
    [Token(Token = "0x400F27D")]
    [FieldOffset(Offset = "0x0")]
    public int ID;

    [Token(Token = "0x400F27E")]
    [FieldOffset(Offset = "0x8")]
    public IHealthController HealthController;

    [Token(Token = "0x400F27F")]
    [FieldOffset(Offset = "0x10")]
    public Type Type;

    [Token(Token = "0x400F280")]
    [FieldOffset(Offset = "0x18")]
    public EBodyPart BodyPart;

    [Token(Token = "0x400F281")]
    [FieldOffset(Offset = "0x1C")]
    public float Strength;

    [Token(Token = "0x400F282")]
    [FieldOffset(Offset = "0x20")]
    public float CurrentStrength;

    [Token(Token = "0x400F283")]
    [FieldOffset(Offset = "0x24")]
    public float DelayTime;

    [Token(Token = "0x400F284")]
    [FieldOffset(Offset = "0x28")]
    public float StateTime;

    [Token(Token = "0x400F285")]
    [FieldOffset(Offset = "0x2C")]
    public float WorkStateTime;

    [Token(Token = "0x400F286")]
    [FieldOffset(Offset = "0x30")]
    public float BuildUpTime;

    [Token(Token = "0x400F287")]
    [FieldOffset(Offset = "0x34")]
    public float ResidueStateTime;

    [Token(Token = "0x400F288")]
    [FieldOffset(Offset = "0x38")]
    public int UpdateTime;

    [Token(Token = "0x400F289")]
    [FieldOffset(Offset = "0x3C")]
    public EEffectState State;

    [Token(Token = "0x60115F0")]
    [Address(RVA = "0x1036970", Offset = "0x1035370", VA = "0x181036970")]
    public void SaveInfo(
        int id,
        IHealthController hController,
        Type type,
        EBodyPart bodyPart,
        float strength,
        float currentStrength,
        float delayTime,
        float stateTime,
        float workStateTime,
        float buildUpTime,
        float residueStateTime,
        EEffectState state
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060115F0 token=0x60115F0 RVA=0x1036970");
    }
}
