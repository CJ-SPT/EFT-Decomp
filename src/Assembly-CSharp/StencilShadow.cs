// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DB7")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[ScriptOrder(-100)]
public class StencilShadow : MonoBehaviour
{
    [Token(Token = "0x40053A8")]
    [FieldOffset(Offset = "0x20")]
    public Color Ambient;

    [Token(Token = "0x40053A9")]
    [FieldOffset(Offset = "0x30")]
    public AmbientLight.CullingSettings Culling;

    [Token(Token = "0x40053AA")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Renderer Renderer__BackingField;

    [Token(Token = "0x40053AB")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Bounds Bounds__BackingField;

    [Token(Token = "0x40053AC")]
    [FieldOffset(Offset = "0x58")]
    public int DesiredDrawPriority;

    [Token(Token = "0x40053AD")]
    [FieldOffset(Offset = "0x5C")]
    [Range(0f, 1f)]
    public float FogAttenuation;

    [Token(Token = "0x40053AE")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [HideInInspector]
    private int _drawPriority;

    [Token(Token = "0x40053AF")]
    [FieldOffset(Offset = "0x68")]
    private Mesh _sharedMesh;

    [Token(Token = "0x17000E11")]
    public Renderer Renderer
    {
        [Token(Token = "0x6005DB0")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005DB0 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Renderer__BackingField;
        }
        [Token(Token = "0x6005DB1")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DB1 token=0x6005DB1 RVA=0x72C160"); }
    }

    [Token(Token = "0x17000E12")]
    public virtual Bounds Bounds
    {
        [Token(Token = "0x6005DB2")]
        [Address(RVA = "0x1FC4A60", Offset = "0x1FC3460", VA = "0x181FC4A60", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DB2 token=0x6005DB2 RVA=0x1FC4A60"); }
        [Token(Token = "0x6005DB3")]
        [Address(RVA = "0x1FC4A80", Offset = "0x1FC3480", VA = "0x181FC4A80", Slot = "5")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DB3 token=0x6005DB3 RVA=0x1FC4A80"); }
    }

    [Token(Token = "0x17000E13")]
    public int ActualDrawPriority
    {
        [Token(Token = "0x6005DB4")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        get
        {
            // Reimplemented token=0x06005DB4 nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._drawPriority;
        }
    }

    [Token(Token = "0x6005DB5")]
    [Address(RVA = "0x1FC4AA0", Offset = "0x1FC34A0", VA = "0x181FC4AA0")]
    [ContextMenu("Awake")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DB5 token=0x6005DB5 RVA=0x1FC4AA0");
    }

    [Token(Token = "0x6005DB6")]
    [Address(RVA = "0x1FC4F10", Offset = "0x1FC3910", VA = "0x181FC4F10")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DB6 token=0x6005DB6 RVA=0x1FC4F10");
    }

    [Token(Token = "0x6005DB7")]
    [Address(RVA = "0x1FC4F20", Offset = "0x1FC3920", VA = "0x181FC4F20")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DB7 token=0x6005DB7 RVA=0x1FC4F20");
    }

    [Token(Token = "0x6005DB8")]
    [Address(RVA = "0x1FC4F10", Offset = "0x1FC3910", VA = "0x181FC4F10")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DB8 token=0x6005DB8 RVA=0x1FC4F10");
    }

    [Token(Token = "0x6005DB9")]
    [Address(RVA = "0x1FC4F70", Offset = "0x1FC3970", VA = "0x181FC4F70")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DB9 token=0x6005DB9 RVA=0x1FC4F70");
    }

    [Token(Token = "0x6005DBA")]
    [Address(RVA = "0x1FC48D0", Offset = "0x1FC32D0", VA = "0x181FC48D0")]
    public StencilShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DBA token=0x6005DBA RVA=0x1FC48D0");
    }
}
