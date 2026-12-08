// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.WiggleStructure;

[Token(Token = "0x2000025")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Wiggle")]
public class WiggleProfile : ImageEffectProfile<Wiggle>
{
    [Token(Token = "0x40000B7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40000B8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _speed;

    [Token(Token = "0x40000B9")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _scale;

    [Token(Token = "0x40000BA")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _str;

    [Token(Token = "0x40000BB")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool _autoTimer;

    [Token(Token = "0x17000039")]
    public Shader Shader
    {
        [Token(Token = "0x60000AA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060000AA nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700003A")]
    public float Speed
    {
        [Token(Token = "0x60000AB")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060000AB nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._speed;
        }
    }

    [Token(Token = "0x1700003B")]
    public float Scale
    {
        [Token(Token = "0x60000AC")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060000AC nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scale;
        }
    }

    [Token(Token = "0x1700003C")]
    public float Str
    {
        [Token(Token = "0x60000AD")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060000AD nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._str;
        }
    }

    [Token(Token = "0x1700003D")]
    public bool AutoTimer
    {
        [Token(Token = "0x60000AE")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
        get
        {
            // Reimplemented token=0x060000AE nativeRVA=0xBD7B00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._autoTimer;
        }
    }

    [Token(Token = "0x60000AF")]
    [Address(RVA = "0x49F8E70", Offset = "0x49F7870", VA = "0x1849F8E70", Slot = "6")]
    protected override Wiggle CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AF token=0x60000AF RVA=0x49F8E70");
    }

    [Token(Token = "0x60000B0")]
    [Address(RVA = "0x49F9000", Offset = "0x49F7A00", VA = "0x1849F9000")]
    public WiggleProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B0 token=0x60000B0 RVA=0x49F9000");
    }
}
