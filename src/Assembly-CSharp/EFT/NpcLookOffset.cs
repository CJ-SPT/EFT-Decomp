// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020BE")]
public class NpcLookOffset : MonoBehaviour
{
    [Token(Token = "0x400BDA7")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _spineTransform;

    [Token(Token = "0x400BDA8")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x400BDA9")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Head turning speed")]
    [SerializeField]
    private float _degreesPerSecond;

    [Token(Token = "0x400BDAA")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Spine turning speed")]
    [SerializeField]
    private float _degreesPerSecondSpine;

    [Token(Token = "0x400BDAB")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Define percentage or current animState progress to fire the StopOffsetting trigger")]
    [SerializeField]
    [Range(0.2f, 1f)]
    private float _animThreshold;

    [Token(Token = "0x400BDAC")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _gestureBlendSpeed;

    [Token(Token = "0x400BDAD")]
    [FieldOffset(Offset = "0x40")]
    private int _keeperXHash;

    [Token(Token = "0x400BDAE")]
    [FieldOffset(Offset = "0x44")]
    private int _keeperYHash;

    [Token(Token = "0x400BDAF")]
    [FieldOffset(Offset = "0x48")]
    private int _keeperXSpineHash;

    [Token(Token = "0x400BDB0")]
    [FieldOffset(Offset = "0x4C")]
    private int _keeperYSpineHash;

    [Token(Token = "0x400BDB1")]
    [FieldOffset(Offset = "0x50")]
    private int _keeperOffsetWeight;

    [Token(Token = "0x400BDB2")]
    [FieldOffset(Offset = "0x54")]
    private float _offsetWeight;

    [Token(Token = "0x400BDB3")]
    [FieldOffset(Offset = "0x58")]
    private float _targetValue;

    [Token(Token = "0x400BDB4")]
    [FieldOffset(Offset = "0x5C")]
    private int _keeperGestureTrigger;

    [Token(Token = "0x400BDB5")]
    [FieldOffset(Offset = "0x60")]
    private int _defaultStateHash;

    [Token(Token = "0x400BDB6")]
    [FieldOffset(Offset = "0x68")]
    private Transform _targetTransform;

    [Token(Token = "0x400BDB7")]
    [FieldOffset(Offset = "0x70")]
    private bool _gestureAnimInProgress;

    [Token(Token = "0x600D34E")]
    [Address(RVA = "0xB3D7E0", Offset = "0xB3C1E0", VA = "0x180B3D7E0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D34E token=0x600D34E RVA=0xB3D7E0");
    }

    [Token(Token = "0x600D34F")]
    [Address(RVA = "0xB3D9A0", Offset = "0xB3C3A0", VA = "0x180B3D9A0")]
    private void DefineAnimatorHashes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D34F token=0x600D34F RVA=0xB3D9A0");
    }

    [Token(Token = "0x600D350")]
    [Address(RVA = "0xB3DA90", Offset = "0xB3C490", VA = "0x180B3DA90")]
    public void OnPlayerEnter(EftGamePlayerOwner playerOwner, Transform cameraTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D350 token=0x600D350 RVA=0xB3DA90");
    }

    [Token(Token = "0x600D351")]
    [Address(RVA = "0x860160", Offset = "0x85EB60", VA = "0x180860160")]
    public void OnPlayerExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D351 token=0x600D351 RVA=0x860160");
    }

    [Token(Token = "0x600D352")]
    [Address(RVA = "0xB3DAF0", Offset = "0xB3C4F0", VA = "0x180B3DAF0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D352 token=0x600D352 RVA=0xB3DAF0");
    }

    [Token(Token = "0x600D353")]
    [Address(RVA = "0xB3DBB0", Offset = "0xB3C5B0", VA = "0x180B3DBB0")]
    private void TurnTraderToCam()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D353 token=0x600D353 RVA=0xB3DBB0");
    }

    [Token(Token = "0x600D354")]
    [Address(RVA = "0xB3E020", Offset = "0xB3CA20", VA = "0x180B3E020")]
    private void CheckGesturePercentage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D354 token=0x600D354 RVA=0xB3E020");
    }

    [Token(Token = "0x600D355")]
    [Address(RVA = "0xB3E200", Offset = "0xB3CC00", VA = "0x180B3E200")]
    public NpcLookOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D355 token=0x600D355 RVA=0xB3E200");
    }
}
