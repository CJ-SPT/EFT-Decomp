// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035C5")]
[DisallowMultipleComponent]
[RequireComponent(typeof(LootPointViewer))]
public sealed class LootPoint : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20035C6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40113B2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40113B3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, IEnumerable<string>> _003C_003E9__22_0;

        [Token(Token = "0x40113B4")]
        [FieldOffset(Offset = "0x10")]
        public static Func<GroupLootPoint, WeightedLootPointSpawnPosition> _003C_003E9__23_0;

        [Token(Token = "0x6014A6F")]
        [Address(RVA = "0x13BA060", Offset = "0x13B8A60", VA = "0x1813BA060")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A6F token=0x6014A6F RVA=0x13BA060");
        }

        [Token(Token = "0x6014A70")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A70 token=0x6014A70 RVA=0x6C2000");
        }

        [Token(Token = "0x6014A71")]
        [Address(RVA = "0x13BA100", Offset = "0x13B8B00", VA = "0x1813BA100")]
        internal IEnumerable<string> _003Cget_LootSetFilters_003Eb__22_0(string lootSet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A71 token=0x6014A71 RVA=0x13BA100");
        }

        [Token(Token = "0x6014A72")]
        [Address(RVA = "0x13BA180", Offset = "0x13B8B80", VA = "0x1813BA180")]
        internal WeightedLootPointSpawnPosition _003CAsLootPointParameters_003Eb__23_0(GroupLootPoint position)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A72 token=0x6014A72 RVA=0x13BA180");
        }
    }

    [Token(Token = "0x40113A6")]
    [FieldOffset(Offset = "0x20")]
    public LootPointMode Mode;

    [Token(Token = "0x40113A7")]
    [FieldOffset(Offset = "0x28")]
    public string Id;

    [Token(Token = "0x40113A8")]
    [FieldOffset(Offset = "0x30")]
    public bool Enabled;

    [Token(Token = "0x40113A9")]
    [FieldOffset(Offset = "0x31")]
    public bool UseGravity;

    [Token(Token = "0x40113AA")]
    [FieldOffset(Offset = "0x32")]
    public bool RandomRotation;

    [Token(Token = "0x40113AB")]
    [FieldOffset(Offset = "0x34")]
    public float ChanceModifier;

    [Token(Token = "0x40113AC")]
    [FieldOffset(Offset = "0x38")]
    public bool IsAlwaysSpawn;

    [Token(Token = "0x40113AD")]
    [FieldOffset(Offset = "0x3C")]
    public ELootRarity Rarity;

    [Token(Token = "0x40113AE")]
    [FieldOffset(Offset = "0x40")]
    public bool IgnoreRarity;

    [Token(Token = "0x40113AF")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private List<string> _lootSets;

    [Token(Token = "0x40113B0")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private string[] _filterInclusive;

    [Token(Token = "0x40113B1")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private List<GroupLootPoint> _groupPositions;

    [Token(Token = "0x1700361B")]
    public string[] SelectedFilters
    {
        [Token(Token = "0x6014A5D")]
        [Address(RVA = "0x13B8060", Offset = "0x13B6A60", VA = "0x1813B8060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A5D token=0x6014A5D RVA=0x13B8060"); }
    }

    [Token(Token = "0x1700361C")]
    public List<GroupLootPoint> GroupPositions
    {
        [Token(Token = "0x6014A5E")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06014A5E nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._groupPositions;
        }
    }

    [Token(Token = "0x1700361D")]
    public bool IsGroupPosition
    {
        [Token(Token = "0x6014A5F")]
        [Address(RVA = "0x13B8080", Offset = "0x13B6A80", VA = "0x1813B8080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A5F token=0x6014A5F RVA=0x13B8080"); }
    }

    [Token(Token = "0x1700361E")]
    private string[] LootSetFilters
    {
        [Token(Token = "0x6014A60")]
        [Address(RVA = "0x13B80D0", Offset = "0x13B6AD0", VA = "0x1813B80D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A60 token=0x6014A60 RVA=0x13B80D0"); }
    }

    [Token(Token = "0x6014A5A")]
    [Address(RVA = "0x13B7E00", Offset = "0x13B6800", VA = "0x1813B7E00")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A5A token=0x6014A5A RVA=0x13B7E00");
    }

    [Token(Token = "0x6014A5B")]
    [Address(RVA = "0x13B7EF0", Offset = "0x13B68F0", VA = "0x1813B7EF0")]
    public void GenerateGUID()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A5B token=0x6014A5B RVA=0x13B7EF0");
    }

    [Token(Token = "0x6014A5C")]
    [Address(RVA = "0x13B7FD0", Offset = "0x13B69D0", VA = "0x1813B7FD0")]
    private string GenerateHumanId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A5C token=0x6014A5C RVA=0x13B7FD0");
    }

    [Token(Token = "0x6014A61")]
    [Address(RVA = "0x13B82C0", Offset = "0x13B6CC0", VA = "0x1813B82C0")]
    public LootPointParameters AsLootPointParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A61 token=0x6014A61 RVA=0x13B82C0");
    }

    [Token(Token = "0x6014A62")]
    [Address(RVA = "0x13B8BC0", Offset = "0x13B75C0", VA = "0x1813B8BC0")]
    public void ApplyLootPointParameters(LootPointParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A62 token=0x6014A62 RVA=0x13B8BC0");
    }

    [Token(Token = "0x6014A63")]
    [Address(RVA = "0x13B9030", Offset = "0x13B7A30", VA = "0x1813B9030")]
    public bool IsLootSetSelected(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A63 token=0x6014A63 RVA=0x13B9030");
    }

    [Token(Token = "0x6014A64")]
    [Address(RVA = "0x13B9090", Offset = "0x13B7A90", VA = "0x1813B9090")]
    public void AddLootSet(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A64 token=0x6014A64 RVA=0x13B9090");
    }

    [Token(Token = "0x6014A65")]
    [Address(RVA = "0x13B9150", Offset = "0x13B7B50", VA = "0x1813B9150")]
    public void RemoveLootSet(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A65 token=0x6014A65 RVA=0x13B9150");
    }

    [Token(Token = "0x6014A66")]
    [Address(RVA = "0x13B91B0", Offset = "0x13B7BB0", VA = "0x1813B91B0")]
    public void ClearLootSets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A66 token=0x6014A66 RVA=0x13B91B0");
    }

    [Token(Token = "0x6014A67")]
    [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
    public void SetSelectedFilters(string[] selectedFilters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A67 token=0x6014A67 RVA=0x7226F0");
    }

    [Token(Token = "0x6014A68")]
    [Address(RVA = "0x13B9220", Offset = "0x13B7C20", VA = "0x1813B9220")]
    public void AddGroupPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A68 token=0x6014A68 RVA=0x13B9220");
    }

    [Token(Token = "0x6014A69")]
    [Address(RVA = "0x13B92D0", Offset = "0x13B7CD0", VA = "0x1813B92D0")]
    private GroupLootPoint CreateGroupPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A69 token=0x6014A69 RVA=0x13B92D0");
    }

    [Token(Token = "0x6014A6A")]
    [Address(RVA = "0x13B9540", Offset = "0x13B7F40", VA = "0x1813B9540")]
    public void RemoveGroupPoint(GroupLootPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A6A token=0x6014A6A RVA=0x13B9540");
    }

    [Token(Token = "0x6014A6B")]
    [Address(RVA = "0x13B9620", Offset = "0x13B8020", VA = "0x1813B9620")]
    public void RandomizeRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A6B token=0x6014A6B RVA=0x13B9620");
    }

    [Token(Token = "0x6014A6C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SetDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A6C token=0x6014A6C RVA=0x6C2000");
    }

    [Token(Token = "0x6014A6D")]
    [Address(RVA = "0x13B97A0", Offset = "0x13B81A0", VA = "0x1813B97A0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A6D token=0x6014A6D RVA=0x13B97A0");
    }

    [Token(Token = "0x6014A6E")]
    [Address(RVA = "0x13B9E20", Offset = "0x13B8820", VA = "0x1813B9E20")]
    public LootPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A6E token=0x6014A6E RVA=0x13B9E20");
    }
}
