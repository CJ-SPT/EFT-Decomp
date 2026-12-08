// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Communications;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039CF")]
public class NoteCollectedNotificationView : BaseNotificationView, INotificationView<NotificationNoteCollected>
{
    [Token(Token = "0x4012A48")]
    private const string TITLE_LOCALE_KEY = "tapes/noteFoundNotify{0]";

    [Token(Token = "0x4012A49")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TMP_Text _title;

    [Token(Token = "0x17003932")]
    public override bool ReturnToPool
    {
        [Token(Token = "0x60161D3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x060161D3 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60161D4")]
    [Address(RVA = "0x15E48E0", Offset = "0x15E32E0", VA = "0x1815E48E0", Slot = "22")]
    public void Init(NotificationNoteCollected notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161D4 token=0x60161D4 RVA=0x15E48E0");
    }

    [Token(Token = "0x60161D5")]
    [Address(RVA = "0x15E4A50", Offset = "0x15E3450", VA = "0x1815E4A50")]
    public NoteCollectedNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161D5 token=0x60161D5 RVA=0x15E4A50");
    }
}
