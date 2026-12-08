// NATIVE-BACKED GAME SOURCE. Rendering profile data and list mutation; original reviewed leaves retained.
// Evidence: evidence/renderstack-rendering-profile-recovery.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Data;

[Serializable]
[Token(Token = "0x200039B")]
public class CameraOutputSettingsPair
{
    [Token(Token = "0x4001873")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private CameraType _cameraType;

    [Token(Token = "0x4001874")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private CameraOutputSettings _settings;

    [Token(Token = "0x17000901")]
    public CameraType CameraType
    {
        [Token(Token = "0x600185B")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600185B nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cameraType;
        }
    }

    [Token(Token = "0x17000902")]
    public CameraOutputSettings Settings
    {
        [Token(Token = "0x600185C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600185C nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x600185D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CameraOutputSettingsPair()
    {
        // Reimplemented token=0x0600185D; original native variants in evidence/renderstack-rendering-profile-native.json.
        // Evidence: evidence/renderstack-rendering-profile-recovery.json.
    }
}
