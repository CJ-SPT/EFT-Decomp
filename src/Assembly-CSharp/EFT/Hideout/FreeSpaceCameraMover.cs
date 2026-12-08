// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002684")]
public class FreeSpaceCameraMover : ICameraMover, IDisposable
{
    [Token(Token = "0x400D7B2")]
    [FieldOffset(Offset = "0x10")]
    private readonly FreeSpaceCameraMoveSettings _moveSettings;

    [Token(Token = "0x400D7B3")]
    [FieldOffset(Offset = "0x18")]
    private Transform _cameraParent;

    [Token(Token = "0x400D7B4")]
    [FieldOffset(Offset = "0x20")]
    private bool _edgePanSuppressed;

    [Token(Token = "0x600F168")]
    [Address(RVA = "0xDC7860", Offset = "0xDC6260", VA = "0x180DC7860")]
    public FreeSpaceCameraMover(FreeSpaceCameraMoveSettings moveSettings, Transform cameraParent, Transform virtualCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F168 token=0x600F168 RVA=0xDC7860");
    }

    [Token(Token = "0x600F169")]
    [Address(RVA = "0xDC7A10", Offset = "0xDC6410", VA = "0x180DC7A10", Slot = "4")]
    public void Move(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F169 token=0x600F169 RVA=0xDC7A10");
    }

    [Token(Token = "0x600F16A")]
    [Address(RVA = "0xDC7A50", Offset = "0xDC6450", VA = "0x180DC7A50")]
    private void Move(Vector3 direction, float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F16A token=0x600F16A RVA=0xDC7A50");
    }

    [Token(Token = "0x600F16B")]
    [Address(RVA = "0xDC7C00", Offset = "0xDC6600", VA = "0x180DC7C00", Slot = "6")]
    public void MoveAccordingMousePosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F16B token=0x600F16B RVA=0xDC7C00");
    }

    [Token(Token = "0x600F16C")]
    [Address(RVA = "0xA1EC80", Offset = "0xA1D680", VA = "0x180A1EC80", Slot = "7")]
    public void SuppressEdgePan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F16C token=0x600F16C RVA=0xA1EC80");
    }

    [Token(Token = "0x600F16D")]
    [Address(RVA = "0xDC8080", Offset = "0xDC6A80", VA = "0x180DC8080")]
    private bool PointerInsideEdge(float mouseX, float mouseY, float widthMax, float heightMax)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F16D token=0x600F16D RVA=0xDC8080");
    }

    [Token(Token = "0x600F16E")]
    [Address(RVA = "0xDC80C0", Offset = "0xDC6AC0", VA = "0x180DC80C0")]
    private float GetMoveSpeedAccordingMousePosition(float position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F16E token=0x600F16E RVA=0xDC80C0");
    }

    [Token(Token = "0x600F16F")]
    [Address(RVA = "0xDC80F0", Offset = "0xDC6AF0", VA = "0x180DC80F0", Slot = "8")]
    public void SetPosition(object position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F16F token=0x600F16F RVA=0xDC80F0");
    }

    [Token(Token = "0x600F170")]
    [Address(RVA = "0xDC8210", Offset = "0xDC6C10", VA = "0x180DC8210", Slot = "5")]
    public void Rotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F170 token=0x600F170 RVA=0xDC8210");
    }

    [Token(Token = "0x600F171")]
    [Address(RVA = "0xDC84B0", Offset = "0xDC6EB0", VA = "0x180DC84B0")]
    private Vector3 ClampTargetPosition(Vector3 newPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F171 token=0x600F171 RVA=0xDC84B0");
    }

    [Token(Token = "0x600F172")]
    [Address(RVA = "0xA46840", Offset = "0xA45240", VA = "0x180A46840", Slot = "9")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F172 token=0x600F172 RVA=0xA46840");
    }
}
