// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20025EB")]
public sealed class AreaSubstrateSettings : SerializedScriptableObject
{
    [Token(Token = "0x400D4F9")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Dictionary<EPanelType, IAreaRelatedPanel> _areaRelatedPanels;

    [Token(Token = "0x400D4FA")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Dictionary<EAreaStatus, PanelVisibilitySettings> _panelsVisibilitySettings;

    [Token(Token = "0x17002292")]
    public Dictionary<EPanelType, IAreaRelatedPanel> Panels
    {
        [Token(Token = "0x600EE6C")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x0600EE6C nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaRelatedPanels;
        }
    }

    [Token(Token = "0x17002293")]
    public Dictionary<EAreaStatus, PanelVisibilitySettings> VisibilitySettings
    {
        [Token(Token = "0x600EE6D")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x0600EE6D nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._panelsVisibilitySettings;
        }
    }

    [Token(Token = "0x600EE6E")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public AreaSubstrateSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE6E token=0x600EE6E RVA=0x9624C0");
    }
}
