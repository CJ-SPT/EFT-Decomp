// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EF0")]
[ExecuteInEditMode]
public class TerrainLod : MonoBehaviour
{
    [Token(Token = "0x4005CAF")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Terrain _terrain;

    [Token(Token = "0x4005CB0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _terrainLod;

    [Token(Token = "0x4005CB1")]
    [FieldOffset(Offset = "0x30")]
    private bool _disableTerrainDraw;

    [Token(Token = "0x4005CB2")]
    [FieldOffset(Offset = "0x31")]
    private bool _disableTerrainTreesDraw;

    [Token(Token = "0x4005CB3")]
    [FieldOffset(Offset = "0x32")]
    private bool _isVisible;

    [Token(Token = "0x17000FB6")]
    public bool TerrainIsVisible
    {
        [Token(Token = "0x6006596")]
        [Address(RVA = "0xD5CA20", Offset = "0xD5B420", VA = "0x180D5CA20")]
        get
        {
            // Reimplemented token=0x06006596 nativeRVA=0xD5CA20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isVisible;
        }
        [Token(Token = "0x6006595")]
        [Address(RVA = "0x20937D0", Offset = "0x20921D0", VA = "0x1820937D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006595 token=0x6006595 RVA=0x20937D0"); }
    }

    [Token(Token = "0x6006594")]
    [Address(RVA = "0x20937C0", Offset = "0x20921C0", VA = "0x1820937C0")]
    public void SetSettings(bool disableTerrainDraw, bool disableTerrainTreesDraw)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006594 token=0x6006594 RVA=0x20937C0");
    }

    [Token(Token = "0x6006597")]
    [Address(RVA = "0x2093840", Offset = "0x2092240", VA = "0x182093840")]
    public void DestroyLod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006597 token=0x6006597 RVA=0x2093840");
    }

    [Token(Token = "0x6006598")]
    [Address(RVA = "0x20939C0", Offset = "0x20923C0", VA = "0x1820939C0")]
    public TerrainLod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006598 token=0x6006598 RVA=0x20939C0");
    }
}
