// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x200130E")]
[RequireComponent(typeof(CharacterController))]
public class FPController : MonoBehaviour
{
    [Token(Token = "0x4007405")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public float m_WalkSpeed;

    [Token(Token = "0x4007406")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    public float m_RunSpeed;

    [Token(Token = "0x4007407")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    public float m_JumpSpeed;

    [Token(Token = "0x4007408")]
    [FieldOffset(Offset = "0x2C")]
    private bool m_IsWalking;

    [Token(Token = "0x4007409")]
    [FieldOffset(Offset = "0x30")]
    private MouseLook m_MouseLook;

    [Token(Token = "0x400740A")]
    [FieldOffset(Offset = "0x38")]
    private Camera m_Camera;

    [Token(Token = "0x400740B")]
    [FieldOffset(Offset = "0x40")]
    private bool m_Jump;

    [Token(Token = "0x400740C")]
    [FieldOffset(Offset = "0x44")]
    private float m_YRotation;

    [Token(Token = "0x400740D")]
    [FieldOffset(Offset = "0x48")]
    private Vector2 m_Input;

    [Token(Token = "0x400740E")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 m_MoveDir;

    [Token(Token = "0x400740F")]
    [FieldOffset(Offset = "0x60")]
    private CharacterController m_CharacterController;

    [Token(Token = "0x4007410")]
    [FieldOffset(Offset = "0x68")]
    private CollisionFlags m_CollisionFlags;

    [Token(Token = "0x4007411")]
    [FieldOffset(Offset = "0x6C")]
    private bool m_PreviouslyGrounded;

    [Token(Token = "0x4007412")]
    [FieldOffset(Offset = "0x6D")]
    private bool m_Jumping;

    [Token(Token = "0x4007413")]
    [FieldOffset(Offset = "0x70")]
    private float m_StickToGroundForce;

    [Token(Token = "0x4007414")]
    [FieldOffset(Offset = "0x74")]
    private float m_GravityMultiplier;

    [Token(Token = "0x6007BB9")]
    [Address(RVA = "0x2284EB0", Offset = "0x22838B0", VA = "0x182284EB0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB9 token=0x6007BB9 RVA=0x2284EB0");
    }

    [Token(Token = "0x6007BBA")]
    [Address(RVA = "0x22851C0", Offset = "0x2283BC0", VA = "0x1822851C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BBA token=0x6007BBA RVA=0x22851C0");
    }

    [Token(Token = "0x6007BBB")]
    [Address(RVA = "0x2285400", Offset = "0x2283E00", VA = "0x182285400")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BBB token=0x6007BBB RVA=0x2285400");
    }

    [Token(Token = "0x6007BBC")]
    [Address(RVA = "0x2285E10", Offset = "0x2284810", VA = "0x182285E10")]
    private void GetInput(out float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BBC token=0x6007BBC RVA=0x2285E10");
    }

    [Token(Token = "0x6007BBD")]
    [Address(RVA = "0x2285F50", Offset = "0x2284950", VA = "0x182285F50")]
    private void RotateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BBD token=0x6007BBD RVA=0x2285F50");
    }

    [Token(Token = "0x6007BBE")]
    [Address(RVA = "0x2285FB0", Offset = "0x22849B0", VA = "0x182285FB0")]
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BBE token=0x6007BBE RVA=0x2285FB0");
    }

    [Token(Token = "0x6007BBF")]
    [Address(RVA = "0x2286240", Offset = "0x2284C40", VA = "0x182286240")]
    public FPController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BBF token=0x6007BBF RVA=0x2286240");
    }
}
