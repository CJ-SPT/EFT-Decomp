// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Builds;

[Token(Token = "0x200245B")]
public sealed class MagPreset : IBuild
{
    [Token(Token = "0x200245C")]
    private sealed class NotEnoughAmmoError : InventoryError
    {
        [Token(Token = "0x400CE21")]
        private const string MAG_PRESET_MISSING_ITEMS_NOTIFICATION = "MagPreset/Error/ContainsMissingItems";

        [Token(Token = "0x400CE22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly IReadOnlyDictionary<MongoID, int> _missingAmmo;

        [Token(Token = "0x400CE23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private string _localizedDescription;

        [Token(Token = "0x600E5A9")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public NotEnoughAmmoError(IReadOnlyDictionary<MongoID, int> missingAmmo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A9 token=0x600E5A9 RVA=0xCC7F00");
        }

        [Token(Token = "0x600E5AA")]
        [Address(RVA = "0xCC7FA0", Offset = "0xCC69A0", VA = "0x180CC7FA0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5AA token=0x600E5AA RVA=0xCC7FA0");
        }

        [Token(Token = "0x600E5AB")]
        [Address(RVA = "0xCC8010", Offset = "0xCC6A10", VA = "0x180CC8010")]
        private string CreateLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5AB token=0x600E5AB RVA=0xCC8010");
        }
    }

    [Token(Token = "0x200245D")]
    private sealed class InvalidPresetNameError : InventoryError
    {
        [Token(Token = "0x400CE24")]
        private const string INVALID_MAG_PRESET_NAME_NOTIFICATION = "MagPreset/InvalidName{0}";

        [Token(Token = "0x400CE25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly string _name;

        [Token(Token = "0x600E5AC")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public InvalidPresetNameError(string name)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5AC token=0x600E5AC RVA=0xCC7F00");
        }

        [Token(Token = "0x600E5AD")]
        [Address(RVA = "0xCC84E0", Offset = "0xCC6EE0", VA = "0x180CC84E0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5AD token=0x600E5AD RVA=0xCC84E0");
        }
    }

    [Token(Token = "0x200245E")]
    public sealed class MagPresetItem
    {
        [Token(Token = "0x400CE26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action m_OnCountChanged;

        [Token(Token = "0x400CE27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("TemplateId")]
        public readonly MongoID TemplateId;

        [Token(Token = "0x400CE28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private ushort Count__BackingField;

        [Token(Token = "0x17002138")]
        [JsonProperty("Count")]
        public ushort Count
        {
            [Token(Token = "0x600E5B0")]
            [Address(RVA = "0xCC8780", Offset = "0xCC7180", VA = "0x180CC8780")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600E5B0 nativeRVA=0xCC8780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Count__BackingField;
            }
            [Token(Token = "0x600E5B1")]
            [Address(RVA = "0xCC8790", Offset = "0xCC7190", VA = "0x180CC8790")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B1 token=0x600E5B1 RVA=0xCC8790"); }
        }

        [Token(Token = "0x14000298")]
        public event Action OnCountChanged
        {
            [Token(Token = "0x600E5AE")]
            [Address(RVA = "0xCC85A0", Offset = "0xCC6FA0", VA = "0x180CC85A0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5AE token=0x600E5AE RVA=0xCC85A0"); }
            [Token(Token = "0x600E5AF")]
            [Address(RVA = "0xCC8690", Offset = "0xCC7090", VA = "0x180CC8690")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5AF token=0x600E5AF RVA=0xCC8690"); }
        }

        [Token(Token = "0x600E5B2")]
        [Address(RVA = "0xCC87A0", Offset = "0xCC71A0", VA = "0x180CC87A0")]
        [JsonConstructor]
        public MagPresetItem([JsonProperty("TemplateId")] MongoID templateId, [JsonProperty("Count")] ushort count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B2 token=0x600E5B2 RVA=0xCC87A0");
        }

        [Token(Token = "0x600E5B3")]
        [Address(RVA = "0xCC8810", Offset = "0xCC7210", VA = "0x180CC8810")]
        public void SetCount(int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B3 token=0x600E5B3 RVA=0xCC8810");
        }

        [Token(Token = "0x600E5B4")]
        [Address(RVA = "0xCC8850", Offset = "0xCC7250", VA = "0x180CC8850")]
        public bool TryMerge(MagPresetItem anotherItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B4 token=0x600E5B4 RVA=0xCC8850");
        }

        [Token(Token = "0x600E5B5")]
        [Address(RVA = "0xCC8970", Offset = "0xCC7370", VA = "0x180CC8970")]
        public MagPresetItem Clone(int maxCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B5 token=0x600E5B5 RVA=0xCC8970");
        }

        [Token(Token = "0x600E5B6")]
        [Address(RVA = "0xCC8A60", Offset = "0xCC7460", VA = "0x180CC8A60")]
        public bool Equivalent(MagPresetItem anotherItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B6 token=0x600E5B6 RVA=0xCC8A60");
        }
    }

    [Token(Token = "0x200245F")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400CE29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<CompoundItem, IEnumerable<Item>> _003C0_003E__GetNotMergedItems;
    }

    [Serializable]
    [Token(Token = "0x2002460")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CE2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CE2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<MagPresetItem, bool> _003C_003E9__55_0;

        [Token(Token = "0x400CE2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<MongoID, int>, MongoID> _003C_003E9__56_0;

        [Token(Token = "0x400CE2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<MongoID, int>, int> _003C_003E9__56_1;

        [Token(Token = "0x400CE2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Magazine, IEnumerable<Item>> _003C_003E9__63_0;

        [Token(Token = "0x600E5B7")]
        [Address(RVA = "0xCC8B60", Offset = "0xCC7560", VA = "0x180CC8B60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B7 token=0x600E5B7 RVA=0xCC8B60");
        }

        [Token(Token = "0x600E5B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B8 token=0x600E5B8 RVA=0x6C2000");
        }

        [Token(Token = "0x600E5B9")]
        [Address(RVA = "0xAB4B60", Offset = "0xAB3560", VA = "0x180AB4B60")]
        internal bool _003COnDeserialized_003Eb__55_0(MagPresetItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5B9 token=0x600E5B9 RVA=0xAB4B60");
        }

        [Token(Token = "0x600E5BA")]
        [Address(RVA = "0xCC8C00", Offset = "0xCC7600", VA = "0x180CC8C00")]
        internal MongoID _003CApply_003Eb__56_0(KeyValuePair<MongoID, int> itemData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5BA token=0x600E5BA RVA=0xCC8C00");
        }

        [Token(Token = "0x600E5BB")]
        [Address(RVA = "0xCC8C50", Offset = "0xCC7650", VA = "0x180CC8C50")]
        internal int _003CApply_003Eb__56_1(KeyValuePair<MongoID, int> itemData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5BB token=0x600E5BB RVA=0xCC8C50");
        }

        [Token(Token = "0x600E5BC")]
        [Address(RVA = "0xCC8C90", Offset = "0xCC7690", VA = "0x180CC8C90")]
        internal IEnumerable<Item> _003CFindAmmo_003Eb__63_0(Magazine mag)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5BC token=0x600E5BC RVA=0xCC8C90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002461")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass65_0
    {
        [Token(Token = "0x400CE2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int freeSpace;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002462")]
    [CompilerGenerated]
    private struct _003CApply_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x400CE30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CE31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Option> _003C_003Et__builder;

        [Token(Token = "0x400CE32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryController inventoryController;

        [Token(Token = "0x400CE33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IReadOnlyCollection<Magazine> magazines;

        [Token(Token = "0x400CE34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public MagPreset _003C_003E4__this;

        [Token(Token = "0x400CE35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<IOperationResult> _003CoperationResults_003E5__2;

        [Token(Token = "0x400CE36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Error _003Cerror_003E5__3;

        [Token(Token = "0x400CE37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<IOperationResult>.Enumerator _003C_003E7__wrap3;

        [Token(Token = "0x400CE38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E5BD")]
        [Address(RVA = "0xCC8CC0", Offset = "0xCC76C0", VA = "0x180CC8CC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5BD token=0x600E5BD RVA=0xCC8CC0");
        }

        [Token(Token = "0x600E5BE")]
        [Address(RVA = "0xCCA8B0", Offset = "0xCC92B0", VA = "0x180CCA8B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5BE token=0x600E5BE RVA=0xCCA8B0");
        }
    }

    [Token(Token = "0x2002463")]
    [CompilerGenerated]
    private sealed class _003Cget_Bottom_003Ed__38
        : IEnumerable<MagPresetItem>,
            IEnumerable,
            IEnumerator<MagPresetItem>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400CE39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400CE3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private MagPresetItem _003C_003E2__current;

        [Token(Token = "0x400CE3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400CE3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagPreset _003C_003E4__this;

        [Token(Token = "0x400CE3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x17002139")]
        private MagPresetItem System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EBuilds_002EMagPreset_002EMagPresetItem_003E_002ECurrent
        {
            [Token(Token = "0x600E5C2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C2 token=0x600E5C2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700213A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600E5C4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C4 token=0x600E5C4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600E5BF")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Bottom_003Ed__38(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5BF token=0x600E5BF RVA=0x76B320");
        }

        [Token(Token = "0x600E5C0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C0 token=0x600E5C0 RVA=0x6C2000");
        }

        [Token(Token = "0x600E5C1")]
        [Address(RVA = "0xCCA920", Offset = "0xCC9320", VA = "0x180CCA920", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C1 token=0x600E5C1 RVA=0xCCA920");
        }

        [Token(Token = "0x600E5C3")]
        [Address(RVA = "0xCCA9F0", Offset = "0xCC93F0", VA = "0x180CCA9F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C3 token=0x600E5C3 RVA=0xCCA9F0");
        }

        [Token(Token = "0x600E5C5")]
        [Address(RVA = "0xCCAA30", Offset = "0xCC9430", VA = "0x180CCAA30", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<MagPresetItem> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EBuilds_002EMagPreset_002EMagPresetItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C5 token=0x600E5C5 RVA=0xCCAA30");
        }

        [Token(Token = "0x600E5C6")]
        [Address(RVA = "0xCCAA30", Offset = "0xCC9430", VA = "0x180CCAA30", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C6 token=0x600E5C6 RVA=0xCCAA30");
        }
    }

    [Token(Token = "0x2002464")]
    [CompilerGenerated]
    private sealed class _003Cget_Loop_003Ed__40
        : IEnumerable<MagPresetItem>,
            IEnumerable,
            IEnumerator<MagPresetItem>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400CE3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400CE3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private MagPresetItem _003C_003E2__current;

        [Token(Token = "0x400CE40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400CE41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagPreset _003C_003E4__this;

        [Token(Token = "0x400CE42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x1700213B")]
        private MagPresetItem System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EBuilds_002EMagPreset_002EMagPresetItem_003E_002ECurrent
        {
            [Token(Token = "0x600E5CA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5CA token=0x600E5CA RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700213C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600E5CC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5CC token=0x600E5CC RVA=0x765DD0"); }
        }

        [Token(Token = "0x600E5C7")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Loop_003Ed__40(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C7 token=0x600E5C7 RVA=0x76B320");
        }

        [Token(Token = "0x600E5C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C8 token=0x600E5C8 RVA=0x6C2000");
        }

        [Token(Token = "0x600E5C9")]
        [Address(RVA = "0xCCAB00", Offset = "0xCC9500", VA = "0x180CCAB00", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5C9 token=0x600E5C9 RVA=0xCCAB00");
        }

        [Token(Token = "0x600E5CB")]
        [Address(RVA = "0xCCABE0", Offset = "0xCC95E0", VA = "0x180CCABE0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5CB token=0x600E5CB RVA=0xCCABE0");
        }

        [Token(Token = "0x600E5CD")]
        [Address(RVA = "0xCCAC20", Offset = "0xCC9620", VA = "0x180CCAC20", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<MagPresetItem> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EBuilds_002EMagPreset_002EMagPresetItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5CD token=0x600E5CD RVA=0xCCAC20");
        }

        [Token(Token = "0x600E5CE")]
        [Address(RVA = "0xCCAC20", Offset = "0xCC9620", VA = "0x180CCAC20", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5CE token=0x600E5CE RVA=0xCCAC20");
        }
    }

    [Token(Token = "0x2002465")]
    [CompilerGenerated]
    private sealed class _003Cget_Top_003Ed__42
        : IEnumerable<MagPresetItem>,
            IEnumerable,
            IEnumerator<MagPresetItem>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400CE43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400CE44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private MagPresetItem _003C_003E2__current;

        [Token(Token = "0x400CE45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400CE46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagPreset _003C_003E4__this;

        [Token(Token = "0x400CE47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x1700213D")]
        private MagPresetItem System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EBuilds_002EMagPreset_002EMagPresetItem_003E_002ECurrent
        {
            [Token(Token = "0x600E5D2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D2 token=0x600E5D2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700213E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600E5D4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D4 token=0x600E5D4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600E5CF")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Top_003Ed__42(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5CF token=0x600E5CF RVA=0x76B320");
        }

        [Token(Token = "0x600E5D0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D0 token=0x600E5D0 RVA=0x6C2000");
        }

        [Token(Token = "0x600E5D1")]
        [Address(RVA = "0xCCACF0", Offset = "0xCC96F0", VA = "0x180CCACF0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D1 token=0x600E5D1 RVA=0xCCACF0");
        }

        [Token(Token = "0x600E5D3")]
        [Address(RVA = "0xCCADD0", Offset = "0xCC97D0", VA = "0x180CCADD0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D3 token=0x600E5D3 RVA=0xCCADD0");
        }

        [Token(Token = "0x600E5D5")]
        [Address(RVA = "0xCCAE10", Offset = "0xCC9810", VA = "0x180CCAE10", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<MagPresetItem> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EBuilds_002EMagPreset_002EMagPresetItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D5 token=0x600E5D5 RVA=0xCCAE10");
        }

        [Token(Token = "0x600E5D6")]
        [Address(RVA = "0xCCAE10", Offset = "0xCC9810", VA = "0x180CCAE10", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D6 token=0x600E5D6 RVA=0xCCAE10");
        }
    }

    [Token(Token = "0x400CE10")]
    public const int MAX_ITEMS_COUNT = 5;

    [Token(Token = "0x400CE11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly RangeInt NameLengthRange;

    [Token(Token = "0x400CE12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<int> m_OnItemChanged;

    [Token(Token = "0x400CE13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m_OnNameChanged;

    [Token(Token = "0x400CE14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnCaliberChanged;

    [Token(Token = "0x400CE15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnCompositionChanged;

    [Token(Token = "0x400CE16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly MongoID Id__BackingField;

    [Token(Token = "0x400CE17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private string Name__BackingField;

    [Token(Token = "0x400CE18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private string Caliber__BackingField;

    [Token(Token = "0x400CE19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private EEquipmentBuildType BuildType__BackingField;

    [Token(Token = "0x400CE1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private MagPresetItem[] _items;

    [Token(Token = "0x400CE1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private int _topCount;

    [Token(Token = "0x400CE1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private int _bottomCount;

    [Token(Token = "0x400CE1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly List<CompoundItem> _userContainers;

    [Token(Token = "0x400CE1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly Dictionary<MongoID, int> _itemsTotal;

    [Token(Token = "0x400CE1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly Dictionary<MongoID, List<Item>> _userItems;

    [Token(Token = "0x400CE20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static readonly List<MagPresetItem> _magTemplate;

    [Token(Token = "0x1700212E")]
    [JsonProperty("Id")]
    public MongoID Id
    {
        [Token(Token = "0x600E589")]
        [Address(RVA = "0xCC4090", Offset = "0xCC2A90", VA = "0x180CC4090", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E589 token=0x600E589 RVA=0xCC4090"); }
    }

    [Token(Token = "0x1700212F")]
    [JsonProperty("Name")]
    public string Name
    {
        [Token(Token = "0x600E58A")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E58A nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name__BackingField;
        }
        [Token(Token = "0x600E58B")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E58B token=0x600E58B RVA=0x718790"); }
    }

    [Token(Token = "0x17002130")]
    [JsonProperty("Caliber")]
    public string Caliber
    {
        [Token(Token = "0x600E58C")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E58C nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Caliber__BackingField;
        }
        [Token(Token = "0x600E58D")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E58D token=0x600E58D RVA=0x7226F0"); }
    }

    [Token(Token = "0x17002131")]
    [JsonIgnore]
    public EEquipmentBuildType BuildType
    {
        [Token(Token = "0x600E58E")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E58E nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BuildType__BackingField;
        }
        [Token(Token = "0x600E58F")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E58F nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BuildType__BackingField = value;
        }
    }

    [Token(Token = "0x17002132")]
    [JsonProperty("Items")]
    public IReadOnlyList<MagPresetItem> Items
    {
        [Token(Token = "0x600E590")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E590 token=0x600E590 RVA=0x7227C0"); }
    }

    [Token(Token = "0x17002133")]
    [JsonIgnore]
    public IEnumerable<MagPresetItem> Bottom
    {
        [Token(Token = "0x600E591")]
        [Address(RVA = "0xCC40C0", Offset = "0xCC2AC0", VA = "0x180CC40C0")]
        [IteratorStateMachine(typeof(_003Cget_Bottom_003Ed__38))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E591 token=0x600E591 RVA=0xCC40C0"); }
    }

    [Token(Token = "0x17002134")]
    [JsonIgnore]
    public IEnumerable<MagPresetItem> Loop
    {
        [Token(Token = "0x600E592")]
        [Address(RVA = "0xCC4170", Offset = "0xCC2B70", VA = "0x180CC4170")]
        [IteratorStateMachine(typeof(_003Cget_Loop_003Ed__40))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E592 token=0x600E592 RVA=0xCC4170"); }
    }

    [Token(Token = "0x17002135")]
    [JsonIgnore]
    public IEnumerable<MagPresetItem> Top
    {
        [Token(Token = "0x600E593")]
        [Address(RVA = "0xCC4220", Offset = "0xCC2C20", VA = "0x180CC4220")]
        [IteratorStateMachine(typeof(_003Cget_Top_003Ed__42))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E593 token=0x600E593 RVA=0xCC4220"); }
    }

    [Token(Token = "0x17002136")]
    [JsonProperty("TopCount")]
    public int TopCount
    {
        [Token(Token = "0x600E594")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        get
        {
            // Reimplemented token=0x0600E594 nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._topCount;
        }
        [Token(Token = "0x600E595")]
        [Address(RVA = "0xCC42D0", Offset = "0xCC2CD0", VA = "0x180CC42D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E595 token=0x600E595 RVA=0xCC42D0"); }
    }

    [Token(Token = "0x17002137")]
    [JsonProperty("BottomCount")]
    public int BottomCount
    {
        [Token(Token = "0x600E596")]
        [Address(RVA = "0xCC4400", Offset = "0xCC2E00", VA = "0x180CC4400")]
        get
        {
            // Reimplemented token=0x0600E596 nativeRVA=0xCC4400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bottomCount;
        }
        [Token(Token = "0x600E597")]
        [Address(RVA = "0xCC4410", Offset = "0xCC2E10", VA = "0x180CC4410")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E597 token=0x600E597 RVA=0xCC4410"); }
    }

    [Token(Token = "0x14000294")]
    public event Action<int> OnItemChanged
    {
        [Token(Token = "0x600E581")]
        [Address(RVA = "0xCC38D0", Offset = "0xCC22D0", VA = "0x180CC38D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E581 token=0x600E581 RVA=0xCC38D0"); }
        [Token(Token = "0x600E582")]
        [Address(RVA = "0xCC39E0", Offset = "0xCC23E0", VA = "0x180CC39E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E582 token=0x600E582 RVA=0xCC39E0"); }
    }

    [Token(Token = "0x14000295")]
    public event Action OnNameChanged
    {
        [Token(Token = "0x600E583")]
        [Address(RVA = "0xCC3AF0", Offset = "0xCC24F0", VA = "0x180CC3AF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E583 token=0x600E583 RVA=0xCC3AF0"); }
        [Token(Token = "0x600E584")]
        [Address(RVA = "0xCC3BE0", Offset = "0xCC25E0", VA = "0x180CC3BE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E584 token=0x600E584 RVA=0xCC3BE0"); }
    }

    [Token(Token = "0x14000296")]
    public event Action OnCaliberChanged
    {
        [Token(Token = "0x600E585")]
        [Address(RVA = "0xCC3CD0", Offset = "0xCC26D0", VA = "0x180CC3CD0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E585 token=0x600E585 RVA=0xCC3CD0"); }
        [Token(Token = "0x600E586")]
        [Address(RVA = "0xCC3DC0", Offset = "0xCC27C0", VA = "0x180CC3DC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E586 token=0x600E586 RVA=0xCC3DC0"); }
    }

    [Token(Token = "0x14000297")]
    public event Action OnCompositionChanged
    {
        [Token(Token = "0x600E587")]
        [Address(RVA = "0xCC3EB0", Offset = "0xCC28B0", VA = "0x180CC3EB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E587 token=0x600E587 RVA=0xCC3EB0"); }
        [Token(Token = "0x600E588")]
        [Address(RVA = "0xCC3FA0", Offset = "0xCC29A0", VA = "0x180CC3FA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E588 token=0x600E588 RVA=0xCC3FA0"); }
    }

    [Token(Token = "0x600E598")]
    [Address(RVA = "0xCC4540", Offset = "0xCC2F40", VA = "0x180CC4540")]
    public MagPreset(MongoID id, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E598 token=0x600E598 RVA=0xCC4540");
    }

    [Token(Token = "0x600E599")]
    [Address(RVA = "0xCC4770", Offset = "0xCC3170", VA = "0x180CC4770")]
    [JsonConstructor]
    private MagPreset(
        [JsonProperty("Id")] MongoID id,
        [JsonProperty("Name")] string name,
        [JsonProperty("Caliber")] string caliber,
        [JsonProperty("BuildType")] EEquipmentBuildType buildType,
        [JsonProperty("Items")] MagPresetItem[] items
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E599 token=0x600E599 RVA=0xCC4770");
    }

    [Token(Token = "0x600E59A")]
    [Address(RVA = "0xCC48F0", Offset = "0xCC32F0", VA = "0x180CC48F0")]
    public void SetItem(AmmoTemplate template, ushort count, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E59A token=0x600E59A RVA=0xCC48F0");
    }

    [Token(Token = "0x600E59B")]
    [Address(RVA = "0xCC4BE0", Offset = "0xCC35E0", VA = "0x180CC4BE0")]
    public void RemoveItem(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E59B token=0x600E59B RVA=0xCC4BE0");
    }

    [Token(Token = "0x600E59C")]
    [Address(RVA = "0xCC4CB0", Offset = "0xCC36B0", VA = "0x180CC4CB0")]
    public void SetCaliber(string caliber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E59C token=0x600E59C RVA=0xCC4CB0");
    }

    [Token(Token = "0x600E59D")]
    [Address(RVA = "0xCC4DA0", Offset = "0xCC37A0", VA = "0x180CC4DA0")]
    public Option SetName(string name, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E59D token=0x600E59D RVA=0xCC4DA0");
    }

    [Token(Token = "0x600E59E")]
    [Address(RVA = "0xCC50A0", Offset = "0xCC3AA0", VA = "0x180CC50A0")]
    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E59E token=0x600E59E RVA=0xCC50A0");
    }

    [Token(Token = "0x600E59F")]
    [Address(RVA = "0xCC5630", Offset = "0xCC4030", VA = "0x180CC5630")]
    [AsyncStateMachine(typeof(_003CApply_003Ed__56))]
    public Task<Option> Apply(IReadOnlyCollection<Magazine> magazines, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E59F token=0x600E59F RVA=0xCC5630");
    }

    [Token(Token = "0x600E5A0")]
    [Address(RVA = "0xCC5890", Offset = "0xCC4290", VA = "0x180CC5890")]
    public IReadOnlyDictionary<MongoID, int> FindMissingItems(IReadOnlyCollection<Magazine> magazines, Inventory inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A0 token=0x600E5A0 RVA=0xCC5890");
    }

    [Token(Token = "0x600E5A1")]
    [Address(RVA = "0xCC5930", Offset = "0xCC4330", VA = "0x180CC5930")]
    private IEnumerable<MagPresetItem> GetMagTemplate(Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A1 token=0x600E5A1 RVA=0xCC5930");
    }

    [Token(Token = "0x600E5A2")]
    [Address(RVA = "0xCC5940", Offset = "0xCC4340", VA = "0x180CC5940")]
    private static List<CompoundItem> GetUserContainers(Inventory inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A2 token=0x600E5A2 RVA=0xCC5940");
    }

    [Token(Token = "0x600E5A3")]
    [Address(RVA = "0xCC5B30", Offset = "0xCC4530", VA = "0x180CC5B30")]
    private Dictionary<MongoID, List<Item>> FindAmmo(
        IEnumerable<Magazine> magazines,
        IEnumerable<CompoundItem> containers,
        out Dictionary<MongoID, int> missingItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A3 token=0x600E5A3 RVA=0xCC5B30");
    }

    [Token(Token = "0x600E5A4")]
    [Address(RVA = "0xCC6D80", Offset = "0xCC5780", VA = "0x180CC6D80")]
    private List<MagPresetItem> GetMagTemplateReference(Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A4 token=0x600E5A4 RVA=0xCC6D80");
    }

    [Token(Token = "0x600E5A5")]
    [Address(RVA = "0xCC7640", Offset = "0xCC6040", VA = "0x180CC7640")]
    public bool Equivalent(MagPreset anotherPreset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A5 token=0x600E5A5 RVA=0xCC7640");
    }

    [Token(Token = "0x600E5A6")]
    [Address(RVA = "0xCC7780", Offset = "0xCC6180", VA = "0x180CC7780")]
    public MagPreset Clone([Optional] MongoID? newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A6 token=0x600E5A6 RVA=0xCC7780");
    }

    [Token(Token = "0x600E5A7")]
    [Address(RVA = "0xCC7980", Offset = "0xCC6380", VA = "0x180CC7980")]
    static MagPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A7 token=0x600E5A7 RVA=0xCC7980");
    }

    [Token(Token = "0x600E5A8")]
    [Address(RVA = "0xCC7CB0", Offset = "0xCC66B0", VA = "0x180CC7CB0")]
    [CompilerGenerated]
    private static void _003CGetMagTemplateReference_003Eg__AddTemplate_007C65_0(
        MagPresetItem presetItem,
        ref _003C_003Ec__DisplayClass65_0 P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5A8 token=0x600E5A8 RVA=0xCC7CB0");
    }
}
