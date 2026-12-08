// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x200154A")]
public class ShoulderRotator : MonoBehaviour
{
    [Token(Token = "0x40081B1")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Weight of shoulder rotation")]
    public float weight;

    [Token(Token = "0x40081B2")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("The greater the offset, the sooner the shoulder will start rotating")]
    public float offset;

    [Token(Token = "0x40081B3")]
    [FieldOffset(Offset = "0x28")]
    private FullBodyBipedIK ik;

    [Token(Token = "0x40081B4")]
    [FieldOffset(Offset = "0x30")]
    private bool skip;

    [Token(Token = "0x60089FA")]
    [Address(RVA = "0x24112F0", Offset = "0x240FCF0", VA = "0x1824112F0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089FA token=0x60089FA RVA=0x24112F0");
    }

    [Token(Token = "0x60089FB")]
    [Address(RVA = "0x24115E0", Offset = "0x240FFE0", VA = "0x1824115E0")]
    private void RotateShoulders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089FB token=0x60089FB RVA=0x24115E0");
    }

    [Token(Token = "0x60089FC")]
    [Address(RVA = "0x2411740", Offset = "0x2410140", VA = "0x182411740")]
    private void RotateShoulder(FullBodyBipedChain chain, float weight, float offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089FC token=0x60089FC RVA=0x2411740");
    }

    [Token(Token = "0x60089FD")]
    [Address(RVA = "0x2411F30", Offset = "0x2410930", VA = "0x182411F30")]
    private IKMapping.BoneMap GetParentBoneMap(FullBodyBipedChain chain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089FD token=0x60089FD RVA=0x2411F30");
    }

    [Token(Token = "0x60089FE")]
    [Address(RVA = "0x2412060", Offset = "0x2410A60", VA = "0x182412060")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089FE token=0x60089FE RVA=0x2412060");
    }

    [Token(Token = "0x60089FF")]
    [Address(RVA = "0x2412260", Offset = "0x2410C60", VA = "0x182412260")]
    public ShoulderRotator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089FF token=0x60089FF RVA=0x2412260");
    }
}
