// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.Binding;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DE9")]
public sealed class MainQuestUnreadWarning : UIElement
{
    [Token(Token = "0x2003DEA")]
    [Flags]
    public enum EUnreadWarningType
    {
        [Token(Token = "0x4013FED")]
        Conditions = 1,

        [Token(Token = "0x4013FEE")]
        Notes = 2,

        [Token(Token = "0x4013FEF")]
        NoteLinks = 4,

        [Token(Token = "0x4013FF0")]
        History = Notes | NoteLinks,

        [Token(Token = "0x4013FF1")]
        All = History | Conditions,
    }

    [Token(Token = "0x2003DEB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4013FF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestController questController;

        [Token(Token = "0x4013FF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainQuestUnreadWarning _003C_003E4__this;

        [Token(Token = "0x601786A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601786A token=0x601786A RVA=0x6C2000");
        }

        [Token(Token = "0x601786B")]
        [Address(RVA = "0x17DA4E0", Offset = "0x17D8EE0", VA = "0x1817DA4E0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601786B token=0x601786B RVA=0x17DA4E0");
        }

        [Token(Token = "0x601786C")]
        [Address(RVA = "0x17DA5E0", Offset = "0x17D8FE0", VA = "0x1817DA5E0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601786C token=0x601786C RVA=0x17DA5E0");
        }

        [Token(Token = "0x601786D")]
        [Address(RVA = "0x17DA6F0", Offset = "0x17D90F0", VA = "0x1817DA6F0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601786D token=0x601786D RVA=0x17DA6F0");
        }
    }

    [Token(Token = "0x2003DEC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x4013FF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MainQuest mainQuest;

        [Token(Token = "0x4013FF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainQuestUnreadWarning _003C_003E4__this;

        [Token(Token = "0x601786E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601786E token=0x601786E RVA=0x6C2000");
        }

        [Token(Token = "0x601786F")]
        [Address(RVA = "0x17DA980", Offset = "0x17D9380", VA = "0x1817DA980")]
        internal void _003CAddQuestHandlers_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601786F token=0x601786F RVA=0x17DA980");
        }

        [Token(Token = "0x6017870")]
        [Address(RVA = "0x17DAA30", Offset = "0x17D9430", VA = "0x1817DAA30")]
        internal void _003CAddQuestHandlers_003Eg__ConditionChangeHandler_007C1(Quest _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017870 token=0x6017870 RVA=0x17DAA30");
        }
    }

    [Token(Token = "0x4013FD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private List<GameObject> _hidableObjects;

    [Token(Token = "0x4013FD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _counterField;

    [Token(Token = "0x4013FDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly HashSet<MainQuest> _quests;

    [Token(Token = "0x4013FDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly HashSet<MongoID> _noteIds;

    [Token(Token = "0x4013FDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly HashSet<MongoID> _readIds;

    [Token(Token = "0x4013FDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly List<QuestNote> _trackedNotes;

    [Token(Token = "0x4013FDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private bool _trackConditions;

    [Token(Token = "0x4013FDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA1")]
    private bool _trackNotes;

    [Token(Token = "0x4013FE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA2")]
    private bool _trackLinks;

    [Token(Token = "0x4013FE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private QuestNotesData _notes;

    [Token(Token = "0x4013FE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private IBindableList<MongoID> _readData;

    [Token(Token = "0x4013FE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private string _format;

    [Token(Token = "0x4013FE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private bool _trackDependencies;

    [Token(Token = "0x4013FE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CanBeNull]
    private QuestChapter _chapter;

    [Token(Token = "0x4013FE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CanBeNull]
    private IReadOnlyList<MongoID> _chapterQuestIds;

    [Token(Token = "0x4013FE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private int _lastUnreadCounter;

    [Token(Token = "0x4013FE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    private bool? _lastActiveState;

    [Token(Token = "0x4013FE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDE")]
    private bool _suppressUpdate;

    [Token(Token = "0x4013FEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDF")]
    private bool _updateRequested;

    [Token(Token = "0x4013FEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private int _updateRequestedFrame;

    [Token(Token = "0x601785A")]
    [Address(RVA = "0x17D72F0", Offset = "0x17D5CF0", VA = "0x1817D72F0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601785A token=0x601785A RVA=0x17D72F0");
    }

    [Token(Token = "0x601785B")]
    [Address(RVA = "0x17D7370", Offset = "0x17D5D70", VA = "0x1817D7370")]
    public void Show(QuestController questController, EUnreadWarningType type, [Optional] QuestChapter chapter, string format = "0")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601785B token=0x601785B RVA=0x17D7370");
    }

    [Token(Token = "0x601785C")]
    [Address(RVA = "0x17D8900", Offset = "0x17D7300", VA = "0x1817D8900")]
    private void RequestUpdateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601785C token=0x601785C RVA=0x17D8900");
    }

    [Token(Token = "0x601785D")]
    [Address(RVA = "0x17D8970", Offset = "0x17D7370", VA = "0x1817D8970")]
    private void UpdateStateImmediate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601785D token=0x601785D RVA=0x17D8970");
    }

    [Token(Token = "0x601785E")]
    [Address(RVA = "0x17D9320", Offset = "0x17D7D20", VA = "0x1817D9320")]
    private void ReadDataItemAddedHandler(MongoID dataId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601785E token=0x601785E RVA=0x17D9320");
    }

    [Token(Token = "0x601785F")]
    [Address(RVA = "0x17D93B0", Offset = "0x17D7DB0", VA = "0x1817D93B0")]
    private void ReadDataItemRemovedHandler(MongoID dataId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601785F token=0x601785F RVA=0x17D93B0");
    }

    [Token(Token = "0x6017860")]
    [Address(RVA = "0x17D9430", Offset = "0x17D7E30", VA = "0x1817D9430")]
    private void ReadDataItemsAddedHandler(IEnumerable<MongoID> dataIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017860 token=0x6017860 RVA=0x17D9430");
    }

    [Token(Token = "0x6017861")]
    [Address(RVA = "0x17D96D0", Offset = "0x17D80D0", VA = "0x1817D96D0")]
    private void ReadDataItemsRemovedHandler(IEnumerable<MongoID> dataIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017861 token=0x6017861 RVA=0x17D96D0");
    }

    [Token(Token = "0x6017862")]
    [Address(RVA = "0x17D9960", Offset = "0x17D8360", VA = "0x1817D9960")]
    private void ReadDataAllItemsRemovedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017862 token=0x6017862 RVA=0x17D9960");
    }

    [Token(Token = "0x6017863")]
    [Address(RVA = "0x17D9A00", Offset = "0x17D8400", VA = "0x1817D9A00")]
    private void NoteAddHandler(QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017863 token=0x6017863 RVA=0x17D9A00");
    }

    [Token(Token = "0x6017864")]
    [Address(RVA = "0x17D9A30", Offset = "0x17D8430", VA = "0x1817D9A30")]
    private void NoteReadHandler(QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017864 token=0x6017864 RVA=0x17D9A30");
    }

    [Token(Token = "0x6017865")]
    [Address(RVA = "0x17D9A40", Offset = "0x17D8440", VA = "0x1817D9A40")]
    private bool TrackNote(QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017865 token=0x6017865 RVA=0x17D9A40");
    }

    [Token(Token = "0x6017866")]
    [Address(RVA = "0x17D9C90", Offset = "0x17D8690", VA = "0x1817D9C90")]
    private void AddQuestHandlers(IConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017866 token=0x6017866 RVA=0x17D9C90");
    }

    [Token(Token = "0x6017867")]
    [Address(RVA = "0x17DA020", Offset = "0x17D8A20", VA = "0x1817DA020")]
    private void SetVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017867 token=0x6017867 RVA=0x17DA020");
    }

    [Token(Token = "0x6017868")]
    [Address(RVA = "0x17DA210", Offset = "0x17D8C10", VA = "0x1817DA210", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017868 token=0x6017868 RVA=0x17DA210");
    }

    [Token(Token = "0x6017869")]
    [Address(RVA = "0x17DA250", Offset = "0x17D8C50", VA = "0x1817DA250")]
    public MainQuestUnreadWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017869 token=0x6017869 RVA=0x17DA250");
    }
}
