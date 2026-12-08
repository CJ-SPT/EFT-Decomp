// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.HandBook;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200404D")]
public class NodeBaseView : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
    [Token(Token = "0x4014DF5")]
    private const float DOUBLE_CLICK_DELAY = 0.3f;

    [Token(Token = "0x4014DF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    protected TextMeshProUGUI CategoryElementName;

    [Token(Token = "0x4014DF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected TextMeshProUGUI CategoryChildCount;

    [Token(Token = "0x4014DF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private bool _canBeSelected;

    [Token(Token = "0x4014DF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _newNodeObject;

    [Token(Token = "0x4014DFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _newCompletableObject;

    [Token(Token = "0x4014DFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4014DFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private HorizontalLayoutGroup _layoutGroup;

    [Token(Token = "0x4014DFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private int _layoutLeftPadding;

    [Token(Token = "0x4014DFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4014DFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _iconBack;

    [Token(Token = "0x4014E00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _iconPanel;

    [Token(Token = "0x4014E01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4014E02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Color _selectedBackgroundColor;

    [Token(Token = "0x4014E03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Color32 _defaultTextColor;

    [Token(Token = "0x4014E04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    [SerializeField]
    private Color32 _defaultChildCountColor;

    [Token(Token = "0x4014E05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color32 _hoverTextColor;

    [Token(Token = "0x4014E06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    [SerializeField]
    private Color32 _iconSelectedColor;

    [Token(Token = "0x4014E07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private RagfairUnlockLevelView _unlockByLevel;

    [Token(Token = "0x4014E08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public HandbookNode Node;

    [Token(Token = "0x4014E09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    protected EViewListType ViewListType;

    [Token(Token = "0x4014E0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    protected EWindowType WindowType;

    [Token(Token = "0x4014E0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private HoverTrigger _trigger;

    [Token(Token = "0x4014E0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private bool _iconLoaded;

    [Token(Token = "0x4014E0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x111")]
    private bool _canBeExpanded;

    [Token(Token = "0x4014E0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x114")]
    private int _displayedChildrenCount;

    [Token(Token = "0x4014E0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private float _lastClickTime;

    [Token(Token = "0x4014E10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private RagFair Ragfair__BackingField;

    [Token(Token = "0x4014E11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private Dictionary<string, NodeBaseView> ViewNodes__BackingField;

    [Token(Token = "0x4014E12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private Action<NodeBaseView, string> OnCategorySelected__BackingField;

    [Token(Token = "0x4014E13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private Action<NodeBaseView, string> OnCategoryConfirmed__BackingField;

    [Token(Token = "0x4014E14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private string ForbiddenItemId__BackingField;

    [Token(Token = "0x4014E15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private NodeBaseView CategoryView__BackingField;

    [Token(Token = "0x4014E16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private NodeBaseView SubcategoryView__BackingField;

    [Token(Token = "0x4014E17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private bool Selected__BackingField;

    [Token(Token = "0x17003D3F")]
    protected bool CanBeSelected
    {
        [Token(Token = "0x6018831")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        get
        {
            // Reimplemented token=0x06018831 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canBeSelected;
        }
    }

    [Token(Token = "0x17003D40")]
    protected bool CanBeExpanded
    {
        [Token(Token = "0x6018832")]
        [Address(RVA = "0x193FEE0", Offset = "0x193E8E0", VA = "0x18193FEE0")]
        get
        {
            // Reimplemented token=0x06018832 nativeRVA=0x193FEE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canBeExpanded;
        }
    }

    [Token(Token = "0x17003D41")]
    private Color BackgroundColor
    {
        [Token(Token = "0x6018833")]
        [Address(RVA = "0x193FEF0", Offset = "0x193E8F0", VA = "0x18193FEF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018833 token=0x6018833 RVA=0x193FEF0"); }
    }

    [Token(Token = "0x17003D42")]
    protected virtual Color HoverBackgroundColor
    {
        [Token(Token = "0x6018834")]
        [Address(RVA = "0x193FFF0", Offset = "0x193E9F0", VA = "0x18193FFF0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018834 token=0x6018834 RVA=0x193FFF0"); }
    }

    [Token(Token = "0x17003D43")]
    protected virtual Color DefaultBackgroundColor
    {
        [Token(Token = "0x6018835")]
        [Address(RVA = "0x1940040", Offset = "0x193EA40", VA = "0x181940040", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018835 token=0x6018835 RVA=0x1940040"); }
    }

    [Token(Token = "0x17003D44")]
    protected RagFair Ragfair
    {
        [Token(Token = "0x6018836")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018836 nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Ragfair__BackingField;
        }
        [Token(Token = "0x6018837")]
        [Address(RVA = "0x7231C0", Offset = "0x721BC0", VA = "0x1807231C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018837 token=0x6018837 RVA=0x7231C0"); }
    }

    [Token(Token = "0x17003D45")]
    protected Dictionary<string, NodeBaseView> ViewNodes
    {
        [Token(Token = "0x6018838")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018838 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ViewNodes__BackingField;
        }
        [Token(Token = "0x6018839")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018839 token=0x6018839 RVA=0x723230"); }
    }

    [Token(Token = "0x17003D46")]
    protected Action<NodeBaseView, string> OnCategorySelected
    {
        [Token(Token = "0x601883A")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601883A nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnCategorySelected__BackingField;
        }
        [Token(Token = "0x601883B")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601883B token=0x601883B RVA=0x7232A0"); }
    }

    [Token(Token = "0x17003D47")]
    protected Action<NodeBaseView, string> OnCategoryConfirmed
    {
        [Token(Token = "0x601883C")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601883C nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnCategoryConfirmed__BackingField;
        }
        [Token(Token = "0x601883D")]
        [Address(RVA = "0x723310", Offset = "0x721D10", VA = "0x180723310")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601883D token=0x601883D RVA=0x723310"); }
    }

    [Token(Token = "0x17003D48")]
    protected string ForbiddenItemId
    {
        [Token(Token = "0x601883E")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601883E nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ForbiddenItemId__BackingField;
        }
        [Token(Token = "0x601883F")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601883F token=0x601883F RVA=0x809550"); }
    }

    [Token(Token = "0x17003D49")]
    protected bool IsForbidden
    {
        [Token(Token = "0x6018840")]
        [Address(RVA = "0x19400D0", Offset = "0x193EAD0", VA = "0x1819400D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018840 token=0x6018840 RVA=0x19400D0"); }
    }

    [Token(Token = "0x17003D4A")]
    protected NodeBaseView CategoryView
    {
        [Token(Token = "0x6018841")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018841 nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CategoryView__BackingField;
        }
        [Token(Token = "0x6018842")]
        [Address(RVA = "0x8095C0", Offset = "0x807FC0", VA = "0x1808095C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018842 token=0x6018842 RVA=0x8095C0"); }
    }

    [Token(Token = "0x17003D4B")]
    protected NodeBaseView SubcategoryView
    {
        [Token(Token = "0x6018843")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018843 nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SubcategoryView__BackingField;
        }
        [Token(Token = "0x6018844")]
        [Address(RVA = "0x809630", Offset = "0x808030", VA = "0x180809630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018844 token=0x6018844 RVA=0x809630"); }
    }

    [Token(Token = "0x17003D4C")]
    private bool Selected
    {
        [Token(Token = "0x6018845")]
        [Address(RVA = "0xD4A270", Offset = "0xD48C70", VA = "0x180D4A270")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018845 nativeRVA=0xD4A270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Selected__BackingField;
        }
        [Token(Token = "0x6018846")]
        [Address(RVA = "0x13A1160", Offset = "0x139FB60", VA = "0x1813A1160")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018846 nativeRVA=0x13A1160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Selected__BackingField = value;
        }
    }

    [Token(Token = "0x6018847")]
    [Address(RVA = "0x19402C0", Offset = "0x193ECC0", VA = "0x1819402C0", Slot = "24")]
    public virtual void Show(
        [CanBeNull] RagFair ragfair,
        NodeBaseView categoryView,
        NodeBaseView subcategoryView,
        HandbookNode node,
        EViewListType viewListType,
        EWindowType windowType,
        Dictionary<string, NodeBaseView> viewNodes,
        string forbiddenItem,
        Action<NodeBaseView, string> onCategorySelected,
        [Optional] Action<NodeBaseView, string> onCategoryConfirmed
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018847 token=0x6018847 RVA=0x19402C0");
    }

    [Token(Token = "0x6018848")]
    [Address(RVA = "0x1941630", Offset = "0x1940030", VA = "0x181941630", Slot = "25")]
    public virtual void PointerEnterHandler([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018848 token=0x6018848 RVA=0x1941630");
    }

    [Token(Token = "0x6018849")]
    [Address(RVA = "0x19416A0", Offset = "0x19400A0", VA = "0x1819416A0", Slot = "26")]
    public virtual void PointerExitHandler([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018849 token=0x6018849 RVA=0x19416A0");
    }

    [Token(Token = "0x601884A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void OnPointerUp([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601884A token=0x601884A RVA=0x6C2000");
    }

    [Token(Token = "0x601884B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public void OnPointerDown([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601884B token=0x601884B RVA=0x6C2000");
    }

    [Token(Token = "0x601884C")]
    [Address(RVA = "0x19416C0", Offset = "0x19400C0", VA = "0x1819416C0", Slot = "19")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601884C token=0x601884C RVA=0x19416C0");
    }

    [Token(Token = "0x601884D")]
    [Address(RVA = "0x19417E0", Offset = "0x19401E0", VA = "0x1819417E0")]
    public void DeselectView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601884D token=0x601884D RVA=0x19417E0");
    }

    [Token(Token = "0x601884E")]
    [Address(RVA = "0x1941BC0", Offset = "0x19405C0", VA = "0x181941BC0")]
    public void SelectView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601884E token=0x601884E RVA=0x1941BC0");
    }

    [Token(Token = "0x601884F")]
    [Address(RVA = "0x1942030", Offset = "0x1940A30", VA = "0x181942030", Slot = "27")]
    protected virtual void OffersCountUpdatedHandler(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601884F token=0x601884F RVA=0x1942030");
    }

    [Token(Token = "0x6018850")]
    [Address(RVA = "0x1942420", Offset = "0x1940E20", VA = "0x181942420")]
    private void NewStatusUpdatedHandler(bool isNew)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018850 token=0x6018850 RVA=0x1942420");
    }

    [Token(Token = "0x6018851")]
    [Address(RVA = "0x19425B0", Offset = "0x1940FB0", VA = "0x1819425B0")]
    private void NewCompletableUpdatedHandler(bool hasNewCompletable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018851 token=0x6018851 RVA=0x19425B0");
    }

    [Token(Token = "0x6018852")]
    [Address(RVA = "0x1942740", Offset = "0x1941140", VA = "0x181942740")]
    public NodeBaseView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018852 token=0x6018852 RVA=0x1942740");
    }

    [Token(Token = "0x6018853")]
    [Address(RVA = "0x1942850", Offset = "0x1941250", VA = "0x181942850")]
    [CompilerGenerated]
    private void _003CShow_003Eb__71_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018853 token=0x6018853 RVA=0x1942850");
    }

    [Token(Token = "0x6018854")]
    [Address(RVA = "0x19428F0", Offset = "0x19412F0", VA = "0x1819428F0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__71_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018854 token=0x6018854 RVA=0x19428F0");
    }

    [Token(Token = "0x6018855")]
    [Address(RVA = "0x1942990", Offset = "0x1941390", VA = "0x181942990")]
    [CompilerGenerated]
    private void _003CShow_003Eb__71_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018855 token=0x6018855 RVA=0x1942990");
    }

    [Token(Token = "0x6018856")]
    [Address(RVA = "0x1942B00", Offset = "0x1941500", VA = "0x181942B00")]
    [CompilerGenerated]
    private void _003CShow_003Eb__71_3(Sprite arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018856 token=0x6018856 RVA=0x1942B00");
    }
}
