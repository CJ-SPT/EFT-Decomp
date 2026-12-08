// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Map;

[Token(Token = "0x20040EC")]
[Obfuscation(Exclude = true)]
public class SimplePocketMap : UIElement
{
    [Token(Token = "0x20040ED")]
    public class JsonMapConfig
    {
        [Token(Token = "0x4015210")]
        [FieldOffset(Offset = "0x10")]
        public string bundlePath;

        [Token(Token = "0x4015211")]
        [FieldOffset(Offset = "0x18")]
        public int mapSizeX;

        [Token(Token = "0x4015212")]
        [FieldOffset(Offset = "0x1C")]
        public int mapSizeY;

        [Token(Token = "0x4015213")]
        [FieldOffset(Offset = "0x20")]
        public int tileSizeX;

        [Token(Token = "0x4015214")]
        [FieldOffset(Offset = "0x24")]
        public int tileSizeY;

        [Token(Token = "0x4015215")]
        [FieldOffset(Offset = "0x28")]
        public int scaledVariantsCount;

        [Token(Token = "0x6018C3F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public JsonMapConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C3F token=0x6018C3F RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20040EE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015216")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015217")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<int> _003C_003E9__22_0;

        [Token(Token = "0x6018C40")]
        [Address(RVA = "0x19A35C0", Offset = "0x19A1FC0", VA = "0x1819A35C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C40 token=0x6018C40 RVA=0x19A35C0");
        }

        [Token(Token = "0x6018C41")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C41 token=0x6018C41 RVA=0x6C2000");
        }

        [Token(Token = "0x6018C42")]
        [Address(RVA = "0x19A3660", Offset = "0x19A2060", VA = "0x1819A3660")]
        internal int _003CLoadConfig_003Eb__22_0(int x, int y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C42 token=0x6018C42 RVA=0x19A3660");
        }
    }

    [Token(Token = "0x4015203")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ScrollRect _scrollRect;

    [Token(Token = "0x4015204")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private PocketMapTile _pocketMapTile;

    [Token(Token = "0x4015205")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _tilesContainer;

    [Token(Token = "0x4015206")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4015207")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private bool Shown__BackingField;

    [Token(Token = "0x4015208")]
    [FieldOffset(Offset = "0x98")]
    protected MapComponent Map;

    [Token(Token = "0x4015209")]
    [FieldOffset(Offset = "0xA0")]
    protected Vector2 MapSize;

    [Token(Token = "0x401520A")]
    [FieldOffset(Offset = "0xA8")]
    private Vector2 _tileSize;

    [Token(Token = "0x401520B")]
    [FieldOffset(Offset = "0xB0")]
    private string _bundlePath;

    [Token(Token = "0x401520C")]
    [FieldOffset(Offset = "0xB8")]
    private PocketMapConfig _pocketMapConfig;

    [Token(Token = "0x401520D")]
    [FieldOffset(Offset = "0xC0")]
    protected readonly List<PocketMapTile> Tiles;

    [Token(Token = "0x401520E")]
    [FieldOffset(Offset = "0xC8")]
    private readonly List<int> _tileScaleVariants;

    [Token(Token = "0x401520F")]
    [FieldOffset(Offset = "0xD0")]
    private SimpleMapBundleLoader _bundleLoader;

    [Token(Token = "0x17003DB8")]
    public bool Shown
    {
        [Token(Token = "0x6018C33")]
        [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018C33 nativeRVA=0xD53260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Shown__BackingField;
        }
        [Token(Token = "0x6018C34")]
        [Address(RVA = "0xDC1FC0", Offset = "0xDC09C0", VA = "0x180DC1FC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06018C34 nativeRVA=0xDC1FC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Shown__BackingField = value;
        }
    }

    [Token(Token = "0x6018C35")]
    [Address(RVA = "0x19A1CB0", Offset = "0x19A06B0", VA = "0x1819A1CB0", Slot = "19")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C35 token=0x6018C35 RVA=0x19A1CB0");
    }

    [Token(Token = "0x6018C36")]
    [Address(RVA = "0x19A1D60", Offset = "0x19A0760", VA = "0x1819A1D60", Slot = "20")]
    public virtual void Show(MapComponent map)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C36 token=0x6018C36 RVA=0x19A1D60");
    }

    [Token(Token = "0x6018C37")]
    [Address(RVA = "0x19A20A0", Offset = "0x19A0AA0", VA = "0x1819A20A0")]
    private void BundleLoaded(PocketMapConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C37 token=0x6018C37 RVA=0x19A20A0");
    }

    [Token(Token = "0x6018C38")]
    [Address(RVA = "0x19A22F0", Offset = "0x19A0CF0", VA = "0x1819A22F0")]
    public void ShowOnPath(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C38 token=0x6018C38 RVA=0x19A22F0");
    }

    [Token(Token = "0x6018C39")]
    [Address(RVA = "0x19A2910", Offset = "0x19A1310", VA = "0x1819A2910")]
    protected void CheckTilesForUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C39 token=0x6018C39 RVA=0x19A2910");
    }

    [Token(Token = "0x6018C3A")]
    [Address(RVA = "0x19A2A70", Offset = "0x19A1470", VA = "0x1819A2A70")]
    private void LoadConfig(string configRelativePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C3A token=0x6018C3A RVA=0x19A2A70");
    }

    [Token(Token = "0x6018C3B")]
    [Address(RVA = "0x19A2F40", Offset = "0x19A1940", VA = "0x1819A2F40", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C3B token=0x6018C3B RVA=0x19A2F40");
    }

    [Token(Token = "0x6018C3C")]
    [Address(RVA = "0x19A3340", Offset = "0x19A1D40", VA = "0x1819A3340")]
    private void UnloadMapBundle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C3C token=0x6018C3C RVA=0x19A3340");
    }

    [Token(Token = "0x6018C3D")]
    [Address(RVA = "0x19A3430", Offset = "0x19A1E30", VA = "0x1819A3430")]
    public SimplePocketMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C3D token=0x6018C3D RVA=0x19A3430");
    }

    [Token(Token = "0x6018C3E")]
    [Address(RVA = "0x19A35B0", Offset = "0x19A1FB0", VA = "0x1819A35B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_0(Vector2 arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C3E token=0x6018C3E RVA=0x19A35B0");
    }
}
