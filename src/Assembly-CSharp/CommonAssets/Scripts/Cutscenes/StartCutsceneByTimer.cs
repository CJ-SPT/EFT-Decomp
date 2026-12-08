// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015EB")]
public class StartCutsceneByTimer : MonoBehaviour
{
    [Token(Token = "0x40083BE")]
    [FieldOffset(Offset = "0x20")]
    public bool timerOn;

    [Token(Token = "0x40083BF")]
    [FieldOffset(Offset = "0x28")]
    public string cutsceneId;

    [Token(Token = "0x40083C0")]
    [FieldOffset(Offset = "0x30")]
    public float time;

    [Token(Token = "0x40083C1")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _timeElapsed;

    [Token(Token = "0x40083C2")]
    [FieldOffset(Offset = "0x38")]
    private bool _timerIsUsed;

    [Token(Token = "0x6008D5F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D5F token=0x6008D5F RVA=0x6C2000");
    }

    [Token(Token = "0x6008D60")]
    [Address(RVA = "0x246EF50", Offset = "0x246D950", VA = "0x18246EF50")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D60 token=0x6008D60 RVA=0x246EF50");
    }

    [Token(Token = "0x6008D61")]
    [Address(RVA = "0x246F330", Offset = "0x246DD30", VA = "0x18246F330")]
    public void StartTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D61 token=0x6008D61 RVA=0x246F330");
    }

    [Token(Token = "0x6008D62")]
    [Address(RVA = "0x246F380", Offset = "0x246DD80", VA = "0x18246F380")]
    public void StopTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D62 token=0x6008D62 RVA=0x246F380");
    }

    [Token(Token = "0x6008D63")]
    [Address(RVA = "0x246F3C0", Offset = "0x246DDC0", VA = "0x18246F3C0")]
    public StartCutsceneByTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D63 token=0x6008D63 RVA=0x246F3C0");
    }
}
