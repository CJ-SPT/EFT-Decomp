// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x200130F")]
public class MouseLook
{
    [Token(Token = "0x4007415")]
    [FieldOffset(Offset = "0x10")]
    public float XSensitivity;

    [Token(Token = "0x4007416")]
    [FieldOffset(Offset = "0x14")]
    public float YSensitivity;

    [Token(Token = "0x4007417")]
    [FieldOffset(Offset = "0x18")]
    public bool clampVerticalRotation;

    [Token(Token = "0x4007418")]
    [FieldOffset(Offset = "0x1C")]
    public float MinimumX;

    [Token(Token = "0x4007419")]
    [FieldOffset(Offset = "0x20")]
    public float MaximumX;

    [Token(Token = "0x400741A")]
    [FieldOffset(Offset = "0x24")]
    public bool smooth;

    [Token(Token = "0x400741B")]
    [FieldOffset(Offset = "0x28")]
    public float smoothTime;

    [Token(Token = "0x400741C")]
    [FieldOffset(Offset = "0x2C")]
    public bool lockCursor;

    [Token(Token = "0x400741D")]
    [FieldOffset(Offset = "0x30")]
    private Quaternion m_CharacterTargetRot;

    [Token(Token = "0x400741E")]
    [FieldOffset(Offset = "0x40")]
    private Quaternion m_CameraTargetRot;

    [Token(Token = "0x400741F")]
    [FieldOffset(Offset = "0x50")]
    private bool m_cursorIsLocked;

    [Token(Token = "0x6007BC0")]
    [Address(RVA = "0x22862E0", Offset = "0x2284CE0", VA = "0x1822862E0")]
    public void Init(Transform character, Transform camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BC0 token=0x6007BC0 RVA=0x22862E0");
    }

    [Token(Token = "0x6007BC1")]
    [Address(RVA = "0x2286450", Offset = "0x2284E50", VA = "0x182286450")]
    public void LookRotation(Transform character, Transform camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BC1 token=0x6007BC1 RVA=0x2286450");
    }

    [Token(Token = "0x6007BC2")]
    [Address(RVA = "0x2286E10", Offset = "0x2285810", VA = "0x182286E10")]
    public void SetCursorLock(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BC2 token=0x6007BC2 RVA=0x2286E10");
    }

    [Token(Token = "0x6007BC3")]
    [Address(RVA = "0x2286EB0", Offset = "0x22858B0", VA = "0x182286EB0")]
    public void UpdateCursorLock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BC3 token=0x6007BC3 RVA=0x2286EB0");
    }

    [Token(Token = "0x6007BC4")]
    [Address(RVA = "0x2286EC0", Offset = "0x22858C0", VA = "0x182286EC0")]
    private void InternalLockUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BC4 token=0x6007BC4 RVA=0x2286EC0");
    }

    [Token(Token = "0x6007BC5")]
    [Address(RVA = "0x2287080", Offset = "0x2285A80", VA = "0x182287080")]
    private Quaternion ClampRotationAroundXAxis(Quaternion q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BC5 token=0x6007BC5 RVA=0x2287080");
    }

    [Token(Token = "0x6007BC6")]
    [Address(RVA = "0x2287130", Offset = "0x2285B30", VA = "0x182287130")]
    public MouseLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BC6 token=0x6007BC6 RVA=0x2287130");
    }
}
