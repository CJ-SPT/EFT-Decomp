// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B83")]
public sealed class QuestAccessoryTierGroupView : BaseQuestAccessoryGroupView
{
    [Serializable]
    [Token(Token = "0x2003B84")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013330")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013331")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Quest, string> _003C_003E9__16_0;

        [Token(Token = "0x4013332")]
        [FieldOffset(Offset = "0x10")]
        public static Func<QuestListItemView, bool> _003C_003E9__16_1;

        [Token(Token = "0x4013333")]
        [FieldOffset(Offset = "0x18")]
        public static Func<QuestListItemView, string> _003C_003E9__16_2;

        [Token(Token = "0x6016A41")]
        [Address(RVA = "0x169F790", Offset = "0x169E190", VA = "0x18169F790")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A41 token=0x6016A41 RVA=0x169F790");
        }

        [Token(Token = "0x6016A42")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A42 token=0x6016A42 RVA=0x6C2000");
        }

        [Token(Token = "0x6016A43")]
        [Address(RVA = "0x169F830", Offset = "0x169E230", VA = "0x18169F830")]
        internal string _003CSyncQuestsList_003Eb__16_0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A43 token=0x6016A43 RVA=0x169F830");
        }

        [Token(Token = "0x6016A44")]
        [Address(RVA = "0x169F870", Offset = "0x169E270", VA = "0x18169F870")]
        internal bool _003CSyncQuestsList_003Eb__16_1(QuestListItemView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A44 token=0x6016A44 RVA=0x169F870");
        }

        [Token(Token = "0x6016A45")]
        [Address(RVA = "0x169F940", Offset = "0x169E340", VA = "0x18169F940")]
        internal string _003CSyncQuestsList_003Eb__16_2(QuestListItemView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A45 token=0x6016A45 RVA=0x169F940");
        }
    }

    [Token(Token = "0x401332C")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private RectTransform _questsContainer;

    [Token(Token = "0x401332D")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private QuestListItemView _questListItemViewPrefab;

    [Token(Token = "0x401332E")]
    [FieldOffset(Offset = "0xE8")]
    private IReadOnlyList<Quest> _quests;

    [Token(Token = "0x401332F")]
    [FieldOffset(Offset = "0xF0")]
    private readonly List<QuestListItemView> _questViews;

    [Token(Token = "0x170039D3")]
    protected override RectTransform _contentContainer
    {
        [Token(Token = "0x6016A33")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06016A33 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._questsContainer;
        }
    }

    [Token(Token = "0x6016A34")]
    [Address(RVA = "0x169E0B0", Offset = "0x169CAB0", VA = "0x18169E0B0")]
    public void Show(IReadOnlyList<Quest> quests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A34 token=0x6016A34 RVA=0x169E0B0");
    }

    [Token(Token = "0x6016A35")]
    [Address(RVA = "0x169E1B0", Offset = "0x169CBB0", VA = "0x18169E1B0", Slot = "22")]
    protected override void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A35 token=0x6016A35 RVA=0x169E1B0");
    }

    [Token(Token = "0x6016A36")]
    [Address(RVA = "0x169E210", Offset = "0x169CC10", VA = "0x18169E210", Slot = "23")]
    public override void RefreshStatusIcons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A36 token=0x6016A36 RVA=0x169E210");
    }

    [Token(Token = "0x6016A37")]
    [Address(RVA = "0x169E220", Offset = "0x169CC20", VA = "0x18169E220", Slot = "24")]
    protected override void SyncContentContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A37 token=0x6016A37 RVA=0x169E220");
    }

    [Token(Token = "0x6016A38")]
    [Address(RVA = "0x169E290", Offset = "0x169CC90", VA = "0x18169E290", Slot = "25")]
    protected override void ClearContentViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A38 token=0x6016A38 RVA=0x169E290");
    }

    [Token(Token = "0x6016A39")]
    [Address(RVA = "0x169E2E0", Offset = "0x169CCE0", VA = "0x18169E2E0", Slot = "26")]
    protected override void ResetContentState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A39 token=0x6016A39 RVA=0x169E2E0");
    }

    [Token(Token = "0x6016A3A")]
    [Address(RVA = "0x169E3B0", Offset = "0x169CDB0", VA = "0x18169E3B0")]
    private List<Quest> GetVisibleQuests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A3A token=0x6016A3A RVA=0x169E3B0");
    }

    [Token(Token = "0x6016A3B")]
    [Address(RVA = "0x169E4D0", Offset = "0x169CED0", VA = "0x18169E4D0")]
    public bool ContainsQuest(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A3B token=0x6016A3B RVA=0x169E4D0");
    }

    [Token(Token = "0x6016A3C")]
    [Address(RVA = "0x169E5E0", Offset = "0x169CFE0", VA = "0x18169E5E0")]
    public bool TryGetQuestView(string questId, out QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A3C token=0x6016A3C RVA=0x169E5E0");
    }

    [Token(Token = "0x6016A3D")]
    [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
    public IEnumerable<QuestListItemView> GetQuestViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A3D token=0x6016A3D RVA=0x722F30");
    }

    [Token(Token = "0x6016A3E")]
    [Address(RVA = "0x169E820", Offset = "0x169D220", VA = "0x18169E820")]
    private void SyncQuestsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A3E token=0x6016A3E RVA=0x169E820");
    }

    [Token(Token = "0x6016A3F")]
    [Address(RVA = "0x169F570", Offset = "0x169DF70", VA = "0x18169F570")]
    public QuestAccessoryTierGroupView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A3F token=0x6016A3F RVA=0x169F570");
    }

    [Token(Token = "0x6016A40")]
    [Address(RVA = "0x169F6F0", Offset = "0x169E0F0", VA = "0x18169F6F0")]
    [CompilerGenerated]
    private bool _003CGetVisibleQuests_003Eb__12_0(Quest q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A40 token=0x6016A40 RVA=0x169F6F0");
    }
}
