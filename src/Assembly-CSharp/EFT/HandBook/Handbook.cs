// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.HandBook;

[Token(Token = "0x20031E6")]
public sealed class Handbook : BaseHandbook<HandbookNode>, IBasePriceSource
{
    [Serializable]
    [Token(Token = "0x20031E7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401027B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401027C")]
        [FieldOffset(Offset = "0x8")]
        public static Callback _003C_003E9__71_0;

        [Token(Token = "0x6012EC8")]
        [Address(RVA = "0x11C4EC0", Offset = "0x11C38C0", VA = "0x1811C4EC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC8 token=0x6012EC8 RVA=0x11C4EC0");
        }

        [Token(Token = "0x6012EC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC9 token=0x6012EC9 RVA=0x6C2000");
        }

        [Token(Token = "0x6012ECA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CReadEncyclopedia_003Eb__71_0(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ECA token=0x6012ECA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4010265")]
    public const string HANDBOOK_FILES_FOLDER = "/files/handbook/";

    [Token(Token = "0x4010266")]
    public const string BUILD_CATEGORY_ID = "Builds";

    [Token(Token = "0x4010267")]
    public const string WISHLIST_CATEGORY_ID = "Wishlist";

    [Token(Token = "0x4010268")]
    public const string WEAPON_MODS_CATEGORY_ID = "5b5f71a686f77447ed5636ab";

    [Token(Token = "0x4010269")]
    private const string WEAPON_CATEGORY_ID = "5b5f78dc86f77409407a7f8e";

    [Token(Token = "0x401026A")]
    [FieldOffset(Offset = "0x10")]
    private Profile _profile;

    [Token(Token = "0x401026B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private HandbookNodes StructuredItems__BackingField;

    [Token(Token = "0x401026C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly HandbookNode RootNode__BackingField;

    [Token(Token = "0x401026D")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private HandbookNodes StructuredKnownItems__BackingField;

    [Token(Token = "0x401026E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private HandbookNodes WeaponNodesWithParent__BackingField;

    [Token(Token = "0x401026F")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private HandbookNodes EncyclopediaNodes__BackingField;

    [Token(Token = "0x4010270")]
    [FieldOffset(Offset = "0x40")]
    public readonly HandbookData[] Categories;

    [Token(Token = "0x4010271")]
    [FieldOffset(Offset = "0x48")]
    public readonly HandbookData[] Items;

    [Token(Token = "0x4010272")]
    [FieldOffset(Offset = "0x50")]
    private readonly IEftSession _session;

    [Token(Token = "0x4010273")]
    [FieldOffset(Offset = "0x58")]
    private readonly HandbookData[] _allData;

    [Token(Token = "0x4010274")]
    [FieldOffset(Offset = "0x60")]
    private readonly HashSet<string> _categoryIds;

    [Token(Token = "0x4010275")]
    [FieldOffset(Offset = "0x0")]
    public static readonly HashSet<string> HidedNodes;

    [Token(Token = "0x4010276")]
    [FieldOffset(Offset = "0x68")]
    private int _newNodesCount;

    [Token(Token = "0x4010277")]
    [FieldOffset(Offset = "0x6C")]
    private int _newCompletableCount;

    [Token(Token = "0x4010278")]
    [FieldOffset(Offset = "0x70")]
    private Dictionary<string, HandbookNode> _allNodes;

    [Token(Token = "0x4010279")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnNodesCountChanged;

    [Token(Token = "0x401027A")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action m_OnNewCompletableCountChanged;

    [Token(Token = "0x170030AA")]
    public HandbookNodes StructuredItems
    {
        [Token(Token = "0x6012E9B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012E9B nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StructuredItems__BackingField;
        }
        [Token(Token = "0x6012E9C")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E9C token=0x6012E9C RVA=0x759C30"); }
    }

    [Token(Token = "0x170030AB")]
    protected override HandbookNode RootNode
    {
        [Token(Token = "0x6012E9D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012E9D nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RootNode__BackingField;
        }
    }

    [Token(Token = "0x170030AC")]
    protected override Dictionary<string, HandbookNode> AllNodes
    {
        [Token(Token = "0x6012E9E")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06012E9E nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._allNodes;
        }
    }

    [Token(Token = "0x170030AD")]
    public HandbookNodes StructuredKnownItems
    {
        [Token(Token = "0x6012E9F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012E9F nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StructuredKnownItems__BackingField;
        }
        [Token(Token = "0x6012EA0")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EA0 token=0x6012EA0 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170030AE")]
    public HandbookNodes WeaponNodesWithParent
    {
        [Token(Token = "0x6012EA1")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012EA1 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponNodesWithParent__BackingField;
        }
        [Token(Token = "0x6012EA2")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EA2 token=0x6012EA2 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x170030AF")]
    public HandbookNodes EncyclopediaNodes
    {
        [Token(Token = "0x6012EA3")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012EA3 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EncyclopediaNodes__BackingField;
        }
        [Token(Token = "0x6012EA4")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EA4 token=0x6012EA4 RVA=0x72C160"); }
    }

    [Token(Token = "0x170030B0")]
    private Encyclopedia ProfileEncyclopedia
    {
        [Token(Token = "0x6012EA5")]
        [Address(RVA = "0x11BF360", Offset = "0x11BDD60", VA = "0x1811BF360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EA5 token=0x6012EA5 RVA=0x11BF360"); }
    }

    [Token(Token = "0x170030B1")]
    private List<MongoID> QuestItems
    {
        [Token(Token = "0x6012EA6")]
        [Address(RVA = "0x11BF380", Offset = "0x11BDD80", VA = "0x1811BF380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EA6 token=0x6012EA6 RVA=0x11BF380"); }
    }

    [Token(Token = "0x170030B2")]
    public IReadOnlyDictionary<MongoID, bool> CompletableItems
    {
        [Token(Token = "0x6012EA7")]
        [Address(RVA = "0x11BF3B0", Offset = "0x11BDDB0", VA = "0x1811BF3B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EA7 token=0x6012EA7 RVA=0x11BF3B0"); }
    }

    [Token(Token = "0x170030B3")]
    public int NewNodesCount
    {
        [Token(Token = "0x6012EA8")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        get
        {
            // Reimplemented token=0x06012EA8 nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._newNodesCount;
        }
        [Token(Token = "0x6012EA9")]
        [Address(RVA = "0x11BF3D0", Offset = "0x11BDDD0", VA = "0x1811BF3D0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EA9 token=0x6012EA9 RVA=0x11BF3D0"); }
    }

    [Token(Token = "0x170030B4")]
    public int NewCompletableCount
    {
        [Token(Token = "0x6012EAA")]
        [Address(RVA = "0xCC4400", Offset = "0xCC2E00", VA = "0x180CC4400")]
        get
        {
            // Reimplemented token=0x06012EAA nativeRVA=0xCC4400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._newCompletableCount;
        }
        [Token(Token = "0x6012EAB")]
        [Address(RVA = "0x11BF3F0", Offset = "0x11BDDF0", VA = "0x1811BF3F0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EAB token=0x6012EAB RVA=0x11BF3F0"); }
    }

    [Token(Token = "0x170030B5")]
    [CanBeNull]
    public HandbookNode this[string id]
    {
        [Token(Token = "0x6012EC5")]
        [Address(RVA = "0x11C4B30", Offset = "0x11C3530", VA = "0x1811C4B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC5 token=0x6012EC5 RVA=0x11C4B30"); }
    }

    [Token(Token = "0x140003CB")]
    public event Action OnNodesCountChanged
    {
        [Token(Token = "0x6012EAC")]
        [Address(RVA = "0x11BF410", Offset = "0x11BDE10", VA = "0x1811BF410")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EAC token=0x6012EAC RVA=0x11BF410"); }
        [Token(Token = "0x6012EAD")]
        [Address(RVA = "0x11BF500", Offset = "0x11BDF00", VA = "0x1811BF500")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EAD token=0x6012EAD RVA=0x11BF500"); }
    }

    [Token(Token = "0x140003CC")]
    public event Action OnNewCompletableCountChanged
    {
        [Token(Token = "0x6012EAE")]
        [Address(RVA = "0x11BF5F0", Offset = "0x11BDFF0", VA = "0x1811BF5F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EAE token=0x6012EAE RVA=0x11BF5F0"); }
        [Token(Token = "0x6012EAF")]
        [Address(RVA = "0x11BF6F0", Offset = "0x11BE0F0", VA = "0x1811BF6F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EAF token=0x6012EAF RVA=0x11BF6F0"); }
    }

    [Token(Token = "0x6012E9A")]
    [Address(RVA = "0x11BEDC0", Offset = "0x11BD7C0", VA = "0x1811BEDC0")]
    public Handbook(HandbookData[] categories, HandbookData[] items, IEftSession session, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E9A token=0x6012E9A RVA=0x11BEDC0");
    }

    [Token(Token = "0x6012EB0")]
    [Address(RVA = "0x11BF7F0", Offset = "0x11BE1F0", VA = "0x1811BF7F0")]
    private void Init(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB0 token=0x6012EB0 RVA=0x11BF7F0");
    }

    [Token(Token = "0x6012EB1")]
    [Address(RVA = "0x11BFDE0", Offset = "0x11BE7E0", VA = "0x1811BFDE0")]
    public void UpdateProfile(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB1 token=0x6012EB1 RVA=0x11BFDE0");
    }

    [Token(Token = "0x6012EB2")]
    [Address(RVA = "0x11C0670", Offset = "0x11BF070", VA = "0x1811C0670")]
    private void CompletableItemCompletedHandler(MongoID templateId, bool completed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB2 token=0x6012EB2 RVA=0x11C0670");
    }

    [Token(Token = "0x6012EB3")]
    [Address(RVA = "0x11C07D0", Offset = "0x11BF1D0", VA = "0x1811C07D0")]
    public void ValidateWishlistNodes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB3 token=0x6012EB3 RVA=0x11C07D0");
    }

    [Token(Token = "0x6012EB4")]
    [Address(RVA = "0x11C1290", Offset = "0x11BFC90", VA = "0x1811C1290")]
    private Dictionary<string, HandbookNode> CreateWeaponTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB4 token=0x6012EB4 RVA=0x11C1290");
    }

    [Token(Token = "0x6012EB5")]
    [Address(RVA = "0x11C1720", Offset = "0x11C0120", VA = "0x1811C1720")]
    private Dictionary<string, HandbookNode> CreateWishlistTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB5 token=0x6012EB5 RVA=0x11C1720");
    }

    [Token(Token = "0x6012EB6")]
    [Address(RVA = "0x11C1F80", Offset = "0x11C0980", VA = "0x1811C1F80")]
    private static Dictionary<string, HandbookNode> GetTreeRootNodes(Dictionary<string, HandbookNode> fromNodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB6 token=0x6012EB6 RVA=0x11C1F80");
    }

    [Token(Token = "0x6012EB7")]
    [Address(RVA = "0x11C21D0", Offset = "0x11C0BD0", VA = "0x1811C21D0")]
    public Dictionary<string, HandbookNode> CreateNodesTree(bool onlyKnown = false, bool setChildCount = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB7 token=0x6012EB7 RVA=0x11C21D0");
    }

    [Token(Token = "0x6012EB8")]
    [Address(RVA = "0x11C2260", Offset = "0x11C0C60", VA = "0x1811C2260")]
    private Dictionary<string, HandbookNode> CreateNodeTree(IReadOnlyList<HandbookData> data, bool onlyKnown, bool setChildCount = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB8 token=0x6012EB8 RVA=0x11C2260");
    }

    [Token(Token = "0x6012EB9")]
    [Address(RVA = "0x11C30D0", Offset = "0x11C1AD0", VA = "0x1811C30D0")]
    private void UpdateCompletableCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EB9 token=0x6012EB9 RVA=0x11C30D0");
    }

    [Token(Token = "0x6012EBA")]
    [Address(RVA = "0x11C3310", Offset = "0x11C1D10", VA = "0x1811C3310")]
    private bool IsDataKnown(HandbookData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EBA token=0x6012EBA RVA=0x11C3310");
    }

    [Token(Token = "0x6012EBB")]
    [Address(RVA = "0x11C34C0", Offset = "0x11C1EC0", VA = "0x1811C34C0")]
    public void ExamineItem(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EBB token=0x6012EBB RVA=0x11C34C0");
    }

    [Token(Token = "0x6012EBC")]
    [Address(RVA = "0x11C35B0", Offset = "0x11C1FB0", VA = "0x1811C35B0")]
    private void InsertInParent(HandbookNode node, [CanBeNull] HandbookNode parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EBC token=0x6012EBC RVA=0x11C35B0");
    }

    [Token(Token = "0x6012EBD")]
    [Address(RVA = "0x11C3990", Offset = "0x11C2390", VA = "0x1811C3990")]
    public void Forget(string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EBD token=0x6012EBD RVA=0x11C3990");
    }

    [Token(Token = "0x6012EBE")]
    [Address(RVA = "0x11C3A50", Offset = "0x11C2450", VA = "0x1811C3A50")]
    public void ReadEncyclopedia(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EBE token=0x6012EBE RVA=0x11C3A50");
    }

    [Token(Token = "0x6012EBF")]
    [Address(RVA = "0x11C3B50", Offset = "0x11C2550", VA = "0x1811C3B50")]
    public void ReadWholeEncyclopedia()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EBF token=0x6012EBF RVA=0x11C3B50");
    }

    [Token(Token = "0x6012EC0")]
    [Address(RVA = "0x11C3E50", Offset = "0x11C2850", VA = "0x1811C3E50")]
    private int ReadEncyclopedia(IReadOnlyList<HandbookNode> nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC0 token=0x6012EC0 RVA=0x11C3E50");
    }

    [Token(Token = "0x6012EC1")]
    [Address(RVA = "0x11C4230", Offset = "0x11C2C30", VA = "0x1811C4230")]
    private static void CollectNewItems(HandbookNode node, List<HandbookNode> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC1 token=0x6012EC1 RVA=0x11C4230");
    }

    [Token(Token = "0x6012EC2")]
    [Address(RVA = "0x11C44F0", Offset = "0x11C2EF0", VA = "0x1811C44F0")]
    private bool ContainsCompletedCompletable(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC2 token=0x6012EC2 RVA=0x11C44F0");
    }

    [Token(Token = "0x6012EC3")]
    [Address(RVA = "0x11C4800", Offset = "0x11C3200", VA = "0x1811C4800")]
    private static int GetChildCount(Dictionary<string, HandbookNode> childrenDict)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC3 token=0x6012EC3 RVA=0x11C4800");
    }

    [Token(Token = "0x6012EC4")]
    [Address(RVA = "0x11C4AD0", Offset = "0x11C34D0", VA = "0x1811C4AD0", Slot = "7")]
    public override bool IsCategory(string testId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC4 token=0x6012EC4 RVA=0x11C4AD0");
    }

    [Token(Token = "0x6012EC6")]
    [Address(RVA = "0x11C4B60", Offset = "0x11C3560", VA = "0x1811C4B60", Slot = "9")]
    public double GetBasePrice(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC6 token=0x6012EC6 RVA=0x11C4B60");
    }

    [Token(Token = "0x6012EC7")]
    [Address(RVA = "0x11C4D20", Offset = "0x11C3720", VA = "0x1811C4D20")]
    static Handbook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012EC7 token=0x6012EC7 RVA=0x11C4D20");
    }
}
