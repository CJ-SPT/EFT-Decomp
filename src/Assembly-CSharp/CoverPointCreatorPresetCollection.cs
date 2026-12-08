// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200012D")]
[CreateAssetMenu(fileName = "CoverPointCreatorPresetCollection", menuName = "Scriptable objects/AI/CoverPointCreator Preset Collection")]
public class CoverPointCreatorPresetCollection : ScriptableObject
{
    [Token(Token = "0x400071F")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<CoverPointCreatorPreset> _presets;

    [Token(Token = "0x1700021C")]
    public List<CoverPointCreatorPreset> Presets
    {
        [Token(Token = "0x60007C0")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060007C0 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._presets;
        }
    }

    [Token(Token = "0x60007C1")]
    [Address(RVA = "0x1B58730", Offset = "0x1B57130", VA = "0x181B58730")]
    public static CoverPointCreatorPreset GetDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007C1 token=0x60007C1 RVA=0x1B58730");
    }

    [Token(Token = "0x60007C2")]
    [Address(RVA = "0x1B587E0", Offset = "0x1B571E0", VA = "0x181B587E0")]
    public CoverPointCreatorPreset GetPresetByName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007C2 token=0x60007C2 RVA=0x1B587E0");
    }

    [Token(Token = "0x60007C3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DrawPresetsInspector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007C3 token=0x60007C3 RVA=0x6C2000");
    }

    [Token(Token = "0x60007C4")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public CoverPointCreatorPresetCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007C4 token=0x60007C4 RVA=0x9624C0");
    }
}
