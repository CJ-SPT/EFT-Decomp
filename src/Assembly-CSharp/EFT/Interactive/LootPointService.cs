// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035C9")]
public sealed class LootPointService : SelfInitializedSingleton<LootPointService>
{
    [Serializable]
    [Token(Token = "0x20035CA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40113C4")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40113C5")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<MongoID, ItemTemplate>, MongoID> _003C_003E9__34_0;

        [Token(Token = "0x40113C6")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<MongoID, ItemTemplate>, LootPointNode> _003C_003E9__34_1;

        [Token(Token = "0x40113C7")]
        [FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> _003C_003E9__34_2;

        [Token(Token = "0x40113C8")]
        [FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<string, LootPointNode>, MongoID> _003C_003E9__35_0;

        [Token(Token = "0x6014A86")]
        [Address(RVA = "0x13BC830", Offset = "0x13BB230", VA = "0x1813BC830")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A86 token=0x6014A86 RVA=0x13BC830");
        }

        [Token(Token = "0x6014A87")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A87 token=0x6014A87 RVA=0x6C2000");
        }

        [Token(Token = "0x6014A88")]
        [Address(RVA = "0x13BC8D0", Offset = "0x13BB2D0", VA = "0x1813BC8D0")]
        internal MongoID _003CInitItemNodesTree_003Eb__34_0(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A88 token=0x6014A88 RVA=0x13BC8D0");
        }

        [Token(Token = "0x6014A89")]
        [Address(RVA = "0x13BC920", Offset = "0x13BB320", VA = "0x1813BC920")]
        internal LootPointNode _003CInitItemNodesTree_003Eb__34_1(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A89 token=0x6014A89 RVA=0x13BC920");
        }

        [Token(Token = "0x6014A8A")]
        [Address(RVA = "0x13BCB50", Offset = "0x13BB550", VA = "0x1813BCB50")]
        internal bool _003CInitItemNodesTree_003Eb__34_2(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A8A token=0x6014A8A RVA=0x13BCB50");
        }

        [Token(Token = "0x6014A8B")]
        [Address(RVA = "0x13BCBB0", Offset = "0x13BB5B0", VA = "0x1813BCBB0")]
        internal MongoID _003CInitPresetNodesTree_003Eb__35_0(KeyValuePair<string, LootPointNode> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A8B token=0x6014A8B RVA=0x13BCBB0");
        }
    }

    [Token(Token = "0x20035CB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x40113C9")]
        [FieldOffset(Offset = "0x10")]
        public Dictionary<MongoID, LootPointNode> nodes;

        [Token(Token = "0x6014A8C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A8C token=0x6014A8C RVA=0x6C2000");
        }

        [Token(Token = "0x6014A8D")]
        [Address(RVA = "0x13BCC20", Offset = "0x13BB620", VA = "0x1813BCC20")]
        internal LootPointNode _003CInitItemNodesTree_003Eb__3(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A8D token=0x6014A8D RVA=0x13BCC20");
        }
    }

    [Token(Token = "0x20035CC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x40113CA")]
        [FieldOffset(Offset = "0x10")]
        public MongoID id;

        [Token(Token = "0x6014A8E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A8E token=0x6014A8E RVA=0x6C2000");
        }

        [Token(Token = "0x6014A8F")]
        [Address(RVA = "0x13BCCA0", Offset = "0x13BB6A0", VA = "0x1813BCCA0")]
        internal bool _003CInitPresetNodesTree_003Eb__1(KeyValuePair<string, LootPointNode> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A8F token=0x6014A8F RVA=0x13BCCA0");
        }
    }

    [Token(Token = "0x40113B8")]
    private const int DEFAULT_RETRIES_COUNT = 1;

    [Token(Token = "0x40113B9")]
    private const string LOOT_POINT_TEXTURE_NAME = "loot_point_icon";

    [Token(Token = "0x40113BA")]
    private const string LOOT_POINT_TEXTURE_PATH = "";

    [Token(Token = "0x40113BB")]
    [FieldOffset(Offset = "0x10")]
    private bool _initializing;

    [Token(Token = "0x40113BC")]
    [FieldOffset(Offset = "0x18")]
    private EditorItemService _itemService;

    [Token(Token = "0x40113BD")]
    [FieldOffset(Offset = "0x20")]
    private int _retriesCount;

    [Token(Token = "0x40113BE")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private List<LootPointTemplate> LootSets__BackingField;

    [Token(Token = "0x40113BF")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly Dictionary<string, LootPointTemplate> LootSetsPerId__BackingField;

    [Token(Token = "0x40113C0")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Texture LootPointTexture__BackingField;

    [Token(Token = "0x40113C1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool Initialized__BackingField;

    [Token(Token = "0x40113C2")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private List<LootPointNode> ItemTemplatesTree__BackingField;

    [Token(Token = "0x40113C3")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private List<LootPointNode> ItemPresetsTree__BackingField;

    [Token(Token = "0x1700361F")]
    public List<LootPointTemplate> LootSets
    {
        [Token(Token = "0x6014A74")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A74 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LootSets__BackingField;
        }
        [Token(Token = "0x6014A75")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A75 token=0x6014A75 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003620")]
    public Dictionary<string, LootPointTemplate> LootSetsPerId
    {
        [Token(Token = "0x6014A76")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A76 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LootSetsPerId__BackingField;
        }
    }

    [Token(Token = "0x17003621")]
    public Texture LootPointTexture
    {
        [Token(Token = "0x6014A77")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A77 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LootPointTexture__BackingField;
        }
        [Token(Token = "0x6014A78")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A78 token=0x6014A78 RVA=0x72C160"); }
    }

    [Token(Token = "0x17003622")]
    public bool Initialized
    {
        [Token(Token = "0x6014A79")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A79 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Initialized__BackingField;
        }
        [Token(Token = "0x6014A7A")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014A7A nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Initialized__BackingField = value;
        }
    }

    [Token(Token = "0x17003623")]
    public List<LootPointNode> ItemTemplatesTree
    {
        [Token(Token = "0x6014A7B")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A7B nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemTemplatesTree__BackingField;
        }
        [Token(Token = "0x6014A7C")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A7C token=0x6014A7C RVA=0x718790"); }
    }

    [Token(Token = "0x17003624")]
    public List<LootPointNode> ItemPresetsTree
    {
        [Token(Token = "0x6014A7D")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A7D nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemPresetsTree__BackingField;
        }
        [Token(Token = "0x6014A7E")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A7E token=0x6014A7E RVA=0x7226F0"); }
    }

    [Token(Token = "0x6014A7F")]
    [Address(RVA = "0x13BA280", Offset = "0x13B8C80", VA = "0x1813BA280")]
    public LootPointService()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A7F token=0x6014A7F RVA=0x13BA280");
    }

    [Token(Token = "0x6014A80")]
    [Address(RVA = "0x13BA360", Offset = "0x13B8D60", VA = "0x1813BA360")]
    public void Init(bool forceInitialize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A80 token=0x6014A80 RVA=0x13BA360");
    }

    [Token(Token = "0x6014A81")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private static void DisplayProgress(string header, string message, float progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A81 token=0x6014A81 RVA=0x6C2000");
    }

    [Token(Token = "0x6014A82")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private static void ClearProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A82 token=0x6014A82 RVA=0x6C2000");
    }

    [Token(Token = "0x6014A83")]
    [Address(RVA = "0x13BA5E0", Offset = "0x13B8FE0", VA = "0x1813BA5E0")]
    private void LoadLootSets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A83 token=0x6014A83 RVA=0x13BA5E0");
    }

    [Token(Token = "0x6014A84")]
    [Address(RVA = "0x13BAA00", Offset = "0x13B9400", VA = "0x1813BAA00")]
    private void InitItemNodesTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A84 token=0x6014A84 RVA=0x13BAA00");
    }

    [Token(Token = "0x6014A85")]
    [Address(RVA = "0x13BB390", Offset = "0x13B9D90", VA = "0x1813BB390")]
    private void InitPresetNodesTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A85 token=0x6014A85 RVA=0x13BB390");
    }
}
