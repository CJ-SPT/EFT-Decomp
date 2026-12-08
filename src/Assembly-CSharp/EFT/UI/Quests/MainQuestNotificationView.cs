// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Communications;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DE3")]
public sealed class MainQuestNotificationView : BaseNotificationView, INotificationView<NotificationMainQuest>
{
    [Token(Token = "0x4013F95")]
    [FieldOffset(Offset = "0xE8")]
    [Space]
    [SerializeField]
    private CustomTextMeshProUGUI _title;

    [Token(Token = "0x4013F96")]
    [FieldOffset(Offset = "0xF0")]
    [Space]
    [SerializeField]
    private Image _checkmarkIcon;

    [Token(Token = "0x4013F97")]
    [FieldOffset(Offset = "0xF8")]
    [Space]
    [SerializeField]
    private Sprite _chapterBackgroundSprite;

    [Token(Token = "0x4013F98")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Sprite _subtaskBackgroundSprite;

    [Token(Token = "0x4013F99")]
    [FieldOffset(Offset = "0x108")]
    [Space]
    [SerializeField]
    private Sprite _checkmarkStartedSprite;

    [Token(Token = "0x4013F9A")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Sprite _checkmarkSuccessSprite;

    [Token(Token = "0x4013F9B")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Sprite _checkmarkFailSprite;

    [Token(Token = "0x17003B74")]
    public override bool ReturnToPool
    {
        [Token(Token = "0x6017824")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x06017824 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6017825")]
    [Address(RVA = "0x17D1AC0", Offset = "0x17D04C0", VA = "0x1817D1AC0", Slot = "22")]
    public void Init(NotificationMainQuest notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017825 token=0x6017825 RVA=0x17D1AC0");
    }

    [Token(Token = "0x6017826")]
    [Address(RVA = "0x17D1CD0", Offset = "0x17D06D0", VA = "0x1817D1CD0")]
    public MainQuestNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017826 token=0x6017826 RVA=0x17D1CD0");
    }
}
