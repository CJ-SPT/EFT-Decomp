// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001321")]
public abstract class GPUInstancerTerrainManager : GPUInstancerManager
{
    [Token(Token = "0x40074C2")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Terrain _terrain;

    [Token(Token = "0x40074C3")]
    [FieldOffset(Offset = "0xD8")]
    protected bool replacingInstances;

    [Token(Token = "0x40074C4")]
    [FieldOffset(Offset = "0xD9")]
    protected bool initalizingInstances;

    [Token(Token = "0x170012A6")]
    public Terrain terrain
    {
        [Token(Token = "0x6007C51")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get
        {
            // Reimplemented token=0x06007C51 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._terrain;
        }
    }

    [Token(Token = "0x170012A7")]
    protected override bool isCulled
    {
        [Token(Token = "0x6007C52")]
        [Address(RVA = "0x2297680", Offset = "0x2296080", VA = "0x182297680", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C52 token=0x6007C52 RVA=0x2297680"); }
    }

    [Token(Token = "0x6007C53")]
    [Address(RVA = "0x2297730", Offset = "0x2296130", VA = "0x182297730", Slot = "5")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C53 token=0x6007C53 RVA=0x2297730");
    }

    [Token(Token = "0x6007C54")]
    [Address(RVA = "0x2291E00", Offset = "0x2290800", VA = "0x182291E00", Slot = "8")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C54 token=0x6007C54 RVA=0x2291E00");
    }

    [Token(Token = "0x6007C55")]
    [Address(RVA = "0x22978B0", Offset = "0x22962B0", VA = "0x1822978B0", Slot = "9")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C55 token=0x6007C55 RVA=0x22978B0");
    }

    [Token(Token = "0x6007C56")]
    [Address(RVA = "0x2297A90", Offset = "0x2296490", VA = "0x182297A90", Slot = "20")]
    public virtual void SetupManagerWithTerrain(Terrain terrain, bool isOptic = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C56 token=0x6007C56 RVA=0x2297A90");
    }

    [Token(Token = "0x6007C57")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    public GPUInstancerTerrainProxy AddProxyToTerrain()
    {
        // Reimplemented token=0x06007C57 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6007C58")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private static void RemoveTerrainSettings(GPUInstancerTerrainSettings terrainSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C58 token=0x6007C58 RVA=0x6C2000");
    }

    [Token(Token = "0x6007C59")]
    [Address(RVA = "0x2297C50", Offset = "0x2296650", VA = "0x182297C50")]
    protected GPUInstancerTerrainManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C59 token=0x6007C59 RVA=0x2297C50");
    }
}
