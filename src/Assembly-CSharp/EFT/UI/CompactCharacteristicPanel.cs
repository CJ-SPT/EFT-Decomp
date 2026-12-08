// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003893")]
public class CompactCharacteristicPanel : UIElement
{
    [Token(Token = "0x4012380")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    protected Image Background;

    [Token(Token = "0x4012381")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected Image Icon;

    [Token(Token = "0x4012382")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    protected TextMeshProUGUI NameText;

    [Token(Token = "0x4012383")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    protected TextMeshProUGUI ValueText;

    [Token(Token = "0x4012384")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    protected Color _increasingColor;

    [Token(Token = "0x4012385")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    protected Color _decreasingColor;

    [Token(Token = "0x4012386")]
    [FieldOffset(Offset = "0xB0")]
    protected SimpleTooltip Tooltip;

    [Token(Token = "0x4012387")]
    [FieldOffset(Offset = "0xB8")]
    protected ItemAttribute ItemAttribute;

    [Token(Token = "0x4012388")]
    [FieldOffset(Offset = "0xC0")]
    protected ItemAttribute CompareItemAttribute;

    [Token(Token = "0x4012389")]
    [FieldOffset(Offset = "0xC8")]
    protected int PeakDurability;

    [Token(Token = "0x401238A")]
    [FieldOffset(Offset = "0xCC")]
    protected bool Examined;

    [Token(Token = "0x401238B")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private float TextWidth__BackingField;

    [Token(Token = "0x401238C")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private EventHandler m_OnTextWidthCalculated;

    [Token(Token = "0x401238D")]
    [FieldOffset(Offset = "0xE0")]
    private string _dataForTooltip;

    [Token(Token = "0x401238E")]
    [FieldOffset(Offset = "0xE8")]
    private UIParent _compareAttributeSubscription;

    [Token(Token = "0x1700383B")]
    public float TextWidth
    {
        [Token(Token = "0x6015A88")]
        [Address(RVA = "0x1526BE0", Offset = "0x15255E0", VA = "0x181526BE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015A88 nativeRVA=0x1526BE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TextWidth__BackingField;
        }
        [Token(Token = "0x6015A89")]
        [Address(RVA = "0x1526BF0", Offset = "0x15255F0", VA = "0x181526BF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06015A89 nativeRVA=0x1526BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TextWidth__BackingField = value;
        }
    }

    [Token(Token = "0x14000453")]
    public event EventHandler OnTextWidthCalculated
    {
        [Token(Token = "0x6015A8A")]
        [Address(RVA = "0x1526C00", Offset = "0x1525600", VA = "0x181526C00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A8A token=0x6015A8A RVA=0x1526C00"); }
        [Token(Token = "0x6015A8B")]
        [Address(RVA = "0x1526D00", Offset = "0x1525700", VA = "0x181526D00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A8B token=0x6015A8B RVA=0x1526D00"); }
    }

    [Token(Token = "0x6015A8C")]
    [Address(RVA = "0x1526E00", Offset = "0x1525800", VA = "0x181526E00", Slot = "19")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A8C token=0x6015A8C RVA=0x1526E00");
    }

    [Token(Token = "0x6015A8D")]
    [Address(RVA = "0x1526F20", Offset = "0x1525920", VA = "0x181526F20", Slot = "20")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A8D token=0x6015A8D RVA=0x1526F20");
    }

    [Token(Token = "0x6015A8E")]
    [Address(RVA = "0x1527030", Offset = "0x1525A30", VA = "0x181527030")]
    public void Show(ItemAttribute itemAttribute, SimpleTooltip tooltip, bool examined = true, int peakDurability = 100)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A8E token=0x6015A8E RVA=0x1527030");
    }

    [Token(Token = "0x6015A8F")]
    [Address(RVA = "0x15277F0", Offset = "0x15261F0", VA = "0x1815277F0", Slot = "21")]
    public virtual void CompareWith(ItemAttribute attribute)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A8F token=0x6015A8F RVA=0x15277F0");
    }

    [Token(Token = "0x6015A90")]
    [Address(RVA = "0x15279F0", Offset = "0x15263F0", VA = "0x1815279F0", Slot = "22")]
    public virtual void SetValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A90 token=0x6015A90 RVA=0x15279F0");
    }

    [Token(Token = "0x6015A91")]
    [Address(RVA = "0x1528080", Offset = "0x1526A80", VA = "0x181528080")]
    private void CalculateTextWidth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A91 token=0x6015A91 RVA=0x1528080");
    }

    [Token(Token = "0x6015A92")]
    [Address(RVA = "0x1528340", Offset = "0x1526D40", VA = "0x181528340")]
    public CompactCharacteristicPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A92 token=0x6015A92 RVA=0x1528340");
    }

    [Token(Token = "0x6015A93")]
    [Address(RVA = "0x1528470", Offset = "0x1526E70", VA = "0x181528470")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__20_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A93 token=0x6015A93 RVA=0x1528470");
    }

    [Token(Token = "0x6015A94")]
    [Address(RVA = "0x15284E0", Offset = "0x1526EE0", VA = "0x1815284E0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__20_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A94 token=0x6015A94 RVA=0x15284E0");
    }

    [Token(Token = "0x6015A95")]
    [Address(RVA = "0x15285F0", Offset = "0x1526FF0", VA = "0x1815285F0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A95 token=0x6015A95 RVA=0x15285F0");
    }

    [Token(Token = "0x6015A96")]
    [Address(RVA = "0x1528690", Offset = "0x1527090", VA = "0x181528690")]
    [CompilerGenerated]
    private void _003CCompareWith_003Eb__23_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A96 token=0x6015A96 RVA=0x1528690");
    }
}
