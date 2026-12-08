// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Builds;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.Builds;

[Token(Token = "0x20040BF")]
[UsedImplicitly]
public sealed class MagPresetsListView : UIElement
{
    [Token(Token = "0x20040C0")]
    private sealed class MagPresetWrapper : BuildWrapper<MagPreset>
    {
        [Token(Token = "0x4015109")]
        [FieldOffset(Offset = "0x40")]
        public readonly CompositeDisposable Disposable;

        [Token(Token = "0x401510A")]
        [FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private MagPresetView View__BackingField;

        [Token(Token = "0x17003DAF")]
        public MagPresetView View
        {
            [Token(Token = "0x6018B5E")]
            [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06018B5E nativeRVA=0x718780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.View__BackingField;
            }
            [Token(Token = "0x6018B5F")]
            [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B5F token=0x6018B5F RVA=0x718790"); }
        }

        [Token(Token = "0x6018B60")]
        [Address(RVA = "0x198CD80", Offset = "0x198B780", VA = "0x18198CD80")]
        public MagPresetWrapper(MagBuildsStorage storage, MagPreset preset, MagPresetView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B60 token=0x6018B60 RVA=0x198CD80");
        }

        [Token(Token = "0x6018B61")]
        [Address(RVA = "0x198CFA0", Offset = "0x198B9A0", VA = "0x18198CFA0")]
        public void Dispose(ICollection<MagPresetView> viewPool)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B61 token=0x6018B61 RVA=0x198CFA0");
        }
    }

    [Token(Token = "0x20040C1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x401510B")]
        [FieldOffset(Offset = "0x10")]
        public MagPresetsListView _003C_003E4__this;

        [Token(Token = "0x401510C")]
        [FieldOffset(Offset = "0x18")]
        public MagPresetWrapper wrapper;

        [Token(Token = "0x6018B62")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B62 token=0x6018B62 RVA=0x6C2000");
        }

        [Token(Token = "0x6018B63")]
        [Address(RVA = "0x198D1A0", Offset = "0x198BBA0", VA = "0x18198D1A0")]
        internal void _003CPresetAddedHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B63 token=0x6018B63 RVA=0x198D1A0");
        }

        [Token(Token = "0x6018B64")]
        [Address(RVA = "0x198D220", Offset = "0x198BC20", VA = "0x18198D220")]
        internal void _003CPresetAddedHandler_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B64 token=0x6018B64 RVA=0x198D220");
        }

        [Token(Token = "0x6018B65")]
        [Address(RVA = "0x198D2A0", Offset = "0x198BCA0", VA = "0x18198D2A0")]
        internal void _003CPresetAddedHandler_003Eg__SubscribeOnSelect_007C2(bool selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B65 token=0x6018B65 RVA=0x198D2A0");
        }
    }

    [Token(Token = "0x20040C2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x401510D")]
        [FieldOffset(Offset = "0x10")]
        public MagPreset preset;

        [Token(Token = "0x6018B66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B66 token=0x6018B66 RVA=0x6C2000");
        }

        [Token(Token = "0x6018B67")]
        [Address(RVA = "0x198D2D0", Offset = "0x198BCD0", VA = "0x18198D2D0")]
        internal bool _003CTryGetWrapper_003Eb__0(MagPresetWrapper existingWrapper)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B67 token=0x6018B67 RVA=0x198D2D0");
        }
    }

    [Token(Token = "0x40150FD")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ValidationInputField _searchField;

    [Token(Token = "0x40150FE")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MagPresetView _presetViewTemplate;

    [Token(Token = "0x40150FF")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x4015100")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _presetCountField;

    [Token(Token = "0x4015101")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _presetMaxCountField;

    [Token(Token = "0x4015102")]
    [FieldOffset(Offset = "0x98")]
    private readonly BindableEvent<MagPreset> _onSelected;

    [Token(Token = "0x4015103")]
    [FieldOffset(Offset = "0xA0")]
    private readonly BindableEvent<MagPreset> _onDelete;

    [Token(Token = "0x4015104")]
    [FieldOffset(Offset = "0xA8")]
    private readonly BindableEvent<MagPreset> _onRename;

    [Token(Token = "0x4015105")]
    [FieldOffset(Offset = "0xB0")]
    private MagBuildsStorage _storage;

    [Token(Token = "0x4015106")]
    [FieldOffset(Offset = "0xB8")]
    private List<MagPresetWrapper> _presets;

    [Token(Token = "0x4015107")]
    [FieldOffset(Offset = "0xC0")]
    private List<MagPresetView> _presetViewsPool;

    [Token(Token = "0x4015108")]
    [FieldOffset(Offset = "0xC8")]
    private MongoID? _currentPresetId;

    [Token(Token = "0x17003DAC")]
    public IBindableEvent<MagPreset> OnSelected
    {
        [Token(Token = "0x6018B4E")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B4E token=0x6018B4E RVA=0x702D40"); }
    }

    [Token(Token = "0x17003DAD")]
    public IBindableEvent<MagPreset> OnDelete
    {
        [Token(Token = "0x6018B4F")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B4F token=0x6018B4F RVA=0x702D50"); }
    }

    [Token(Token = "0x17003DAE")]
    public IBindableEvent<MagPreset> OnRename
    {
        [Token(Token = "0x6018B50")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B50 token=0x6018B50 RVA=0x702D20"); }
    }

    [Token(Token = "0x6018B51")]
    [Address(RVA = "0x198A7B0", Offset = "0x19891B0", VA = "0x18198A7B0")]
    public void Show(MagBuildsStorage storage, MongoID? currentPresetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B51 token=0x6018B51 RVA=0x198A7B0");
    }

    [Token(Token = "0x6018B52")]
    [Address(RVA = "0x198AEC0", Offset = "0x19898C0", VA = "0x18198AEC0")]
    public void SetPresetAsSelected(MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B52 token=0x6018B52 RVA=0x198AEC0");
    }

    [Token(Token = "0x6018B53")]
    [Address(RVA = "0x198B3A0", Offset = "0x1989DA0", VA = "0x18198B3A0")]
    private void SearchHandler(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B53 token=0x6018B53 RVA=0x198B3A0");
    }

    [Token(Token = "0x6018B54")]
    [Address(RVA = "0x198B900", Offset = "0x198A300", VA = "0x18198B900")]
    private void SelectPresetHandler(MagPresetWrapper presetWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B54 token=0x6018B54 RVA=0x198B900");
    }

    [Token(Token = "0x6018B55")]
    [Address(RVA = "0x198BC00", Offset = "0x198A600", VA = "0x18198BC00")]
    private void RemovePresetClickHandler(MagPresetWrapper presetWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B55 token=0x6018B55 RVA=0x198BC00");
    }

    [Token(Token = "0x6018B56")]
    [Address(RVA = "0x198BC70", Offset = "0x198A670", VA = "0x18198BC70")]
    private void RenamePresetHandler(MagPresetWrapper presetWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B56 token=0x6018B56 RVA=0x198BC70");
    }

    [Token(Token = "0x6018B57")]
    [Address(RVA = "0x198BCE0", Offset = "0x198A6E0", VA = "0x18198BCE0")]
    private void PresetAddedHandler(MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B57 token=0x6018B57 RVA=0x198BCE0");
    }

    [Token(Token = "0x6018B58")]
    [Address(RVA = "0x198C2E0", Offset = "0x198ACE0", VA = "0x18198C2E0")]
    private void PresetRemovedHandler(MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B58 token=0x6018B58 RVA=0x198C2E0");
    }

    [Token(Token = "0x6018B59")]
    [Address(RVA = "0x198C390", Offset = "0x198AD90", VA = "0x18198C390")]
    private void UpdatePresetsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B59 token=0x6018B59 RVA=0x198C390");
    }

    [Token(Token = "0x6018B5A")]
    [Address(RVA = "0x198C4A0", Offset = "0x198AEA0", VA = "0x18198C4A0")]
    private bool TryGetWrapper(MagPreset preset, out MagPresetWrapper wrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B5A token=0x6018B5A RVA=0x198C4A0");
    }

    [Token(Token = "0x6018B5B")]
    [Address(RVA = "0x198C650", Offset = "0x198B050", VA = "0x18198C650", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B5B token=0x6018B5B RVA=0x198C650");
    }

    [Token(Token = "0x6018B5C")]
    [Address(RVA = "0x198C850", Offset = "0x198B250", VA = "0x18198C850")]
    public MagPresetsListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B5C token=0x6018B5C RVA=0x198C850");
    }

    [Token(Token = "0x6018B5D")]
    [Address(RVA = "0x198CB10", Offset = "0x198B510", VA = "0x18198CB10")]
    [CompilerGenerated]
    private void _003CShow_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B5D token=0x6018B5D RVA=0x198CB10");
    }
}
