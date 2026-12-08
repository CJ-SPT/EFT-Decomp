// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Communications;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DED")]
public sealed class QuestRewardNotificationView : BaseNotificationView, INotificationView<NotificationQuestReward>
{
    [Token(Token = "0x4013FF6")]
    [FieldOffset(Offset = "0xE8")]
    [Space]
    [SerializeField]
    private CustomTextMeshProUGUI _title;

    [Token(Token = "0x17003B80")]
    public override bool ReturnToPool
    {
        [Token(Token = "0x6017871")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x06017871 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6017872")]
    [Address(RVA = "0x17DAA50", Offset = "0x17D9450", VA = "0x1817DAA50", Slot = "22")]
    public void Init(NotificationQuestReward notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017872 token=0x6017872 RVA=0x17DAA50");
    }

    [Token(Token = "0x6017873")]
    [Address(RVA = "0x15E45E0", Offset = "0x15E2FE0", VA = "0x1815E45E0", Slot = "21")]
    protected override float GetHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017873 token=0x6017873 RVA=0x15E45E0");
    }

    [Token(Token = "0x6017874")]
    [Address(RVA = "0x17DABB0", Offset = "0x17D95B0", VA = "0x1817DABB0")]
    public QuestRewardNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017874 token=0x6017874 RVA=0x17DABB0");
    }
}
