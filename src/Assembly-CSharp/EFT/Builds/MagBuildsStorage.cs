// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using Il2CppDummyDll;

namespace EFT.Builds;

[Token(Token = "0x2002456")]
public sealed class MagBuildsStorage
{
    [Token(Token = "0x2002457")]
    private sealed class PresetSourceError : Error
    {
        [Token(Token = "0x400CDFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x600E572")]
        [Address(RVA = "0xCC1FD0", Offset = "0xCC09D0", VA = "0x180CC1FD0")]
        public PresetSourceError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E572 token=0x600E572 RVA=0xCC1FD0");
        }

        [Token(Token = "0x600E573")]
        [Address(RVA = "0xCC2070", Offset = "0xCC0A70", VA = "0x180CC2070", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E573 token=0x600E573 RVA=0xCC2070");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002458")]
    [CompilerGenerated]
    private struct _003CDeletePreset_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400CDFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CDFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400CDFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagBuildsStorage _003C_003E4__this;

        [Token(Token = "0x400CE00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID presetId;

        [Token(Token = "0x400CE01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E574")]
        [Address(RVA = "0xCC2100", Offset = "0xCC0B00", VA = "0x180CC2100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E574 token=0x600E574 RVA=0xCC2100");
        }

        [Token(Token = "0x600E575")]
        [Address(RVA = "0xCC2740", Offset = "0xCC1140", VA = "0x180CC2740", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E575 token=0x600E575 RVA=0xCC2740");
        }
    }

    [Token(Token = "0x2002459")]
    [CompilerGenerated]
    private sealed class _003CGetAvailableAmmo_003Ed__16 : IEnumerable<Ammo>, IEnumerable, IEnumerator<Ammo>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400CE02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400CE03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Ammo _003C_003E2__current;

        [Token(Token = "0x400CE04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400CE05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagBuildsStorage _003C_003E4__this;

        [Token(Token = "0x400CE06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private string caliber;

        [Token(Token = "0x400CE07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string _003C_003E3__caliber;

        [Token(Token = "0x400CE08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Profile _003Cprofile_003E5__2;

        [Token(Token = "0x400CE09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private IEnumerator<Ammo> _003C_003E7__wrap2;

        [Token(Token = "0x1700212C")]
        private Ammo System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EAmmo_003E_002ECurrent
        {
            [Token(Token = "0x600E57A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E57A token=0x600E57A RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700212D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600E57C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E57C token=0x600E57C RVA=0x765DD0"); }
        }

        [Token(Token = "0x600E576")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAvailableAmmo_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E576 token=0x600E576 RVA=0x76B320");
        }

        [Token(Token = "0x600E577")]
        [Address(RVA = "0xCC27B0", Offset = "0xCC11B0", VA = "0x180CC27B0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E577 token=0x600E577 RVA=0xCC27B0");
        }

        [Token(Token = "0x600E578")]
        [Address(RVA = "0xCC2880", Offset = "0xCC1280", VA = "0x180CC2880", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E578 token=0x600E578 RVA=0xCC2880");
        }

        [Token(Token = "0x600E579")]
        [Address(RVA = "0xCC2D40", Offset = "0xCC1740", VA = "0x180CC2D40")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E579 token=0x600E579 RVA=0xCC2D40");
        }

        [Token(Token = "0x600E57B")]
        [Address(RVA = "0xCC2DA0", Offset = "0xCC17A0", VA = "0x180CC2DA0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E57B token=0x600E57B RVA=0xCC2DA0");
        }

        [Token(Token = "0x600E57D")]
        [Address(RVA = "0xCC2DE0", Offset = "0xCC17E0", VA = "0x180CC2DE0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Ammo> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EAmmo_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E57D token=0x600E57D RVA=0xCC2DE0");
        }

        [Token(Token = "0x600E57E")]
        [Address(RVA = "0xCC2DE0", Offset = "0xCC17E0", VA = "0x180CC2DE0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E57E token=0x600E57E RVA=0xCC2DE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200245A")]
    [CompilerGenerated]
    private struct _003CSavePreset_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x400CE0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CE0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400CE0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool rename;

        [Token(Token = "0x400CE0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagBuildsStorage _003C_003E4__this;

        [Token(Token = "0x400CE0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public MagPreset preset;

        [Token(Token = "0x400CE0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E57F")]
        [Address(RVA = "0xCC2F30", Offset = "0xCC1930", VA = "0x180CC2F30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E57F token=0x600E57F RVA=0xCC2F30");
        }

        [Token(Token = "0x600E580")]
        [Address(RVA = "0xCC3860", Offset = "0xCC2260", VA = "0x180CC3860", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E580 token=0x600E580 RVA=0xCC3860");
        }
    }

    [Token(Token = "0x400CDF2")]
    public const int MAX_PRESETS_COUNT = 30;

    [Token(Token = "0x400CDF3")]
    public const int MAX_PRESETS_PER_CALIBER_COUNT = 5;

    [Token(Token = "0x400CDF4")]
    private const string DEFAULT_PRESET_NAME = "";

    [Token(Token = "0x400CDF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public Action<MagPreset> OnPresetAdded;

    [Token(Token = "0x400CDF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public Action<MagPreset> OnPresetRemoved;

    [Token(Token = "0x400CDF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly IEftSession _session;

    [Token(Token = "0x400CDF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly List<MagPreset> _presets;

    [Token(Token = "0x400CDF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly IReadOnlyDictionary<MongoID, Ammo> _ammoByTemplate;

    [Token(Token = "0x400CDFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly IReadOnlyDictionary<string, List<Ammo>> _ammoByCaliber;

    [Token(Token = "0x400CDFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly HashSet<string> _availableCalibers;

    [Token(Token = "0x1700212B")]
    public IEnumerable<MagPreset> Presets
    {
        [Token(Token = "0x600E563")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E563 token=0x600E563 RVA=0x7246A0"); }
    }

    [Token(Token = "0x600E564")]
    [Address(RVA = "0xCC0290", Offset = "0xCBEC90", VA = "0x180CC0290")]
    public MagBuildsStorage(IEftSession session, List<MagPreset> presets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E564 token=0x600E564 RVA=0xCC0290");
    }

    [Token(Token = "0x600E565")]
    [Address(RVA = "0xCC0A80", Offset = "0xCBF480", VA = "0x180CC0A80")]
    public AmmoTemplate GetAmmoTemplate(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E565 token=0x600E565 RVA=0xCC0A80");
    }

    [Token(Token = "0x600E566")]
    [Address(RVA = "0xCC0AC0", Offset = "0xCBF4C0", VA = "0x180CC0AC0")]
    public Ammo GetAmmoByTemplate(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E566 token=0x600E566 RVA=0xCC0AC0");
    }

    [Token(Token = "0x600E567")]
    [Address(RVA = "0xCC0BA0", Offset = "0xCBF5A0", VA = "0x180CC0BA0")]
    [IteratorStateMachine(typeof(_003CGetAvailableAmmo_003Ed__16))]
    public IEnumerable<Ammo> GetAvailableAmmo(string caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E567 token=0x600E567 RVA=0xCC0BA0");
    }

    [Token(Token = "0x600E568")]
    [Address(RVA = "0xCC0CB0", Offset = "0xCBF6B0", VA = "0x180CC0CB0")]
    public IEnumerable<string> GetAvailableCalibers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E568 token=0x600E568 RVA=0xCC0CB0");
    }

    [Token(Token = "0x600E569")]
    [Address(RVA = "0xCC0F00", Offset = "0xCBF900", VA = "0x180CC0F00")]
    public MagPreset CreateNewPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E569 token=0x600E569 RVA=0xCC0F00");
    }

    [Token(Token = "0x600E56A")]
    [Address(RVA = "0xCC0FD0", Offset = "0xCBF9D0", VA = "0x180CC0FD0")]
    public string GetDefaultPresetName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E56A token=0x600E56A RVA=0xCC0FD0");
    }

    [Token(Token = "0x600E56B")]
    [Address(RVA = "0xCC1100", Offset = "0xCBFB00", VA = "0x180CC1100")]
    public bool TryFindPresetByName(string name, out MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E56B token=0x600E56B RVA=0xCC1100");
    }

    [Token(Token = "0x600E56C")]
    [Address(RVA = "0xCC1340", Offset = "0xCBFD40", VA = "0x180CC1340")]
    public bool TryFindPresetById(MongoID id, out MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E56C token=0x600E56C RVA=0xCC1340");
    }

    [Token(Token = "0x600E56D")]
    [Address(RVA = "0xCC15E0", Offset = "0xCBFFE0", VA = "0x180CC15E0")]
    [AsyncStateMachine(typeof(_003CSavePreset_003Ed__22))]
    public Task<IResult> SavePreset(MagPreset preset, bool rename)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E56D token=0x600E56D RVA=0xCC15E0");
    }

    [Token(Token = "0x600E56E")]
    [Address(RVA = "0xCC17E0", Offset = "0xCC01E0", VA = "0x180CC17E0")]
    [AsyncStateMachine(typeof(_003CDeletePreset_003Ed__23))]
    public Task<IResult> DeletePreset(MongoID presetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E56E token=0x600E56E RVA=0xCC17E0");
    }

    [Token(Token = "0x600E56F")]
    [Address(RVA = "0xCC19E0", Offset = "0xCC03E0", VA = "0x180CC19E0")]
    public void SearchBuildOnRagfair(BuildItemSearchValue buildSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E56F token=0x600E56F RVA=0xCC19E0");
    }

    [Token(Token = "0x600E570")]
    [Address(RVA = "0xCC1B30", Offset = "0xCC0530", VA = "0x180CC1B30")]
    public static Option<Item> TryFindPresetSource(Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E570 token=0x600E570 RVA=0xCC1B30");
    }

    [Token(Token = "0x600E571")]
    [Address(RVA = "0xCC1ED0", Offset = "0xCC08D0", VA = "0x180CC1ED0")]
    public static string GetCaliberName(string caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E571 token=0x600E571 RVA=0xCC1ED0");
    }
}
