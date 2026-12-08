// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E37")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class Posteffect : MonoBehaviour
{
    [Token(Token = "0x40056B3")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected Shader EffectShader;

    [Token(Token = "0x40056B4")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected string EffectValueName;

    [Token(Token = "0x40056B5")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _effectAmount;

    [Token(Token = "0x40056B6")]
    [FieldOffset(Offset = "0x38")]
    protected Material EffectMaterial;

    [Token(Token = "0x17000EF3")]
    public float EffectAmount
    {
        [Token(Token = "0x60060B6")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060060B6 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._effectAmount;
        }
        [Token(Token = "0x60060B7")]
        [Address(RVA = "0x201CD90", Offset = "0x201B790", VA = "0x18201CD90")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B7 token=0x60060B7 RVA=0x201CD90"); }
    }

    [Token(Token = "0x60060B8")]
    [Address(RVA = "0x201CDB0", Offset = "0x201B7B0", VA = "0x18201CDB0", Slot = "4")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B8 token=0x60060B8 RVA=0x201CDB0");
    }

    [Token(Token = "0x60060B9")]
    [Address(RVA = "0x201CFE0", Offset = "0x201B9E0", VA = "0x18201CFE0", Slot = "5")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destanation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B9 token=0x60060B9 RVA=0x201CFE0");
    }

    [Token(Token = "0x60060BA")]
    [Address(RVA = "0x201D130", Offset = "0x201BB30", VA = "0x18201D130")]
    public Posteffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060BA token=0x60060BA RVA=0x201D130");
    }
}
