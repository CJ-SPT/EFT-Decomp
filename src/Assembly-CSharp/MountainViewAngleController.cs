// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000F06")]
[ExecuteAlways]
public class MountainViewAngleController : MonoBehaviour
{
    [Token(Token = "0x4005DA3")]
    private const string EFFECT_ENABLED = "_EFFECT_ENABLED";

    [Token(Token = "0x4005DA4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _directionLocalXZProperty;

    [Token(Token = "0x4005DA5")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _cosCullProperty;

    [Token(Token = "0x4005DA6")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _cosFeatherProperty;

    [Token(Token = "0x4005DA7")]
    [FieldOffset(Offset = "0x20")]
    private MaterialPropertyBlock _mpb;

    [Token(Token = "0x4005DA8")]
    [FieldOffset(Offset = "0x28")]
    private Renderer[] _renderers;

    [Token(Token = "0x4005DA9")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 360f)]
    private float _directionDegrees;

    [Token(Token = "0x4005DAA")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 270f)]
    private float _cullAngleDegrees;

    [Token(Token = "0x4005DAB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0.001f, 30f)]
    private float _featherDegrees;

    [Token(Token = "0x17000FC3")]
    public float DirectionDegrees
    {
        [Token(Token = "0x6006621")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06006621 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._directionDegrees;
        }
        [Token(Token = "0x6006622")]
        [Address(RVA = "0x20BA840", Offset = "0x20B9240", VA = "0x1820BA840")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006622 token=0x6006622 RVA=0x20BA840"); }
    }

    [Token(Token = "0x17000FC4")]
    public float CullAngleDegrees
    {
        [Token(Token = "0x6006623")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06006623 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cullAngleDegrees;
        }
        [Token(Token = "0x6006624")]
        [Address(RVA = "0x20BA8C0", Offset = "0x20B92C0", VA = "0x1820BA8C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006624 token=0x6006624 RVA=0x20BA8C0"); }
    }

    [Token(Token = "0x17000FC5")]
    public float FeatherDegrees
    {
        [Token(Token = "0x6006625")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06006625 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._featherDegrees;
        }
        [Token(Token = "0x6006626")]
        [Address(RVA = "0x20BA8E0", Offset = "0x20B92E0", VA = "0x1820BA8E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006626 token=0x6006626 RVA=0x20BA8E0"); }
    }

    [Token(Token = "0x6006627")]
    [Address(RVA = "0x20BA910", Offset = "0x20B9310", VA = "0x1820BA910")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006627 token=0x6006627 RVA=0x20BA910");
    }

    [Token(Token = "0x6006628")]
    [Address(RVA = "0x20BAA20", Offset = "0x20B9420", VA = "0x1820BAA20")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006628 token=0x6006628 RVA=0x20BAA20");
    }

    [Token(Token = "0x6006629")]
    [Address(RVA = "0x20BAA60", Offset = "0x20B9460", VA = "0x1820BAA60")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006629 token=0x6006629 RVA=0x20BAA60");
    }

    [Token(Token = "0x600662A")]
    [Address(RVA = "0x20BAB20", Offset = "0x20B9520", VA = "0x1820BAB20")]
    public void UpdateShaderGlobals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600662A token=0x600662A RVA=0x20BAB20");
    }

    [Token(Token = "0x600662B")]
    [Address(RVA = "0x1DBBA10", Offset = "0x1DBA410", VA = "0x181DBBA10")]
    private static float Normalize360(float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600662B token=0x600662B RVA=0x1DBBA10");
    }

    [Token(Token = "0x600662C")]
    [Address(RVA = "0x20BB0B0", Offset = "0x20B9AB0", VA = "0x1820BB0B0")]
    public MountainViewAngleController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600662C token=0x600662C RVA=0x20BB0B0");
    }

    [Token(Token = "0x600662D")]
    [Address(RVA = "0x20BB110", Offset = "0x20B9B10", VA = "0x1820BB110")]
    static MountainViewAngleController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600662D token=0x600662D RVA=0x20BB110");
    }
}
