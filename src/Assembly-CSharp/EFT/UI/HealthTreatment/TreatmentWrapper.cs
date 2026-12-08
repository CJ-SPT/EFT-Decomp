// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.UI.HealthTreatment;

[Token(Token = "0x2003D2F")]
public sealed class TreatmentWrapper : IDisposable
{
    [Token(Token = "0x2003D30")]
    private sealed class TreatmentsComparer : IComparer<TreatmentWrapper>
    {
        [Token(Token = "0x4013BE4")]
        [FieldOffset(Offset = "0x0")]
        public static readonly TreatmentsComparer Instance;

        [Token(Token = "0x6017403")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private TreatmentsComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017403 token=0x6017403 RVA=0x6C2000");
        }

        [Token(Token = "0x6017404")]
        [Address(RVA = "0x1790320", Offset = "0x178ED20", VA = "0x181790320", Slot = "4")]
        public int Compare(TreatmentWrapper item1, TreatmentWrapper item2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017404 token=0x6017404 RVA=0x1790320");
        }

        [Token(Token = "0x6017405")]
        [Address(RVA = "0x1790490", Offset = "0x178EE90", VA = "0x181790490")]
        static TreatmentsComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017405 token=0x6017405 RVA=0x1790490");
        }
    }

    [Token(Token = "0x2003D31")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x4013BE5")]
        [FieldOffset(Offset = "0x10")]
        public TreatmentWrapper _003C_003E4__this;

        [Token(Token = "0x4013BE6")]
        [FieldOffset(Offset = "0x18")]
        public HealthEffectObserver effectObserver;

        [Token(Token = "0x6017406")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017406 token=0x6017406 RVA=0x6C2000");
        }

        [Token(Token = "0x6017407")]
        [Address(RVA = "0x1790530", Offset = "0x178EF30", VA = "0x181790530")]
        internal void _003C_002Ector_003Eb__0(
            OfflineHealthController healthController,
            Profile.TraderInfo traderInfo,
            HealthTreatmentView viewInstance
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017407 token=0x6017407 RVA=0x1790530");
        }
    }

    [Token(Token = "0x2003D32")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4013BE7")]
        [FieldOffset(Offset = "0x10")]
        public TreatmentWrapper _003C_003E4__this;

        [Token(Token = "0x4013BE8")]
        [FieldOffset(Offset = "0x18")]
        public IHealthFactorObserver factorObserver;

        [Token(Token = "0x6017408")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017408 token=0x6017408 RVA=0x6C2000");
        }

        [Token(Token = "0x6017409")]
        [Address(RVA = "0x17905D0", Offset = "0x178EFD0", VA = "0x1817905D0")]
        internal void _003C_002Ector_003Eb__0(
            OfflineHealthController healthController,
            Profile.TraderInfo traderInfo,
            HealthTreatmentView viewInstance
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017409 token=0x6017409 RVA=0x17905D0");
        }
    }

    [Token(Token = "0x2003D33")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x4013BE9")]
        [FieldOffset(Offset = "0x10")]
        public TreatmentWrapper _003C_003E4__this;

        [Token(Token = "0x4013BEA")]
        [FieldOffset(Offset = "0x18")]
        public Action handler;

        [Token(Token = "0x601740A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601740A token=0x601740A RVA=0x6C2000");
        }

        [Token(Token = "0x601740B")]
        [Address(RVA = "0x1790670", Offset = "0x178F070", VA = "0x181790670")]
        internal void _003CSubscribe_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601740B token=0x601740B RVA=0x1790670");
        }
    }

    [NonSerialized]
    [Token(Token = "0x4013BDB")]
    [FieldOffset(Offset = "0x10")]
    public BindableEvent OnSelect;

    [Token(Token = "0x4013BDC")]
    [FieldOffset(Offset = "0x18")]
    public readonly Action<OfflineHealthController, Profile.TraderInfo, HealthTreatmentView> ShowViewAction;

    [Token(Token = "0x4013BDD")]
    [FieldOffset(Offset = "0x20")]
    private readonly Type _effectType;

    [Token(Token = "0x4013BDE")]
    [FieldOffset(Offset = "0x28")]
    private readonly EHealthFactorType _factorType;

    [Token(Token = "0x4013BDF")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m__onChange;

    [Token(Token = "0x4013BE0")]
    [FieldOffset(Offset = "0x38")]
    private HealthTreatmentView _viewInstance;

    [Token(Token = "0x4013BE1")]
    [FieldOffset(Offset = "0x40")]
    private bool _selected;

    [Token(Token = "0x4013BE2")]
    [FieldOffset(Offset = "0x48")]
    private IHealthObserver _healthObserver;

    [Token(Token = "0x4013BE3")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private HealthTreatmentView TreatmentView__BackingField;

    [Token(Token = "0x17003AED")]
    public static IComparer<TreatmentWrapper> Comparer
    {
        [Token(Token = "0x60173EC")]
        [Address(RVA = "0x178F410", Offset = "0x178DE10", VA = "0x18178F410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173EC token=0x60173EC RVA=0x178F410"); }
    }

    [Token(Token = "0x17003AEE")]
    public HealthTreatmentView TreatmentView
    {
        [Token(Token = "0x60173EF")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173EF nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TreatmentView__BackingField;
        }
        [Token(Token = "0x60173F0")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173F0 token=0x60173F0 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17003AEF")]
    public float CurrentTreatmentCost
    {
        [Token(Token = "0x60173F1")]
        [Address(RVA = "0x178F650", Offset = "0x178E050", VA = "0x18178F650")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173F1 token=0x60173F1 RVA=0x178F650"); }
    }

    [Token(Token = "0x17003AF0")]
    public bool Active
    {
        [Token(Token = "0x60173F2")]
        [Address(RVA = "0x178F6A0", Offset = "0x178E0A0", VA = "0x18178F6A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173F2 token=0x60173F2 RVA=0x178F6A0"); }
    }

    [Token(Token = "0x17003AF1")]
    public IHealthObserver Observer
    {
        [Token(Token = "0x60173F3")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060173F3 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._healthObserver;
        }
    }

    [Token(Token = "0x17003AF2")]
    public bool Selected
    {
        [Token(Token = "0x60173F4")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x060173F4 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selected;
        }
        [Token(Token = "0x60173F5")]
        [Address(RVA = "0x178F6F0", Offset = "0x178E0F0", VA = "0x18178F6F0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173F5 token=0x60173F5 RVA=0x178F6F0"); }
    }

    [Token(Token = "0x17003AF3")]
    private HealthTreatmentView ViewInstance
    {
        [Token(Token = "0x60173F6")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060173F6 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._viewInstance;
        }
        [Token(Token = "0x60173F7")]
        [Address(RVA = "0x178F720", Offset = "0x178E120", VA = "0x18178F720")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173F7 token=0x60173F7 RVA=0x178F720"); }
    }

    [Token(Token = "0x140004AA")]
    private event Action _onChange
    {
        [Token(Token = "0x60173ED")]
        [Address(RVA = "0x178F470", Offset = "0x178DE70", VA = "0x18178F470")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173ED token=0x60173ED RVA=0x178F470"); }
        [Token(Token = "0x60173EE")]
        [Address(RVA = "0x178F560", Offset = "0x178DF60", VA = "0x18178F560")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173EE token=0x60173EE RVA=0x178F560"); }
    }

    [Token(Token = "0x60173F8")]
    [Address(RVA = "0x178F820", Offset = "0x178E220", VA = "0x18178F820")]
    public TreatmentWrapper(HealthEffectObserver effectObserver, HealthTreatmentEffectView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173F8 token=0x60173F8 RVA=0x178F820");
    }

    [Token(Token = "0x60173F9")]
    [Address(RVA = "0x178FAD0", Offset = "0x178E4D0", VA = "0x18178FAD0")]
    public TreatmentWrapper(IHealthFactorObserver factorObserver, HealthTreatmentFactorView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173F9 token=0x60173F9 RVA=0x178FAD0");
    }

    [Token(Token = "0x60173FA")]
    [Address(RVA = "0x178FD40", Offset = "0x178E740", VA = "0x18178FD40")]
    public void Store(HealthTreatmentData treatmentData, out float cost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173FA token=0x60173FA RVA=0x178FD40");
    }

    [Token(Token = "0x60173FB")]
    [Address(RVA = "0x178FE20", Offset = "0x178E820", VA = "0x18178FE20")]
    public void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173FB token=0x60173FB RVA=0x178FE20");
    }

    [Token(Token = "0x60173FC")]
    [Address(RVA = "0x178FE70", Offset = "0x178E870", VA = "0x18178FE70")]
    public Action Subscribe(Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173FC token=0x60173FC RVA=0x178FE70");
    }

    [Token(Token = "0x60173FD")]
    [Address(RVA = "0x178F560", Offset = "0x178DF60", VA = "0x18178F560")]
    public void Unsubscribe(Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173FD token=0x60173FD RVA=0x178F560");
    }

    [Token(Token = "0x60173FE")]
    [Address(RVA = "0x17900A0", Offset = "0x178EAA0", VA = "0x1817900A0")]
    public void Select(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173FE token=0x60173FE RVA=0x17900A0");
    }

    [Token(Token = "0x60173FF")]
    [Address(RVA = "0x17900D0", Offset = "0x178EAD0", VA = "0x1817900D0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173FF token=0x60173FF RVA=0x17900D0");
    }

    [Token(Token = "0x6017400")]
    [Address(RVA = "0x17901B0", Offset = "0x178EBB0", VA = "0x1817901B0")]
    private void Init(IHealthObserver effectObserver, HealthTreatmentView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017400 token=0x6017400 RVA=0x17901B0");
    }

    [Token(Token = "0x6017401")]
    [Address(RVA = "0xCA0860", Offset = "0xC9F260", VA = "0x180CA0860")]
    private void OnChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017401 token=0x6017401 RVA=0xCA0860");
    }

    [Token(Token = "0x6017402")]
    [Address(RVA = "0x178F6F0", Offset = "0x178E0F0", VA = "0x18178F6F0")]
    [CompilerGenerated]
    private void _003Cset_ViewInstance_003Eb__28_0(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017402 token=0x6017402 RVA=0x178F6F0");
    }
}
