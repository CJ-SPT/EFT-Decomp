// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InputSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EC8")]
public abstract class QuickSlotView : UIInputNode, IContainerView
{
    [Token(Token = "0x2003EC9")]
    [CompilerGenerated]
    private sealed class _003CCrtRebuildLayout_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401450F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4014510")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4014511")]
        [FieldOffset(Offset = "0x20")]
        public QuickSlotView _003C_003E4__this;

        [Token(Token = "0x17003C3A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6017E6B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E6B token=0x6017E6B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003C3B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6017E6D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E6D token=0x6017E6D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6017E68")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCrtRebuildLayout_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E68 token=0x6017E68 RVA=0x6C2010");
        }

        [Token(Token = "0x6017E69")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E69 token=0x6017E69 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E6A")]
        [Address(RVA = "0x1847F50", Offset = "0x1846950", VA = "0x181847F50", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E6A token=0x6017E6A RVA=0x1847F50");
        }

        [Token(Token = "0x6017E6C")]
        [Address(RVA = "0x18480D0", Offset = "0x1846AD0", VA = "0x1818480D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E6C token=0x6017E6C RVA=0x18480D0");
        }
    }

    [Token(Token = "0x4014500")]
    [FieldOffset(Offset = "0x80")]
    public Func<EBoundItem, Item, bool> TryShowSelectorCommand;

    [Token(Token = "0x4014501")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    protected Image InstallPlace;

    [Token(Token = "0x4014502")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    protected CustomTextMeshProUGUI HotKey;

    [Token(Token = "0x4014503")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    protected CustomTextMeshProUGUI Caption;

    [Token(Token = "0x4014504")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    protected Image Border;

    [Token(Token = "0x4014505")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    protected Image Background;

    [Token(Token = "0x4014506")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _arrow;

    [Token(Token = "0x4014507")]
    [FieldOffset(Offset = "0xB8")]
    protected InventoryController InventoryController;

    [Token(Token = "0x4014508")]
    [FieldOffset(Offset = "0xC0")]
    protected ItemUiContext ItemUiContext;

    [Token(Token = "0x4014509")]
    [FieldOffset(Offset = "0xC8")]
    protected ItemView ItemView;

    [Token(Token = "0x401450A")]
    [FieldOffset(Offset = "0xD0")]
    protected Item Item;

    [Token(Token = "0x401450B")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private EBoundItem BoundIndex__BackingField;

    [Token(Token = "0x401450C")]
    [FieldOffset(Offset = "0xDC")]
    private bool _defaultInstallPlaceEnabled;

    [Token(Token = "0x401450D")]
    [FieldOffset(Offset = "0xDD")]
    private bool _isSlotButtonPressed;

    [Token(Token = "0x401450E")]
    [FieldOffset(Offset = "0xDE")]
    private bool _rebuildHotkeyLayout;

    [Token(Token = "0x17003C39")]
    protected EBoundItem BoundIndex
    {
        [Token(Token = "0x6017E4A")]
        [Address(RVA = "0x729A70", Offset = "0x728470", VA = "0x180729A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017E4A nativeRVA=0x729A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BoundIndex__BackingField;
        }
        [Token(Token = "0x6017E4B")]
        [Address(RVA = "0x729A80", Offset = "0x728480", VA = "0x180729A80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017E4B nativeRVA=0x729A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BoundIndex__BackingField = value;
        }
    }

    [Token(Token = "0x6017E4C")]
    [Address(RVA = "0x729A80", Offset = "0x728480", VA = "0x180729A80", Slot = "31")]
    public virtual void SetBoundIndex(EBoundItem boundIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E4C token=0x6017E4C RVA=0x729A80");
    }

    [Token(Token = "0x6017E4D")]
    [Address(RVA = "0x1846150", Offset = "0x1844B50", VA = "0x181846150", Slot = "32")]
    protected virtual void SetItem(Item item, InventoryController controller, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E4D token=0x6017E4D RVA=0x1846150");
    }

    [Token(Token = "0x6017E4E")]
    [Address(RVA = "0x18466F0", Offset = "0x18450F0", VA = "0x1818466F0")]
    public void RefreshSelection(Item itemInHands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E4E token=0x6017E4E RVA=0x18466F0");
    }

    [Token(Token = "0x6017E4F")]
    [Address(RVA = "0x1846710", Offset = "0x1845110", VA = "0x181846710", Slot = "33")]
    public virtual void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E4F token=0x6017E4F RVA=0x1846710");
    }

    [Token(Token = "0x6017E50")]
    [Address(RVA = "0x1846910", Offset = "0x1845310", VA = "0x181846910", Slot = "34")]
    protected virtual void SetIconScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E50 token=0x6017E50 RVA=0x1846910");
    }

    [Token(Token = "0x6017E51")]
    [Address(RVA = "0x1846A00", Offset = "0x1845400", VA = "0x181846A00")]
    protected void RemoveItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E51 token=0x6017E51 RVA=0x1846A00");
    }

    [Token(Token = "0x6017E52")]
    [Address(RVA = "0x1846C50", Offset = "0x1845650", VA = "0x181846C50")]
    protected void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E52 token=0x6017E52 RVA=0x1846C50");
    }

    [Token(Token = "0x6017E53")]
    [Address(RVA = "0x1846D00", Offset = "0x1845700", VA = "0x181846D00", Slot = "35")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E53 token=0x6017E53 RVA=0x1846D00");
    }

    [Token(Token = "0x6017E54")]
    [Address(RVA = "0x1846D10", Offset = "0x1845710", VA = "0x181846D10")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E54 token=0x6017E54 RVA=0x1846D10");
    }

    [Token(Token = "0x6017E55")]
    [Address(RVA = "0x1846D50", Offset = "0x1845750", VA = "0x181846D50")]
    public void SetHotKeyText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E55 token=0x6017E55 RVA=0x1846D50");
    }

    [Token(Token = "0x6017E56")]
    [Address(RVA = "0x1846E40", Offset = "0x1845840", VA = "0x181846E40")]
    [IteratorStateMachine(typeof(_003CCrtRebuildLayout_003Ed__28))]
    private IEnumerator CrtRebuildLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E56 token=0x6017E56 RVA=0x1846E40");
    }

    [Token(Token = "0x6017E57")]
    [Address(RVA = "0x1846EE0", Offset = "0x18458E0", VA = "0x181846EE0")]
    protected void ShowInfoPanel([CanBeNull] Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E57 token=0x6017E57 RVA=0x1846EE0");
    }

    [Token(Token = "0x6017E58")]
    [Address(RVA = "0x1847000", Offset = "0x1845A00", VA = "0x181847000", Slot = "24")]
    public void HighlightItemViewPosition(DragItemContext itemContext, ItemContext targetItemContext, bool preview)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E58 token=0x6017E58 RVA=0x1847000");
    }

    [Token(Token = "0x6017E59")]
    [Address(RVA = "0xD8A840", Offset = "0xD89240", VA = "0x180D8A840", Slot = "25")]
    public void DisableHighlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E59 token=0x6017E59 RVA=0xD8A840");
    }

    [Token(Token = "0x6017E5A")]
    [Address(RVA = "0x18470D0", Offset = "0x1845AD0", VA = "0x1818470D0")]
    public void SwitchVisualSelection(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E5A token=0x6017E5A RVA=0x18470D0");
    }

    [Token(Token = "0x6017E5B")]
    [Address(RVA = "0x1847310", Offset = "0x1845D10", VA = "0x181847310")]
    public Vector2 ShowArrow(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E5B token=0x6017E5B RVA=0x1847310");
    }

    [Token(Token = "0x6017E5C")]
    [Address(RVA = "0x18474D0", Offset = "0x1845ED0", VA = "0x1818474D0")]
    public void ShowQuickdrawGlow(bool show, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E5C token=0x6017E5C RVA=0x18474D0");
    }

    [Token(Token = "0x6017E5D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    public void DragStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E5D token=0x6017E5D RVA=0x6C2000");
    }

    [Token(Token = "0x6017E5E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "27")]
    public void DragCancelled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E5E token=0x6017E5E RVA=0x6C2000");
    }

    [Token(Token = "0x6017E5F")]
    [Address(RVA = "0x1847850", Offset = "0x1846250", VA = "0x181847850", Slot = "36")]
    public virtual Task AcceptItem(DragItemContext itemContext, ItemContext targetItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E5F token=0x6017E5F RVA=0x1847850");
    }

    [Token(Token = "0x6017E60")]
    public abstract bool CanDrag(ItemContext itemContext);

    [Token(Token = "0x6017E61")]
    public abstract bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation);

    [Token(Token = "0x6017E62")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E62 token=0x6017E62 RVA=0x6C2000");
    }

    [Token(Token = "0x6017E63")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E63 token=0x6017E63 RVA=0x6C36F0");
    }

    [Token(Token = "0x6017E64")]
    [Address(RVA = "0x18478F0", Offset = "0x18462F0", VA = "0x1818478F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E64 token=0x6017E64 RVA=0x18478F0");
    }

    [Token(Token = "0x6017E65")]
    [Address(RVA = "0x1847BC0", Offset = "0x18465C0", VA = "0x181847BC0")]
    private void RefreshMalfunctionForWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E65 token=0x6017E65 RVA=0x1847BC0");
    }

    [Token(Token = "0x6017E66")]
    [Address(RVA = "0x1847E40", Offset = "0x1846840", VA = "0x181847E40")]
    private void SetNoMalfViewForWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E66 token=0x6017E66 RVA=0x1847E40");
    }

    [Token(Token = "0x6017E67")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    protected QuickSlotView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E67 token=0x6017E67 RVA=0xDC8C00");
    }
}
