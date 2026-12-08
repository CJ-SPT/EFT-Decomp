// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020C1")]
public class NpcPlayerLook : MonoBehaviour
{
    [Token(Token = "0x400BDC2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _npcHead;

    [Token(Token = "0x400BDC3")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _lookSpeed;

    [Token(Token = "0x400BDC4")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _dampingAngleMin;

    [Token(Token = "0x400BDC5")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _dampingAngleMax;

    [Token(Token = "0x400BDC6")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _speedCurve;

    [Token(Token = "0x400BDC7")]
    [FieldOffset(Offset = "0x40")]
    private Transform _playerCameraTransform;

    [Token(Token = "0x600D361")]
    [Address(RVA = "0x860160", Offset = "0x85EB60", VA = "0x180860160")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D361 token=0x600D361 RVA=0x860160");
    }

    [Token(Token = "0x600D362")]
    [Address(RVA = "0xB3EBC0", Offset = "0xB3D5C0", VA = "0x180B3EBC0")]
    public void OnPlayerEnter(EftGamePlayerOwner playerOwner, Transform cameraTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D362 token=0x600D362 RVA=0xB3EBC0");
    }

    [Token(Token = "0x600D363")]
    [Address(RVA = "0x860160", Offset = "0x85EB60", VA = "0x180860160")]
    public void OnPlayerExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D363 token=0x600D363 RVA=0x860160");
    }

    [Token(Token = "0x600D364")]
    [Address(RVA = "0xB3EC20", Offset = "0xB3D620", VA = "0x180B3EC20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D364 token=0x600D364 RVA=0xB3EC20");
    }

    [Token(Token = "0x600D365")]
    [Address(RVA = "0xB3F300", Offset = "0xB3DD00", VA = "0x180B3F300")]
    public NpcPlayerLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D365 token=0x600D365 RVA=0xB3F300");
    }
}
