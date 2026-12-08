// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E90")]
[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class RainControllerOld : MonoBehaviour
{
    [Token(Token = "0x40059F7")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioSource _waterAudio;

    [Token(Token = "0x40059F8")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _maxAudioVolume;

    [Token(Token = "0x40059F9")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _minAudioVolume;

    [Token(Token = "0x40059FA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AnimationCurve _fadeCurve;

    [Token(Token = "0x40059FB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _evaluationTime;

    [Token(Token = "0x40059FC")]
    [FieldOffset(Offset = "0x3C")]
    private float _timer;

    [Token(Token = "0x40059FD")]
    [FieldOffset(Offset = "0x40")]
    private int _goForward;

    [Token(Token = "0x6006308")]
    [Address(RVA = "0x205E0F0", Offset = "0x205CAF0", VA = "0x18205E0F0")]
    private void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006308 token=0x6006308 RVA=0x205E0F0");
    }

    [Token(Token = "0x6006309")]
    [Address(RVA = "0x205E100", Offset = "0x205CB00", VA = "0x18205E100")]
    private void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006309 token=0x6006309 RVA=0x205E100");
    }

    [Token(Token = "0x600630A")]
    [Address(RVA = "0x205E110", Offset = "0x205CB10", VA = "0x18205E110")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600630A token=0x600630A RVA=0x205E110");
    }

    [Token(Token = "0x600630B")]
    [Address(RVA = "0x205E270", Offset = "0x205CC70", VA = "0x18205E270")]
    public RainControllerOld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600630B token=0x600630B RVA=0x205E270");
    }
}
