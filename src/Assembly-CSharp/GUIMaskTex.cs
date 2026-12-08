// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EAD")]
internal class GUIMaskTex
{
    [Token(Token = "0x4005AF5")]
    [FieldOffset(Offset = "0x10")]
    private Material _material;

    [Token(Token = "0x4005AF6")]
    [FieldOffset(Offset = "0x18")]
    private Texture _texture;

    [Token(Token = "0x4005AF7")]
    [FieldOffset(Offset = "0x20")]
    private Rect _screenPos;

    [Token(Token = "0x4005AF8")]
    [FieldOffset(Offset = "0x30")]
    private Rect _maskUvPos;

    [Token(Token = "0x4005AF9")]
    [FieldOffset(Offset = "0x40")]
    public bool HorAlign;

    [Token(Token = "0x17000F6D")]
    public Texture Texture
    {
        [Token(Token = "0x60063D9")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060063D9 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._texture;
        }
        [Token(Token = "0x60063DA")]
        [Address(RVA = "0x206F8D0", Offset = "0x206E2D0", VA = "0x18206F8D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063DA token=0x60063DA RVA=0x206F8D0"); }
    }

    [Token(Token = "0x60063DB")]
    [Address(RVA = "0x206FA50", Offset = "0x206E450", VA = "0x18206FA50")]
    public GUIMaskTex(Texture texture, bool horAlign = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063DB token=0x60063DB RVA=0x206FA50");
    }

    [Token(Token = "0x60063DC")]
    [Address(RVA = "0x206FBB0", Offset = "0x206E5B0", VA = "0x18206FBB0")]
    private void UpdateSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063DC token=0x60063DC RVA=0x206FBB0");
    }

    [Token(Token = "0x60063DD")]
    [Address(RVA = "0x206FC50", Offset = "0x206E650", VA = "0x18206FC50")]
    private void Culc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063DD token=0x60063DD RVA=0x206FC50");
    }

    [Token(Token = "0x60063DE")]
    [Address(RVA = "0x206FDA0", Offset = "0x206E7A0", VA = "0x18206FDA0")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063DE token=0x60063DE RVA=0x206FDA0");
    }
}
