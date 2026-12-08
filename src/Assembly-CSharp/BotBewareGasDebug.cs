// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002C4")]
public class BotBewareGasDebug : MonoBehaviour
{
    [Token(Token = "0x4000E36")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Min(0.01f)]
    private float _affectDurationSeconds;

    [Token(Token = "0x4000E37")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Min(0.05f)]
    private float _sourceSphereRadius;

    [Token(Token = "0x4000E38")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Color _sourceSphereColor;

    [Token(Token = "0x4000E39")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Min(0.05f)]
    private float _lastBotSphereRadius;

    [Token(Token = "0x4000E3A")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Color _lastBotLineColor;

    [Token(Token = "0x4000E3B")]
    [FieldOffset(Offset = "0x50")]
    private BotOwner _lastAffectedBot;

    [Token(Token = "0x6001072")]
    [Address(RVA = "0x2441990", Offset = "0x2440390", VA = "0x182441990")]
    public void ApplyGasEffectFromSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001072 token=0x6001072 RVA=0x2441990");
    }

    [Token(Token = "0x6001073")]
    [Address(RVA = "0x2441C10", Offset = "0x2440610", VA = "0x182441C10")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001073 token=0x6001073 RVA=0x2441C10");
    }

    [Token(Token = "0x6001074")]
    [Address(RVA = "0x2442120", Offset = "0x2440B20", VA = "0x182442120")]
    private static BotOwner FindNearestBotWithBewareGas(Vector3 from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001074 token=0x6001074 RVA=0x2442120");
    }

    [Token(Token = "0x6001075")]
    [Address(RVA = "0x2442610", Offset = "0x2441010", VA = "0x182442610")]
    public BotBewareGasDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001075 token=0x6001075 RVA=0x2442610");
    }
}
