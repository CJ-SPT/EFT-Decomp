// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DoubleVisionStructure;

[Token(Token = "0x2000098")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Double Vision")]
public class DoubleVisionProfile : ImageEffectProfile<DoubleVision>
{
    [Token(Token = "0x4000489")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400048A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector2 _displace;

    [Token(Token = "0x400048B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _amount;

    [Token(Token = "0x170001BB")]
    public Shader Shader
    {
        [Token(Token = "0x6000404")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000404 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170001BC")]
    public Vector2 Displace
    {
        [Token(Token = "0x6000405")]
        [Address(RVA = "0x12244B0", Offset = "0x1222EB0", VA = "0x1812244B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000405 token=0x6000405 RVA=0x12244B0"); }
    }

    [Token(Token = "0x170001BD")]
    public float Amount
    {
        [Token(Token = "0x6000406")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000406 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._amount;
        }
    }

    [Token(Token = "0x6000407")]
    [Address(RVA = "0x4A272D0", Offset = "0x4A25CD0", VA = "0x184A272D0", Slot = "6")]
    protected override DoubleVision CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000407 token=0x6000407 RVA=0x4A272D0");
    }

    [Token(Token = "0x6000408")]
    [Address(RVA = "0x4A27450", Offset = "0x4A25E50", VA = "0x184A27450")]
    public DoubleVisionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000408 token=0x6000408 RVA=0x4A27450");
    }
}
