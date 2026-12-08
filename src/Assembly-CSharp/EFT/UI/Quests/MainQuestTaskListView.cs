// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DE5")]
public sealed class MainQuestTaskListView : UIElement
{
    [Token(Token = "0x2003DE6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4013FBC")]
        [FieldOffset(Offset = "0x10")]
        public IBindableList<MongoID> readQuestData;

        [Token(Token = "0x4013FBD")]
        [FieldOffset(Offset = "0x18")]
        public MainQuestTaskListView _003C_003E4__this;

        [Token(Token = "0x6017849")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017849 token=0x6017849 RVA=0x6C2000");
        }

        [Token(Token = "0x601784A")]
        [Address(RVA = "0x17D5660", Offset = "0x17D4060", VA = "0x1817D5660")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601784A token=0x601784A RVA=0x17D5660");
        }
    }

    [Token(Token = "0x4013FB3")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _conditionsContainer;

    [Token(Token = "0x4013FB4")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MainQuestTaskView _conditionsViewTemplate;

    [Token(Token = "0x4013FB5")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _unreadWarning;

    [Token(Token = "0x4013FB6")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private HoverReadTrigger _hoverReadTrigger;

    [Token(Token = "0x4013FB7")]
    [FieldOffset(Offset = "0x90")]
    private readonly BindableEvent _onReadAll;

    [Token(Token = "0x4013FB8")]
    [FieldOffset(Offset = "0x98")]
    private IChaptersViewController _viewController;

    [Token(Token = "0x4013FB9")]
    [FieldOffset(Offset = "0xA0")]
    private readonly List<Condition> _conditions;

    [Token(Token = "0x4013FBA")]
    [FieldOffset(Offset = "0xA8")]
    private readonly HashSet<MongoID> _conditionIds;

    [Token(Token = "0x4013FBB")]
    [FieldOffset(Offset = "0xB0")]
    private UiElementPool<MainQuestTaskView> _pool;

    [Token(Token = "0x17003B7E")]
    public IBindableEvent OnReadAll
    {
        [Token(Token = "0x6017842")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017842 token=0x6017842 RVA=0x702D30"); }
    }

    [Token(Token = "0x6017843")]
    [Address(RVA = "0x17D4450", Offset = "0x17D2E50", VA = "0x1817D4450")]
    public void Show(
        IEnumerable<(MainQuest Quest, Condition Condition)> conditions,
        IChaptersViewController viewController,
        bool expanded,
        out bool hasHiddenConditions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017843 token=0x6017843 RVA=0x17D4450");
    }

    [Token(Token = "0x6017844")]
    [Address(RVA = "0x17D50B0", Offset = "0x17D3AB0", VA = "0x1817D50B0")]
    private void ReadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017844 token=0x6017844 RVA=0x17D50B0");
    }

    [Token(Token = "0x6017845")]
    [Address(RVA = "0x17D50F0", Offset = "0x17D3AF0", VA = "0x1817D50F0")]
    private void UpdateReadStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017845 token=0x6017845 RVA=0x17D50F0");
    }

    [Token(Token = "0x6017846")]
    [Address(RVA = "0x17D5310", Offset = "0x17D3D10", VA = "0x1817D5310")]
    private void ReadDataChangeHandler(MongoID dataId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017846 token=0x6017846 RVA=0x17D5310");
    }

    [Token(Token = "0x6017847")]
    [Address(RVA = "0x17D5390", Offset = "0x17D3D90", VA = "0x1817D5390")]
    private static bool IsPrimary(IChaptersViewController viewController, MainQuest quest, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017847 token=0x6017847 RVA=0x17D5390");
    }

    [Token(Token = "0x6017848")]
    [Address(RVA = "0x17D5480", Offset = "0x17D3E80", VA = "0x1817D5480")]
    public MainQuestTaskListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017848 token=0x6017848 RVA=0x17D5480");
    }
}
