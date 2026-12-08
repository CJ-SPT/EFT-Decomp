// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.OutlineStructure;

[Token(Token = "0x20001B4")]
[CreateAssetMenu(menuName = "RenderStack/Features/Outline")]
public class OutlineProfile : FeatureProfile<Outline>
{
    [Token(Token = "0x4000D25")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private OutlineSettings _settings;

    [Token(Token = "0x4000D26")]
    [FieldOffset(Offset = "0x30")]
    [Space]
    [SerializeField]
    private Shader _outlineShader;

    [Token(Token = "0x4000D27")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _blurShader;

    [Token(Token = "0x4000D28")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x17000522")]
    public OutlineSettings Settings
    {
        [Token(Token = "0x6000C2F")]
        [Address(RVA = "0x1167500", Offset = "0x1165F00", VA = "0x181167500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2F token=0x6000C2F RVA=0x1167500"); }
    }

    [Token(Token = "0x17000523")]
    public Shader OutlineShader
    {
        [Token(Token = "0x6000C30")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000C30 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outlineShader;
        }
    }

    [Token(Token = "0x17000524")]
    public Shader BlurShader
    {
        [Token(Token = "0x6000C31")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000C31 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurShader;
        }
    }

    [Token(Token = "0x17000525")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6000C32")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000C32 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x6000C33")]
    [Address(RVA = "0x4B1BD00", Offset = "0x4B1A700", VA = "0x184B1BD00", Slot = "5")]
    protected override Outline CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C33 token=0x6000C33 RVA=0x4B1BD00");
    }

    [Token(Token = "0x6000C34")]
    [Address(RVA = "0x4B1BE50", Offset = "0x4B1A850", VA = "0x184B1BE50")]
    public OutlineProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C34 token=0x6000C34 RVA=0x4B1BE50");
    }
}
