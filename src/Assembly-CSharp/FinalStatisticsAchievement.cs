// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using AchievementsSystem;
using EFT;
using EFT.Achievements;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x2000C8F")]
public class FinalStatisticsAchievement : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4004AFA")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AchievementIconView _achievementIconView;

    [Token(Token = "0x4004AFB")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _templateBackground;

    [Token(Token = "0x4004AFC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4004AFD")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Sprite _commonBackground;

    [Token(Token = "0x4004AFE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _rareBackground;

    [Token(Token = "0x4004AFF")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Sprite _legendaryBackground;

    [Token(Token = "0x4004B00")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Sprite _seasonalBackground;

    [Token(Token = "0x4004B01")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Achievement Achievement__BackingField;

    [Token(Token = "0x4004B02")]
    [FieldOffset(Offset = "0xB0")]
    private IImageLoader _session;

    [Token(Token = "0x4004B03")]
    [FieldOffset(Offset = "0xB8")]
    private FinalAchievementTooltip _finalAchievementTooltip;

    [Token(Token = "0x4004B04")]
    private const float PUSH_DURATION = 0.2f;

    [Token(Token = "0x17000D54")]
    public Achievement Achievement
    {
        [Token(Token = "0x6005782")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005782 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Achievement__BackingField;
        }
        [Token(Token = "0x6005783")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005783 token=0x6005783 RVA=0x722B60"); }
    }

    [Token(Token = "0x6005784")]
    [Address(RVA = "0x1F16540", Offset = "0x1F14F40", VA = "0x181F16540")]
    private void SetupImages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005784 token=0x6005784 RVA=0x1F16540");
    }

    [Token(Token = "0x6005785")]
    [Address(RVA = "0x1F16740", Offset = "0x1F15140", VA = "0x181F16740")]
    public void ShowTooltip(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005785 token=0x6005785 RVA=0x1F16740");
    }

    [Token(Token = "0x6005786")]
    [Address(RVA = "0x1F169C0", Offset = "0x1F153C0", VA = "0x181F169C0")]
    public void HideTooltip(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005786 token=0x6005786 RVA=0x1F169C0");
    }

    [Token(Token = "0x6005787")]
    [Address(RVA = "0x1F16A80", Offset = "0x1F15480", VA = "0x181F16A80")]
    public void Init(Achievement model, IImageLoader session, FinalAchievementTooltip finalAchievementTooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005787 token=0x6005787 RVA=0x1F16A80");
    }

    [Token(Token = "0x6005788")]
    [Address(RVA = "0x1F16BC0", Offset = "0x1F155C0", VA = "0x181F16BC0")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005788 token=0x6005788 RVA=0x1F16BC0");
    }

    [Token(Token = "0x6005789")]
    [Address(RVA = "0x1F16E50", Offset = "0x1F15850", VA = "0x181F16E50", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005789 token=0x6005789 RVA=0x1F16E50");
    }

    [Token(Token = "0x600578A")]
    [Address(RVA = "0x1F16F60", Offset = "0x1F15960", VA = "0x181F16F60", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600578A token=0x600578A RVA=0x1F16F60");
    }

    [Token(Token = "0x600578B")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public FinalStatisticsAchievement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600578B token=0x600578B RVA=0xBD6320");
    }
}
