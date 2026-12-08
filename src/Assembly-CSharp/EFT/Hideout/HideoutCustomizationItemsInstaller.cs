// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002503")]
public sealed class HideoutCustomizationItemsInstaller : MonoBehaviour
{
    [Token(Token = "0x400D0D1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private HideoutCustomizationItemModelSpawnPoint _floorPoint;

    [Token(Token = "0x400D0D2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private HideoutCustomizationItemModelSpawnPoint _wallPoint;

    [Token(Token = "0x400D0D3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private HideoutCustomizationItemModelSpawnPoint _ceilingPoint;

    [Token(Token = "0x400D0D4")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private HideoutCustomizationItemModelSpawnPoint _lightingPoint;

    [Token(Token = "0x400D0D5")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private HideoutCustomizationItemModelSpawnPoint _shootingRangeMarkPoint;

    [Token(Token = "0x400D0D6")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private HideoutCustomizationItemModelSpawnPoint[] _postersPoints;

    [Token(Token = "0x400D0D7")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private HideoutCustomizationItemModelSpawnPoint[] _statuettesPoint;

    [Token(Token = "0x400D0D8")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private MeshRenderer[] _paperTargetsRenderers;

    [Token(Token = "0x400D0D9")]
    [FieldOffset(Offset = "0x60")]
    [Space(10f)]
    [SerializeField]
    private GameObject _wallPlugObject;

    [Token(Token = "0x400D0DA")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private GameObject _floorPlugObject;

    [Token(Token = "0x400D0DB")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _ceilingPlugObject;

    [Token(Token = "0x400D0DC")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Dictionary<string, StashItemModelSpawnPoint> SlotsSpawnPoints__BackingField;

    [Token(Token = "0x400D0DD")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Dictionary<string, HideoutCustomizationItemModelSpawnPoint> AllCustomizationPoints__BackingField;

    [Token(Token = "0x17002199")]
    public Dictionary<string, StashItemModelSpawnPoint> SlotsSpawnPoints
    {
        [Token(Token = "0x600E8AA")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8AA nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SlotsSpawnPoints__BackingField;
        }
        [Token(Token = "0x600E8AB")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8AB token=0x600E8AB RVA=0x722910"); }
    }

    [Token(Token = "0x1700219A")]
    public Dictionary<string, HideoutCustomizationItemModelSpawnPoint> AllCustomizationPoints
    {
        [Token(Token = "0x600E8AC")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8AC nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllCustomizationPoints__BackingField;
        }
        [Token(Token = "0x600E8AD")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8AD token=0x600E8AD RVA=0x722970"); }
    }

    [Token(Token = "0x600E8AE")]
    [Address(RVA = "0xCFF670", Offset = "0xCFE070", VA = "0x180CFF670")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8AE token=0x600E8AE RVA=0xCFF670");
    }

    [Token(Token = "0x600E8AF")]
    [Address(RVA = "0xCFFF20", Offset = "0xCFE920", VA = "0x180CFFF20")]
    private Transform GetSpawnPoint(EHideoutCustomizationType offerType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8AF token=0x600E8AF RVA=0xCFFF20");
    }

    [Token(Token = "0x600E8B0")]
    [Address(RVA = "0xD00050", Offset = "0xCFEA50", VA = "0x180D00050")]
    public void SetItem(EHideoutCustomizationType customizationType, StashItemModel itemObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8B0 token=0x600E8B0 RVA=0xD00050");
    }

    [Token(Token = "0x600E8B1")]
    [Address(RVA = "0xD00350", Offset = "0xCFED50", VA = "0x180D00350")]
    public void SetPaperTargetTexture(Texture texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8B1 token=0x600E8B1 RVA=0xD00350");
    }

    [Token(Token = "0x600E8B2")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HideoutCustomizationItemsInstaller()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8B2 token=0x600E8B2 RVA=0x6C3700");
    }
}
