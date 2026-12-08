// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.
// Evidence: evidence/renderstack-camera-renderer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure;

[Token(Token = "0x200001A")]
public abstract class AntialiasingSettings : ScriptableObject
{
    [Token(Token = "0x40000A5")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private CameraPurpose _cameraPurpose;

    [Token(Token = "0x17000023")]
    public CameraPurpose CameraPurpose
    {
        [Token(Token = "0x600006C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600006C nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cameraPurpose;
        }
    }

    [Token(Token = "0x600006D")]
    public abstract IAntialiasing Create(FeatureContext context);

    [Token(Token = "0x600006E")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    protected AntialiasingSettings()
    {
        // Reimplemented token=0x0600006E nativeRVA=0x9624C0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }
}
