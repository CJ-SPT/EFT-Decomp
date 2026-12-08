// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030FC")]
public abstract class ItemContext : IDisposable
{
    [Token(Token = "0x400FFBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400FFBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly EItemViewType ViewType;

    [Token(Token = "0x400FFBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    public bool Searched;

    [Token(Token = "0x400FFBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected static EItemViewComponent[] _viewComponents;

    [Token(Token = "0x400FFBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private LocalizedError Error__BackingField;

    [Token(Token = "0x400FFBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private ETargetContainer _availableQuickMoveTargetContainer;

    [Token(Token = "0x400FFC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_OnUpdate;

    [Token(Token = "0x400FFC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnCloseDependentWindow;

    [Token(Token = "0x400FFC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<bool> m_OnDragStateChange;

    [Token(Token = "0x400FFC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<InventoryError> m_OnInventoryError;

    [Token(Token = "0x400FFC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<DragItemContext> m_OnCheckAccept;

    [Token(Token = "0x400FFC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnDisposed;

    [Token(Token = "0x400FFC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CanBeNull]
    private ItemContext _source;

    [Token(Token = "0x17003008")]
    protected virtual IEnumerable<EItemViewComponent> ViewComponents
    {
        [Token(Token = "0x6012AF2")]
        [Address(RVA = "0x117E9F0", Offset = "0x117D3F0", VA = "0x18117E9F0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AF2 token=0x6012AF2 RVA=0x117E9F0"); }
    }

    [Token(Token = "0x17003009")]
    public virtual LocalizedError Error
    {
        [Token(Token = "0x6012AF3")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012AF3 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Error__BackingField;
        }
        [Token(Token = "0x6012AF4")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "7")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AF4 token=0x6012AF4 RVA=0x710A20"); }
    }

    [Token(Token = "0x1700300A")]
    [CanBeNull]
    protected ItemContext Source
    {
        [Token(Token = "0x6012B01")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06012B01 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._source;
        }
        [Token(Token = "0x6012B02")]
        [Address(RVA = "0x117F650", Offset = "0x117E050", VA = "0x18117F650")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B02 token=0x6012B02 RVA=0x117F650"); }
    }

    [Token(Token = "0x1700300B")]
    private ItemContext RootContext
    {
        [Token(Token = "0x6012B03")]
        [Address(RVA = "0x117F8B0", Offset = "0x117E2B0", VA = "0x18117F8B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B03 token=0x6012B03 RVA=0x117F8B0"); }
    }

    [Token(Token = "0x1700300C")]
    public virtual ItemRotation? RotationLock
    {
        [Token(Token = "0x6012B04")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B04 token=0x6012B04 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x1700300D")]
    public virtual bool ModificationAvailable
    {
        [Token(Token = "0x6012B05")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
        get
        {
            // Reimplemented token=0x06012B05 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1700300E")]
    public virtual bool DragAvailable
    {
        [Token(Token = "0x6012B06")]
        [Address(RVA = "0x117F8E0", Offset = "0x117E2E0", VA = "0x18117F8E0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B06 token=0x6012B06 RVA=0x117F8E0"); }
    }

    [Token(Token = "0x1700300F")]
    public virtual bool SplitAvailable
    {
        [Token(Token = "0x6012B07")]
        [Address(RVA = "0x117FA50", Offset = "0x117E450", VA = "0x18117FA50", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B07 token=0x6012B07 RVA=0x117FA50"); }
    }

    [Token(Token = "0x17003010")]
    public virtual bool MergeAvailable
    {
        [Token(Token = "0x6012B08")]
        [Address(RVA = "0x117FA80", Offset = "0x117E480", VA = "0x18117FA80", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B08 token=0x6012B08 RVA=0x117FA80"); }
    }

    [Token(Token = "0x17003011")]
    public InventoryError InventoryError
    {
        [Token(Token = "0x6012B09")]
        [Address(RVA = "0x117FAC0", Offset = "0x117E4C0", VA = "0x18117FAC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B09 token=0x6012B09 RVA=0x117FAC0"); }
    }

    [Token(Token = "0x17003012")]
    public virtual bool IsPreviewHighlightAvailable
    {
        [Token(Token = "0x6012B0B")]
        [Address(RVA = "0x117FB10", Offset = "0x117E510", VA = "0x18117FB10", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B0B token=0x6012B0B RVA=0x117FB10"); }
    }

    [Token(Token = "0x140003C5")]
    public event Action OnUpdate
    {
        [Token(Token = "0x6012AF5")]
        [Address(RVA = "0x117EA50", Offset = "0x117D450", VA = "0x18117EA50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AF5 token=0x6012AF5 RVA=0x117EA50"); }
        [Token(Token = "0x6012AF6")]
        [Address(RVA = "0x117EB40", Offset = "0x117D540", VA = "0x18117EB40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AF6 token=0x6012AF6 RVA=0x117EB40"); }
    }

    [Token(Token = "0x140003C6")]
    public event Action OnCloseDependentWindow
    {
        [Token(Token = "0x6012AF7")]
        [Address(RVA = "0x117EC30", Offset = "0x117D630", VA = "0x18117EC30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AF7 token=0x6012AF7 RVA=0x117EC30"); }
        [Token(Token = "0x6012AF8")]
        [Address(RVA = "0x117ED20", Offset = "0x117D720", VA = "0x18117ED20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AF8 token=0x6012AF8 RVA=0x117ED20"); }
    }

    [Token(Token = "0x140003C7")]
    public event Action<bool> OnDragStateChange
    {
        [Token(Token = "0x6012AF9")]
        [Address(RVA = "0x117EE10", Offset = "0x117D810", VA = "0x18117EE10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AF9 token=0x6012AF9 RVA=0x117EE10"); }
        [Token(Token = "0x6012AFA")]
        [Address(RVA = "0x117EF20", Offset = "0x117D920", VA = "0x18117EF20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AFA token=0x6012AFA RVA=0x117EF20"); }
    }

    [Token(Token = "0x140003C8")]
    public event Action<InventoryError> OnInventoryError
    {
        [Token(Token = "0x6012AFB")]
        [Address(RVA = "0x117F030", Offset = "0x117DA30", VA = "0x18117F030")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AFB token=0x6012AFB RVA=0x117F030"); }
        [Token(Token = "0x6012AFC")]
        [Address(RVA = "0x117F140", Offset = "0x117DB40", VA = "0x18117F140")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AFC token=0x6012AFC RVA=0x117F140"); }
    }

    [Token(Token = "0x140003C9")]
    public event Action<DragItemContext> OnCheckAccept
    {
        [Token(Token = "0x6012AFD")]
        [Address(RVA = "0x117F250", Offset = "0x117DC50", VA = "0x18117F250")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AFD token=0x6012AFD RVA=0x117F250"); }
        [Token(Token = "0x6012AFE")]
        [Address(RVA = "0x117F360", Offset = "0x117DD60", VA = "0x18117F360")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AFE token=0x6012AFE RVA=0x117F360"); }
    }

    [Token(Token = "0x140003CA")]
    public event Action OnDisposed
    {
        [Token(Token = "0x6012AFF")]
        [Address(RVA = "0x117F470", Offset = "0x117DE70", VA = "0x18117F470")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AFF token=0x6012AFF RVA=0x117F470"); }
        [Token(Token = "0x6012B00")]
        [Address(RVA = "0x117F560", Offset = "0x117DF60", VA = "0x18117F560")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B00 token=0x6012B00 RVA=0x117F560"); }
    }

    [Token(Token = "0x6012B0A")]
    public abstract ItemContext CreateChild(Item item);

    [Token(Token = "0x6012B0C")]
    [Address(RVA = "0x117FC40", Offset = "0x117E640", VA = "0x18117FC40")]
    protected ItemContext(Item item, EItemViewType viewType, [Optional] ItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B0C token=0x6012B0C RVA=0x117FC40");
    }

    [Token(Token = "0x6012B0D")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "15")]
    public virtual ContextInteractions<EItemInfoButton> GetItemContextInteractions(Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B0D token=0x6012B0D RVA=0x6C36F0");
    }

    [Token(Token = "0x6012B0E")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
    public virtual bool IsInteractionAllowed(EItemInfoButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B0E token=0x6012B0E RVA=0x746A10");
    }

    [Token(Token = "0x6012B0F")]
    [Address(RVA = "0x117FD70", Offset = "0x117E770", VA = "0x18117FD70", Slot = "17")]
    public virtual IResult IsInteractionInteractive(EItemInfoButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B0F token=0x6012B0F RVA=0x117FD70");
    }

    [Token(Token = "0x6012B10")]
    [Address(RVA = "0x117FDD0", Offset = "0x117E7D0", VA = "0x18117FDD0")]
    private void InitTargetContainers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B10 token=0x6012B10 RVA=0x117FDD0");
    }

    [Token(Token = "0x6012B11")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70", Slot = "18")]
    public virtual bool IsDropAvailable(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B11 token=0x6012B11 RVA=0x117FE70");
    }

    [Token(Token = "0x6012B12")]
    [Address(RVA = "0x117FE90", Offset = "0x117E890", VA = "0x18117FE90", Slot = "19")]
    public virtual bool CanQuickMoveTo(ETargetContainer targetContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B12 token=0x6012B12 RVA=0x117FE90");
    }

    [Token(Token = "0x6012B13")]
    [Address(RVA = "0x117FEE0", Offset = "0x117E8E0", VA = "0x18117FEE0")]
    public bool IsOperationAllowed(IOperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B13 token=0x6012B13 RVA=0x117FEE0");
    }

    [Token(Token = "0x6012B14")]
    [Address(RVA = "0x1180050", Offset = "0x117EA50", VA = "0x181180050")]
    public bool HasViewComponent(EItemViewComponent viewComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B14 token=0x6012B14 RVA=0x1180050");
    }

    [Token(Token = "0x6012B15")]
    [Address(RVA = "0x965150", Offset = "0x963B50", VA = "0x180965150", Slot = "20")]
    public virtual void DragStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B15 token=0x6012B15 RVA=0x965150");
    }

    [Token(Token = "0x6012B16")]
    [Address(RVA = "0x11800C0", Offset = "0x117EAC0", VA = "0x1811800C0", Slot = "21")]
    public virtual void DragCancelled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B16 token=0x6012B16 RVA=0x11800C0");
    }

    [Token(Token = "0x6012B17")]
    [Address(RVA = "0x11800E0", Offset = "0x117EAE0", VA = "0x1811800E0", Slot = "22")]
    public virtual void CheckAccept(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B17 token=0x6012B17 RVA=0x11800E0");
    }

    [Token(Token = "0x6012B18")]
    [Address(RVA = "0x1180130", Offset = "0x117EB30", VA = "0x181180130", Slot = "23")]
    public virtual void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B18 token=0x6012B18 RVA=0x1180130");
    }

    [Token(Token = "0x6012B19")]
    [Address(RVA = "0xC9E640", Offset = "0xC9D040", VA = "0x180C9E640", Slot = "24")]
    public virtual void CloseDependentWindows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B19 token=0x6012B19 RVA=0xC9E640");
    }

    [Token(Token = "0x6012B1A")]
    [Address(RVA = "0x1180180", Offset = "0x117EB80", VA = "0x181180180", Slot = "25")]
    protected virtual void InventoryErrorHandler(InventoryError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B1A token=0x6012B1A RVA=0x1180180");
    }

    [Token(Token = "0x6012B1B")]
    [Address(RVA = "0x11801A0", Offset = "0x117EBA0", VA = "0x1811801A0", Slot = "26")]
    protected virtual void SwitchToParentsSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B1B token=0x6012B1B RVA=0x11801A0");
    }

    [Token(Token = "0x6012B1C")]
    [Address(RVA = "0x11801C0", Offset = "0x117EBC0", VA = "0x1811801C0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B1C token=0x6012B1C RVA=0x11801C0");
    }

    [Token(Token = "0x6012B1D")]
    [Address(RVA = "0x11803B0", Offset = "0x117EDB0", VA = "0x1811803B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B1D token=0x6012B1D RVA=0x11803B0");
    }

    [Token(Token = "0x6012B1E")]
    [Address(RVA = "0x1180720", Offset = "0x117F120", VA = "0x181180720", Slot = "27")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B1E token=0x6012B1E RVA=0x1180720");
    }

    [Token(Token = "0x6012B1F")]
    [Address(RVA = "0x1180750", Offset = "0x117F150", VA = "0x181180750")]
    static ItemContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B1F token=0x6012B1F RVA=0x1180750");
    }
}
