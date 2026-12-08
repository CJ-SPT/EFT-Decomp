// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D32")]
public class BloodDrop
{
    [Token(Token = "0x4004DE9")]
    [FieldOffset(Offset = "0x10")]
    private Material _material;

    [Token(Token = "0x4004DEA")]
    [FieldOffset(Offset = "0x18")]
    private Vector2 _position;

    [Token(Token = "0x4004DEB")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _scale;

    [Token(Token = "0x4004DEC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _lifetimeId;

    [Token(Token = "0x4004DED")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private int DropNumber__BackingField;

    [Token(Token = "0x4004DEE")]
    [FieldOffset(Offset = "0x30")]
    private readonly float _aspect;

    [Token(Token = "0x17000D96")]
    public int DropNumber
    {
        [Token(Token = "0x6005A2B")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005A2B nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DropNumber__BackingField;
        }
        [Token(Token = "0x6005A2C")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06005A2C nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DropNumber__BackingField = value;
        }
    }

    [Token(Token = "0x6005A2D")]
    [Address(RVA = "0x1F516F0", Offset = "0x1F500F0", VA = "0x181F516F0")]
    public BloodDrop(Material material, float aspect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A2D token=0x6005A2D RVA=0x1F516F0");
    }

    [Token(Token = "0x6005A2E")]
    [Address(RVA = "0x1F517B0", Offset = "0x1F501B0", VA = "0x181F517B0")]
    public void Setup(Vector2 position, Vector3 scale, int dropNumber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A2E token=0x6005A2E RVA=0x1F517B0");
    }

    [Token(Token = "0x6005A2F")]
    [Address(RVA = "0x1F517D0", Offset = "0x1F501D0", VA = "0x181F517D0")]
    public void SetLifetime(float lifetime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A2F token=0x6005A2F RVA=0x1F517D0");
    }

    [Token(Token = "0x6005A30")]
    [Address(RVA = "0x1F51860", Offset = "0x1F50260", VA = "0x181F51860")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A30 token=0x6005A30 RVA=0x1F51860");
    }

    [Token(Token = "0x6005A31")]
    [Address(RVA = "0x1F51A90", Offset = "0x1F50490", VA = "0x181F51A90")]
    static BloodDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A31 token=0x6005A31 RVA=0x1F51A90");
    }
}
