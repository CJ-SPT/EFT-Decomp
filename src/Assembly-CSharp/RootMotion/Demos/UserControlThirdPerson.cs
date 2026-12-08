// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.Demos;

[Token(Token = "0x20014C8")]
public class UserControlThirdPerson : MonoBehaviour
{
    [Token(Token = "0x20014C9")]
    public struct State
    {
        [Token(Token = "0x4007E4C")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 move;

        [Token(Token = "0x4007E4D")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 lookPos;

        [Token(Token = "0x4007E4E")]
        [FieldOffset(Offset = "0x18")]
        public bool crouch;

        [Token(Token = "0x4007E4F")]
        [FieldOffset(Offset = "0x19")]
        public bool jump;
    }

    [Token(Token = "0x4007E47")]
    [FieldOffset(Offset = "0x20")]
    public bool walkByDefault;

    [Token(Token = "0x4007E48")]
    [FieldOffset(Offset = "0x21")]
    public bool canCrouch;

    [Token(Token = "0x4007E49")]
    [FieldOffset(Offset = "0x22")]
    public bool canJump;

    [Token(Token = "0x4007E4A")]
    [FieldOffset(Offset = "0x24")]
    public State state;

    [Token(Token = "0x4007E4B")]
    [FieldOffset(Offset = "0x40")]
    protected Transform cam;

    [Token(Token = "0x60085D7")]
    [Address(RVA = "0x2390D70", Offset = "0x238F770", VA = "0x182390D70")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085D7 token=0x60085D7 RVA=0x2390D70");
    }

    [Token(Token = "0x60085D8")]
    [Address(RVA = "0x2390DF0", Offset = "0x238F7F0", VA = "0x182390DF0", Slot = "4")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085D8 token=0x60085D8 RVA=0x2390DF0");
    }

    [Token(Token = "0x60085D9")]
    [Address(RVA = "0x2391460", Offset = "0x238FE60", VA = "0x182391460")]
    public UserControlThirdPerson()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085D9 token=0x60085D9 RVA=0x2391460");
    }
}
