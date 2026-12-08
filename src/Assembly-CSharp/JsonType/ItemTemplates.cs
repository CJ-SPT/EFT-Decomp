// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace JsonType;

[Token(Token = "0x2001441")]
public class ItemTemplates : Dictionary<MongoID, ItemTemplate>
{
    [Token(Token = "0x2001442")]
    [CompilerGenerated]
    private sealed class _003CGetAllCompatibleTemplates_003Ed__5
        : IEnumerable<ItemTemplate>,
            IEnumerable,
            IEnumerator<ItemTemplate>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4007B1A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4007B1B")]
        [FieldOffset(Offset = "0x18")]
        private ItemTemplate _003C_003E2__current;

        [Token(Token = "0x4007B1C")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4007B1D")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerable<ItemTemplate> parentTemplates;

        [Token(Token = "0x4007B1E")]
        [FieldOffset(Offset = "0x30")]
        public IEnumerable<ItemTemplate> _003C_003E3__parentTemplates;

        [Token(Token = "0x4007B1F")]
        [FieldOffset(Offset = "0x38")]
        private Dictionary<ItemTemplate, ItemTemplate[]> allChildrenDict;

        [Token(Token = "0x4007B20")]
        [FieldOffset(Offset = "0x40")]
        public Dictionary<ItemTemplate, ItemTemplate[]> _003C_003E3__allChildrenDict;

        [Token(Token = "0x4007B21")]
        [FieldOffset(Offset = "0x48")]
        private Stack<ItemTemplate> _003CtemplatesStack_003E5__2;

        [Token(Token = "0x4007B22")]
        [FieldOffset(Offset = "0x50")]
        private HashSet<ItemTemplate> _003CvisitedTemplates_003E5__3;

        [Token(Token = "0x4007B23")]
        [FieldOffset(Offset = "0x58")]
        private ItemTemplate _003Ccurrent_003E5__4;

        [Token(Token = "0x1700134F")]
        private ItemTemplate System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItemTemplate_003E_002ECurrent
        {
            [Token(Token = "0x6008324")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008324 token=0x6008324 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001350")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008326")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008326 token=0x6008326 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008321")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAllCompatibleTemplates_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008321 token=0x6008321 RVA=0x76B320");
        }

        [Token(Token = "0x6008322")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008322 token=0x6008322 RVA=0x6C2000");
        }

        [Token(Token = "0x6008323")]
        [Address(RVA = "0x235BD20", Offset = "0x235A720", VA = "0x18235BD20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008323 token=0x6008323 RVA=0x235BD20");
        }

        [Token(Token = "0x6008325")]
        [Address(RVA = "0x235C220", Offset = "0x235AC20", VA = "0x18235C220", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008325 token=0x6008325 RVA=0x235C220");
        }

        [Token(Token = "0x6008327")]
        [Address(RVA = "0x235C260", Offset = "0x235AC60", VA = "0x18235C260", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ItemTemplate> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItemTemplate_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008327 token=0x6008327 RVA=0x235C260");
        }

        [Token(Token = "0x6008328")]
        [Address(RVA = "0x235C260", Offset = "0x235AC60", VA = "0x18235C260", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008328 token=0x6008328 RVA=0x235C260");
        }
    }

    [Token(Token = "0x4007B19")]
    [FieldOffset(Offset = "0x50")]
    private Dictionary<string, ResourceTypeInfo> _typesDictionary;

    [Token(Token = "0x6008319")]
    [Address(RVA = "0x235A280", Offset = "0x2358C80", VA = "0x18235A280")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008319 token=0x6008319 RVA=0x235A280");
    }

    [Token(Token = "0x600831A")]
    [Address(RVA = "0x235AC60", Offset = "0x2359660", VA = "0x18235AC60")]
    public static ResourceType GetResourceType(ItemTemplate template, ResourceKey resource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600831A token=0x600831A RVA=0x235AC60");
    }

    [Token(Token = "0x600831B")]
    [Address(RVA = "0x235AEC0", Offset = "0x23598C0", VA = "0x18235AEC0")]
    private bool CheckForFilter(CompoundItemTemplate template, MongoID key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600831B token=0x600831B RVA=0x235AEC0");
    }

    [Token(Token = "0x600831C")]
    [Address(RVA = "0x235B0D0", Offset = "0x2359AD0", VA = "0x18235B0D0")]
    public ResourceTypeInfo GetResourceTypeByBundlePath(string bundlePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600831C token=0x600831C RVA=0x235B0D0");
    }

    [Token(Token = "0x600831D")]
    [Address(RVA = "0x235B200", Offset = "0x2359C00", VA = "0x18235B200")]
    [IteratorStateMachine(typeof(_003CGetAllCompatibleTemplates_003Ed__5))]
    public static IEnumerable<ItemTemplate> GetAllCompatibleTemplates(
        IEnumerable<ItemTemplate> parentTemplates,
        Dictionary<ItemTemplate, ItemTemplate[]> allChildrenDict
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600831D token=0x600831D RVA=0x235B200");
    }

    [Token(Token = "0x600831E")]
    [Address(RVA = "0x235B310", Offset = "0x2359D10", VA = "0x18235B310")]
    private static IEnumerable<ItemTemplate> GetFirstLevelCompatibleTemplates(
        CompoundItemTemplate parentTemplate,
        Dictionary<ItemTemplate, ItemTemplate[]> allChildrenDict
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600831E token=0x600831E RVA=0x235B310");
    }

    [Token(Token = "0x600831F")]
    [Address(RVA = "0x235B740", Offset = "0x235A140", VA = "0x18235B740")]
    private static IEnumerable<ItemTemplate> GetAllChildTemplateIds(
        ItemTemplate template,
        IDictionary<ItemTemplate, ItemTemplate[]> allChildrenDict
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600831F token=0x600831F RVA=0x235B740");
    }

    [Token(Token = "0x6008320")]
    [Address(RVA = "0x235BCE0", Offset = "0x235A6E0", VA = "0x18235BCE0")]
    public ItemTemplates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008320 token=0x6008320 RVA=0x235BCE0");
    }
}
