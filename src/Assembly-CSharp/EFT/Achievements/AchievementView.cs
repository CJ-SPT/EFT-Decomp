// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AchievementsSystem;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Achievements;

[Token(Token = "0x20042C1")]
public sealed class AchievementView : UIElement, IAchievementView, IUIView, IDisposable
{
    [Token(Token = "0x4015892")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _templateBackground;

    [Token(Token = "0x4015893")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _titleText;

    [Token(Token = "0x4015894")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _descriptionText;

    [Token(Token = "0x4015895")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private HoverTrigger _progressBar;

    [Token(Token = "0x4015896")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _progressBarImage;

    [Token(Token = "0x4015897")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _progressText;

    [Token(Token = "0x4015898")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TMP_Text _globalProgressText;

    [Token(Token = "0x4015899")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TMP_Text _unlockDateText;

    [Token(Token = "0x401589A")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Color _defaultUnlockDateTextColor;

    [Token(Token = "0x401589B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Color _legendaryUnlockDateTextColor;

    [Token(Token = "0x401589C")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Color _seasonalUnlockDateTextColor;

    [Token(Token = "0x401589D")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private AchievementIconView _achievementIconView;

    [Token(Token = "0x401589E")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private List<TextMeshProUGUI> _labels;

    [Token(Token = "0x401589F")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Sprite _commonBackground;

    [Token(Token = "0x40158A0")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Sprite _rareBackground;

    [Token(Token = "0x40158A1")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Sprite _legendaryBackground;

    [Token(Token = "0x40158A2")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Sprite _seasonalBackground;

    [Token(Token = "0x40158A3")]
    [FieldOffset(Offset = "0x110")]
    private NotesTaskDescriptionShort _taskDescription;

    [Token(Token = "0x40158A4")]
    [FieldOffset(Offset = "0x118")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x40158A5")]
    [FieldOffset(Offset = "0x120")]
    private IImageLoader _session;

    [Token(Token = "0x40158A6")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private Achievement Achievement__BackingField;

    [Token(Token = "0x17003F44")]
    public Achievement Achievement
    {
        [Token(Token = "0x6019531")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019531 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Achievement__BackingField;
        }
        [Token(Token = "0x6019532")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019532 token=0x6019532 RVA=0x723230"); }
    }

    [Token(Token = "0x6019533")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019533 token=0x6019533 RVA=0x6C2000");
    }

    [Token(Token = "0x6019534")]
    [Address(RVA = "0x1A3EA60", Offset = "0x1A3D460", VA = "0x181A3EA60", Slot = "20")]
    private void EFT_002EAchievements_002EIAchievementView_002EShow(
        Achievement model,
        AchievementsController achievementsController,
        NotesTaskDescriptionShort description,
        IClientSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019534 token=0x6019534 RVA=0x1A3EA60");
    }

    [Token(Token = "0x6019535")]
    [Address(RVA = "0x1A3EDD0", Offset = "0x1A3D7D0", VA = "0x181A3EDD0")]
    private void SetupImages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019535 token=0x6019535 RVA=0x1A3EDD0");
    }

    [Token(Token = "0x6019536")]
    [Address(RVA = "0x1A3EFD0", Offset = "0x1A3D9D0", VA = "0x181A3EFD0")]
    private void SetupProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019536 token=0x6019536 RVA=0x1A3EFD0");
    }

    [Token(Token = "0x6019537")]
    [Address(RVA = "0x1A3F760", Offset = "0x1A3E160", VA = "0x181A3F760")]
    private void SetupText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019537 token=0x6019537 RVA=0x1A3F760");
    }

    [Token(Token = "0x6019538")]
    [Address(RVA = "0x1A3FBD0", Offset = "0x1A3E5D0", VA = "0x181A3FBD0")]
    public void ShowRewardsTooltip(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019538 token=0x6019538 RVA=0x1A3FBD0");
    }

    [Token(Token = "0x6019539")]
    [Address(RVA = "0x1A3FDB0", Offset = "0x1A3E7B0", VA = "0x181A3FDB0")]
    public void HideRewardsTooltip(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019539 token=0x6019539 RVA=0x1A3FDB0");
    }

    [Token(Token = "0x601953A")]
    [Address(RVA = "0x1A3FE20", Offset = "0x1A3E820", VA = "0x181A3FE20")]
    public void ShowConditionsTooltip(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601953A token=0x601953A RVA=0x1A3FE20");
    }

    [Token(Token = "0x601953B")]
    [Address(RVA = "0x151E070", Offset = "0x151CA70", VA = "0x18151E070")]
    public void HideConditionsTooltip(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601953B token=0x601953B RVA=0x151E070");
    }

    [Token(Token = "0x601953C")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public AchievementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601953C token=0x601953C RVA=0xBD6320");
    }
}
