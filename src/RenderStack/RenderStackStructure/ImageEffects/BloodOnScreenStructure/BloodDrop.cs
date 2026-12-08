// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.BloodOnScreenStructure;

[Token(Token = "0x20000C8")]
public class BloodDrop
{
    [Token(Token = "0x4000610")]
    [FieldOffset(Offset = "0x10")]
    private Material _material;

    [Token(Token = "0x4000611")]
    [FieldOffset(Offset = "0x18")]
    private Vector2 _position;

    [Token(Token = "0x4000612")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _scale;

    [Token(Token = "0x4000613")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _lifetimeId;

    [Token(Token = "0x4000614")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private int DropNumber__BackingField;

    [Token(Token = "0x4000615")]
    [FieldOffset(Offset = "0x30")]
    private readonly float _aspect;

    [Token(Token = "0x17000252")]
    public int DropNumber
    {
        [Token(Token = "0x6000555")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000555 nativeRVA=0x871A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.DropNumber__BackingField;
        }
        [Token(Token = "0x6000556")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000556 nativeRVA=0x871A60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.DropNumber__BackingField = value;
        }
    }

    [Token(Token = "0x6000557")]
    [Address(RVA = "0x4AAA210", Offset = "0x4AA8C10", VA = "0x184AAA210")]
    public BloodDrop(Material material, float aspect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000557 token=0x6000557 RVA=0x4AAA210");
    }

    [Token(Token = "0x6000558")]
    [Address(RVA = "0x1F517B0", Offset = "0x1F501B0", VA = "0x181F517B0")]
    public void Setup(Vector2 position, Vector3 scale, int dropNumber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000558 token=0x6000558 RVA=0x1F517B0");
    }

    [Token(Token = "0x6000559")]
    [Address(RVA = "0x4AAA2D0", Offset = "0x4AA8CD0", VA = "0x184AAA2D0")]
    public void SetLifetime(float lifetime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000559 token=0x6000559 RVA=0x4AAA2D0");
    }

    [Token(Token = "0x600055A")]
    [Address(RVA = "0x1F51860", Offset = "0x1F50260", VA = "0x181F51860")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055A token=0x600055A RVA=0x1F51860");
    }

    [Token(Token = "0x600055B")]
    [Address(RVA = "0x4AAA360", Offset = "0x4AA8D60", VA = "0x184AAA360")]
    static BloodDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055B token=0x600055B RVA=0x4AAA360");
    }
}
