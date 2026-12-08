// NATIVE-BACKED GAME SOURCE. Rendering profile data and list mutation; original reviewed leaves retained.
// Evidence: evidence/renderstack-rendering-profile-recovery.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Data;

[Token(Token = "0x20003A1")]
public abstract class ImageEffectProfileBase : ScriptableObject
{
    [Token(Token = "0x4001877")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private CameraPurpose _cameraPurpose;

    [Token(Token = "0x4001878")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _isEnabled = true;

    [Token(Token = "0x17000905")]
    public CameraPurpose CameraPurpose
    {
        [Token(Token = "0x600186D")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600186D nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cameraPurpose;
        }
    }

    [Token(Token = "0x17000906")]
    public bool IsEnabled
    {
        [Token(Token = "0x600186E")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x0600186E nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isEnabled;
        }
    }

    [Token(Token = "0x17000907")]
    public abstract Type EffectType
    {
        [Token(Token = "0x600186F")]
        get;
    }

    [Token(Token = "0x6001870")]
    public abstract IImageEffect Create(ImageEffectContext context);

    [Token(Token = "0x6001871")]
    [Address(RVA = "0x31FF6A0", Offset = "0x31FE0A0", VA = "0x1831FF6A0")]
    protected ImageEffectProfileBase()
    {
        // Reimplemented token=0x06001871; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
    }
}
