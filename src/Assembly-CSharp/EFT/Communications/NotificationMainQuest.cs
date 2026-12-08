// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI;
using EFT.UI.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Communications;

[Token(Token = "0x20023EB")]
public sealed class NotificationMainQuest : NotificationWithText
{
    [Token(Token = "0x400CC8D")]
    [FieldOffset(Offset = "0x38")]
    public string Title;

    [Token(Token = "0x400CC8E")]
    [FieldOffset(Offset = "0x40")]
    public Sprite Sprite;

    [Token(Token = "0x400CC8F")]
    [FieldOffset(Offset = "0x48")]
    public bool IsChapter;

    [Token(Token = "0x400CC90")]
    [FieldOffset(Offset = "0x4C")]
    public EMainQuestNotificationProgressStatus Status;

    [Token(Token = "0x17002089")]
    public override bool ShowImmediately
    {
        [Token(Token = "0x600E36F")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600E36F nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700208A")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E370")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E370 token=0x600E370 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x600E371")]
    [Address(RVA = "0xC9D9E0", Offset = "0xC9C3E0", VA = "0x180C9D9E0")]
    public NotificationMainQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E371 token=0x600E371 RVA=0xC9D9E0");
    }

    [Token(Token = "0x600E372")]
    [Address(RVA = "0xC9DA00", Offset = "0xC9C400", VA = "0x180C9DA00", Slot = "11")]
    public override BaseNotificationView CreateView(INotificationViewFactory viewFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E372 token=0x600E372 RVA=0xC9DA00");
    }
}
