// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using EFT.Trading;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003BA1")]
public sealed class QuestsListViewTestDataProvider : MonoBehaviour
{
    [Token(Token = "0x401340B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_TestDataStateChanged;

    [Token(Token = "0x170039E8")]
    public bool UseTestData
    {
        [Token(Token = "0x6016B27")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get
        {
            // Reimplemented token=0x06016B27 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170039E9")]
    public bool ExpandTieredGroups
    {
        [Token(Token = "0x6016B28")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get
        {
            // Reimplemented token=0x06016B28 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1400048B")]
    public event Action TestDataStateChanged
    {
        [Token(Token = "0x6016B2C")]
        [Address(RVA = "0x16B4970", Offset = "0x16B3370", VA = "0x1816B4970")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B2C token=0x6016B2C RVA=0x16B4970"); }
        [Token(Token = "0x6016B2D")]
        [Address(RVA = "0x16B4A60", Offset = "0x16B3460", VA = "0x1816B4A60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B2D token=0x6016B2D RVA=0x16B4A60"); }
    }

    [Token(Token = "0x6016B29")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void TryBegin(QuestController questController, Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B29 token=0x6016B29 RVA=0x6C2000");
    }

    [Token(Token = "0x6016B2A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void TryEnd(QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B2A token=0x6016B2A RVA=0x6C2000");
    }

    [Token(Token = "0x6016B2B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ResetTestData(QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B2B token=0x6016B2B RVA=0x6C2000");
    }

    [Token(Token = "0x6016B2E")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    public bool TryHandleQuestSelected(
        QuestListItemView view,
        QuestListItemView selectedView,
        QuestView questView,
        Action<QuestListItemView> applySelection,
        IEftSession backendSession
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B2E token=0x6016B2E RVA=0x6C3680");
    }

    [Token(Token = "0x6016B2F")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public QuestsListViewTestDataProvider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B2F token=0x6016B2F RVA=0x6C3700");
    }
}
