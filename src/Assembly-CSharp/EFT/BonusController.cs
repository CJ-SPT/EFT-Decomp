// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001813")]
public sealed class BonusController
{
    [Token(Token = "0x2001814")]
    private sealed class BonusCollection
    {
        [Token(Token = "0x2001815")]
        [CompilerGenerated]
        private sealed class _003CToDescriptors_003Ed__14
            : IEnumerable<BonusDescriptor>,
                IEnumerable,
                IEnumerator<BonusDescriptor>,
                IEnumerator,
                IDisposable
        {
            [Token(Token = "0x40090D3")]
            [FieldOffset(Offset = "0x10")]
            private int _003C_003E1__state;

            [Token(Token = "0x40090D4")]
            [FieldOffset(Offset = "0x18")]
            private BonusDescriptor _003C_003E2__current;

            [Token(Token = "0x40090D5")]
            [FieldOffset(Offset = "0x20")]
            private int _003C_003El__initialThreadId;

            [Token(Token = "0x40090D6")]
            [FieldOffset(Offset = "0x28")]
            public BonusCollection _003C_003E4__this;

            [Token(Token = "0x40090D7")]
            [FieldOffset(Offset = "0x30")]
            private List<Bonus>.Enumerator _003C_003E7__wrap1;

            [Token(Token = "0x17001782")]
            private BonusDescriptor System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EBonusDescriptor_003E_002ECurrent
            {
                [Token(Token = "0x6009A59")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A59 token=0x6009A59 RVA=0x765DD0"); }
            }

            [Token(Token = "0x17001783")]
            private object System_002ECollections_002EIEnumerator_002ECurrent
            {
                [Token(Token = "0x6009A5B")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A5B token=0x6009A5B RVA=0x765DD0"); }
            }

            [Token(Token = "0x6009A55")]
            [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
            [DebuggerHidden]
            public _003CToDescriptors_003Ed__14(int _003C_003E1__state)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A55 token=0x6009A55 RVA=0x76B320");
            }

            [Token(Token = "0x6009A56")]
            [Address(RVA = "0x253FA20", Offset = "0x253E420", VA = "0x18253FA20", Slot = "7")]
            [DebuggerHidden]
            private void System_002EIDisposable_002EDispose()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A56 token=0x6009A56 RVA=0x253FA20");
            }

            [Token(Token = "0x6009A57")]
            [Address(RVA = "0x253FAF0", Offset = "0x253E4F0", VA = "0x18253FAF0", Slot = "8")]
            private bool MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A57 token=0x6009A57 RVA=0x253FAF0");
            }

            [Token(Token = "0x6009A58")]
            [Address(RVA = "0x253FDF0", Offset = "0x253E7F0", VA = "0x18253FDF0")]
            private void _003C_003Em__Finally1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A58 token=0x6009A58 RVA=0x253FDF0");
            }

            [Token(Token = "0x6009A5A")]
            [Address(RVA = "0x253FE40", Offset = "0x253E840", VA = "0x18253FE40", Slot = "10")]
            [DebuggerHidden]
            private void System_002ECollections_002EIEnumerator_002EReset()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A5A token=0x6009A5A RVA=0x253FE40");
            }

            [Token(Token = "0x6009A5C")]
            [Address(RVA = "0x253FE80", Offset = "0x253E880", VA = "0x18253FE80", Slot = "4")]
            [DebuggerHidden]
            private IEnumerator<BonusDescriptor> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EBonusDescriptor_003E_002EGetEnumerator()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A5C token=0x6009A5C RVA=0x253FE80");
            }

            [Token(Token = "0x6009A5D")]
            [Address(RVA = "0x253FE80", Offset = "0x253E880", VA = "0x18253FE80", Slot = "5")]
            [DebuggerHidden]
            private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A5D token=0x6009A5D RVA=0x253FE80");
            }
        }

        [Token(Token = "0x40090D1")]
        [FieldOffset(Offset = "0x10")]
        private readonly List<Bonus> _bonuses;

        [Token(Token = "0x40090D2")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Bonus Result__BackingField;

        [Token(Token = "0x17001781")]
        public Bonus Result
        {
            [Token(Token = "0x6009A49")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06009A49 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Result__BackingField;
            }
            [Token(Token = "0x6009A4A")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A4A token=0x6009A4A RVA=0x759C30"); }
        }

        [Token(Token = "0x6009A4B")]
        [Address(RVA = "0x253EF10", Offset = "0x253D910", VA = "0x18253EF10")]
        public BonusCollection(Bonus bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A4B token=0x6009A4B RVA=0x253EF10");
        }

        [Token(Token = "0x6009A4C")]
        [Address(RVA = "0x253EFE0", Offset = "0x253D9E0", VA = "0x18253EFE0")]
        public double CalculateValue(double input)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A4C token=0x6009A4C RVA=0x253EFE0");
        }

        [Token(Token = "0x6009A4D")]
        [Address(RVA = "0x253F010", Offset = "0x253DA10", VA = "0x18253F010")]
        public void Add(Bonus bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A4D token=0x6009A4D RVA=0x253F010");
        }

        [Token(Token = "0x6009A4E")]
        [Address(RVA = "0x253F120", Offset = "0x253DB20", VA = "0x18253F120")]
        public void Remove(Bonus bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A4E token=0x6009A4E RVA=0x253F120");
        }

        [Token(Token = "0x6009A4F")]
        [Address(RVA = "0x253F1C0", Offset = "0x253DBC0", VA = "0x18253F1C0")]
        private bool TryGetBonus(MongoID id, out Bonus bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A4F token=0x6009A4F RVA=0x253F1C0");
        }

        [Token(Token = "0x6009A50")]
        [Address(RVA = "0x253F460", Offset = "0x253DE60", VA = "0x18253F460")]
        public bool HasBonus()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A50 token=0x6009A50 RVA=0x253F460");
        }

        [Token(Token = "0x6009A51")]
        [Address(RVA = "0x253F4B0", Offset = "0x253DEB0", VA = "0x18253F4B0")]
        public void SetBoost(double boostValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A51 token=0x6009A51 RVA=0x253F4B0");
        }

        [Token(Token = "0x6009A52")]
        [Address(RVA = "0x253F6E0", Offset = "0x253E0E0", VA = "0x18253F6E0")]
        private void HandleBoost()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A52 token=0x6009A52 RVA=0x253F6E0");
        }

        [Token(Token = "0x6009A53")]
        [Address(RVA = "0x253F760", Offset = "0x253E160", VA = "0x18253F760")]
        private void CalculateResult()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A53 token=0x6009A53 RVA=0x253F760");
        }

        [Token(Token = "0x6009A54")]
        [Address(RVA = "0x253F970", Offset = "0x253E370", VA = "0x18253F970")]
        [IteratorStateMachine(typeof(_003CToDescriptors_003Ed__14))]
        public IEnumerable<BonusDescriptor> ToDescriptors()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A54 token=0x6009A54 RVA=0x253F970");
        }
    }

    [Serializable]
    [Token(Token = "0x2001816")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40090D8")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40090D9")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BonusCollection, IEnumerable<BonusDescriptor>> _003C_003E9__31_0;

        [Token(Token = "0x6009A5E")]
        [Address(RVA = "0x253FF50", Offset = "0x253E950", VA = "0x18253FF50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A5E token=0x6009A5E RVA=0x253FF50");
        }

        [Token(Token = "0x6009A5F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A5F token=0x6009A5F RVA=0x6C2000");
        }

        [Token(Token = "0x6009A60")]
        [Address(RVA = "0x253FFF0", Offset = "0x253E9F0", VA = "0x18253FFF0")]
        internal IEnumerable<BonusDescriptor> _003CToDescriptor_003Eb__31_0(BonusCollection bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A60 token=0x6009A60 RVA=0x253FFF0");
        }
    }

    [Token(Token = "0x2001817")]
    [CompilerGenerated]
    private sealed class _003CGetAttachedBonuses_003Ed__30 : IEnumerable<Bonus>, IEnumerable, IEnumerator<Bonus>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40090DA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40090DB")]
        [FieldOffset(Offset = "0x18")]
        private Bonus _003C_003E2__current;

        [Token(Token = "0x40090DC")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40090DD")]
        [FieldOffset(Offset = "0x28")]
        public BonusController _003C_003E4__this;

        [Token(Token = "0x40090DE")]
        [FieldOffset(Offset = "0x30")]
        private EAreaType areaType;

        [Token(Token = "0x40090DF")]
        [FieldOffset(Offset = "0x34")]
        public EAreaType _003C_003E3__areaType;

        [Token(Token = "0x40090E0")]
        [FieldOffset(Offset = "0x38")]
        private Dictionary<Enum, BonusCollection>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x17001784")]
        private Bonus System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EBonus_003E_002ECurrent
        {
            [Token(Token = "0x6009A65")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A65 token=0x6009A65 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001785")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6009A67")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A67 token=0x6009A67 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6009A61")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetAttachedBonuses_003Ed__30(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A61 token=0x6009A61 RVA=0x76B320");
        }

        [Token(Token = "0x6009A62")]
        [Address(RVA = "0x25400B0", Offset = "0x253EAB0", VA = "0x1825400B0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A62 token=0x6009A62 RVA=0x25400B0");
        }

        [Token(Token = "0x6009A63")]
        [Address(RVA = "0x2540180", Offset = "0x253EB80", VA = "0x182540180", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A63 token=0x6009A63 RVA=0x2540180");
        }

        [Token(Token = "0x6009A64")]
        [Address(RVA = "0x25405F0", Offset = "0x253EFF0", VA = "0x1825405F0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A64 token=0x6009A64 RVA=0x25405F0");
        }

        [Token(Token = "0x6009A66")]
        [Address(RVA = "0x2540640", Offset = "0x253F040", VA = "0x182540640", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A66 token=0x6009A66 RVA=0x2540640");
        }

        [Token(Token = "0x6009A68")]
        [Address(RVA = "0x2540680", Offset = "0x253F080", VA = "0x182540680", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Bonus> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EBonus_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A68 token=0x6009A68 RVA=0x2540680");
        }

        [Token(Token = "0x6009A69")]
        [Address(RVA = "0x2540680", Offset = "0x253F080", VA = "0x182540680", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A69 token=0x6009A69 RVA=0x2540680");
        }
    }

    [Token(Token = "0x2001818")]
    [CompilerGenerated]
    private sealed class _003Cget_ActiveBonuses_003Ed__15
        : IEnumerable<EBonusType>,
            IEnumerable,
            IEnumerator<EBonusType>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40090E1")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40090E2")]
        [FieldOffset(Offset = "0x14")]
        private EBonusType _003C_003E2__current;

        [Token(Token = "0x40090E3")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40090E4")]
        [FieldOffset(Offset = "0x20")]
        public BonusController _003C_003E4__this;

        [Token(Token = "0x40090E5")]
        [FieldOffset(Offset = "0x28")]
        private Dictionary<Enum, BonusCollection>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x17001786")]
        private EBonusType System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EEBonusType_003E_002ECurrent
        {
            [Token(Token = "0x6009A6E")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A6E token=0x6009A6E RVA=0x871A20"); }
        }

        [Token(Token = "0x17001787")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6009A70")]
            [Address(RVA = "0x2540D30", Offset = "0x253F730", VA = "0x182540D30", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A70 token=0x6009A70 RVA=0x2540D30"); }
        }

        [Token(Token = "0x6009A6A")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ActiveBonuses_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A6A token=0x6009A6A RVA=0x1060EB0");
        }

        [Token(Token = "0x6009A6B")]
        [Address(RVA = "0x2540760", Offset = "0x253F160", VA = "0x182540760", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A6B token=0x6009A6B RVA=0x2540760");
        }

        [Token(Token = "0x6009A6C")]
        [Address(RVA = "0x2540830", Offset = "0x253F230", VA = "0x182540830", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A6C token=0x6009A6C RVA=0x2540830");
        }

        [Token(Token = "0x6009A6D")]
        [Address(RVA = "0x2540CA0", Offset = "0x253F6A0", VA = "0x182540CA0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A6D token=0x6009A6D RVA=0x2540CA0");
        }

        [Token(Token = "0x6009A6F")]
        [Address(RVA = "0x2540CF0", Offset = "0x253F6F0", VA = "0x182540CF0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A6F token=0x6009A6F RVA=0x2540CF0");
        }

        [Token(Token = "0x6009A71")]
        [Address(RVA = "0x2540D80", Offset = "0x253F780", VA = "0x182540D80", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EBonusType> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EEBonusType_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A71 token=0x6009A71 RVA=0x2540D80");
        }

        [Token(Token = "0x6009A72")]
        [Address(RVA = "0x2540D80", Offset = "0x253F780", VA = "0x182540D80", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A72 token=0x6009A72 RVA=0x2540D80");
        }
    }

    [Token(Token = "0x40090CB")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<bool, EBonusType> m_OnBonusChanged;

    [Token(Token = "0x40090CC")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<Enum, BonusCollection> _activeBonuses;

    [Token(Token = "0x40090CD")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<Bonus> _seasonalBonuses;

    [Token(Token = "0x40090CE")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<MongoID> _seasonalBonusIds;

    [Token(Token = "0x40090CF")]
    [FieldOffset(Offset = "0x30")]
    private SkillManager _skillManager;

    [Token(Token = "0x40090D0")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private string StashTemplateId__BackingField;

    [Token(Token = "0x1700177E")]
    private float BoostValue
    {
        [Token(Token = "0x6009A33")]
        [Address(RVA = "0x253CD40", Offset = "0x253B740", VA = "0x18253CD40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A33 token=0x6009A33 RVA=0x253CD40"); }
    }

    [Token(Token = "0x1700177F")]
    [JsonIgnore]
    public string StashTemplateId
    {
        [Token(Token = "0x6009A34")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009A34 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StashTemplateId__BackingField;
        }
        [Token(Token = "0x6009A35")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A35 token=0x6009A35 RVA=0x72C160"); }
    }

    [Token(Token = "0x17001780")]
    [JsonIgnore]
    public IEnumerable<EBonusType> ActiveBonuses
    {
        [Token(Token = "0x6009A36")]
        [Address(RVA = "0x253CD80", Offset = "0x253B780", VA = "0x18253CD80")]
        [IteratorStateMachine(typeof(_003Cget_ActiveBonuses_003Ed__15))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A36 token=0x6009A36 RVA=0x253CD80"); }
    }

    [Token(Token = "0x1400019E")]
    public event Action<bool, EBonusType> OnBonusChanged
    {
        [Token(Token = "0x6009A31")]
        [Address(RVA = "0x253CB20", Offset = "0x253B520", VA = "0x18253CB20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A31 token=0x6009A31 RVA=0x253CB20"); }
        [Token(Token = "0x6009A32")]
        [Address(RVA = "0x253CC30", Offset = "0x253B630", VA = "0x18253CC30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A32 token=0x6009A32 RVA=0x253CC30"); }
    }

    [Token(Token = "0x6009A37")]
    [Address(RVA = "0x253CE30", Offset = "0x253B830", VA = "0x18253CE30")]
    public BonusController(IEnumerable<Bonus> bonuses, SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A37 token=0x6009A37 RVA=0x253CE30");
    }

    [Token(Token = "0x6009A38")]
    [Address(RVA = "0x253D310", Offset = "0x253BD10", VA = "0x18253D310")]
    private void InitSkillManager(SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A38 token=0x6009A38 RVA=0x253D310");
    }

    [Token(Token = "0x6009A39")]
    [Address(RVA = "0x253D440", Offset = "0x253BE40", VA = "0x18253D440")]
    private void SkillLevelChangedHandler(BaseSkill baseSkill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A39 token=0x6009A39 RVA=0x253D440");
    }

    [Token(Token = "0x6009A3A")]
    [Address(RVA = "0x253D470", Offset = "0x253BE70", VA = "0x18253D470")]
    private void SetBoost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A3A token=0x6009A3A RVA=0x253D470");
    }

    [Token(Token = "0x6009A3B")]
    [Address(RVA = "0x253D760", Offset = "0x253C160", VA = "0x18253D760")]
    private void HandleBonusBoost(Bonus bonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A3B token=0x6009A3B RVA=0x253D760");
    }

    [Token(Token = "0x6009A3C")]
    [Address(RVA = "0x253D830", Offset = "0x253C230", VA = "0x18253D830")]
    public void AddBonus(Bonus bonus, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A3C token=0x6009A3C RVA=0x253D830");
    }

    [Token(Token = "0x6009A3D")]
    [Address(RVA = "0x253DC40", Offset = "0x253C640", VA = "0x18253DC40")]
    public void RemoveBonus(Bonus bonus, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A3D token=0x6009A3D RVA=0x253DC40");
    }

    [Token(Token = "0x6009A3E")]
    [Address(RVA = "0x253DE20", Offset = "0x253C820", VA = "0x18253DE20")]
    public void AddSeasonalBonus(Bonus bonus, bool silent = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A3E token=0x6009A3E RVA=0x253DE20");
    }

    [Token(Token = "0x6009A3F")]
    [Address(RVA = "0x253DEF0", Offset = "0x253C8F0", VA = "0x18253DEF0")]
    public void ClearSeasonalBonuses(bool silent = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A3F token=0x6009A3F RVA=0x253DEF0");
    }

    [Token(Token = "0x6009A40")]
    [Address(RVA = "0x253E080", Offset = "0x253CA80", VA = "0x18253E080")]
    public bool HasBonus(EBonusType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A40 token=0x6009A40 RVA=0x253E080");
    }

    [Token(Token = "0x6009A41")]
    [Address(RVA = "0x253E160", Offset = "0x253CB60", VA = "0x18253E160")]
    public double Calculate(Skill skill, double input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A41 token=0x6009A41 RVA=0x253E160");
    }

    [Token(Token = "0x6009A42")]
    [Address(RVA = "0x253E220", Offset = "0x253CC20", VA = "0x18253E220")]
    public double Calculate(EBonusType type, double input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A42 token=0x6009A42 RVA=0x253E220");
    }

    [Token(Token = "0x6009A43")]
    [Address(RVA = "0x253E290", Offset = "0x253CC90", VA = "0x18253E290")]
    private double Calculate(Enum type, double input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A43 token=0x6009A43 RVA=0x253E290");
    }

    [Token(Token = "0x6009A44")]
    [Address(RVA = "0x253E340", Offset = "0x253CD40", VA = "0x18253E340")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A44 token=0x6009A44 RVA=0x253E340");
    }

    [Token(Token = "0x6009A45")]
    [Address(RVA = "0x253E980", Offset = "0x253D380", VA = "0x18253E980")]
    [IteratorStateMachine(typeof(_003CGetAttachedBonuses_003Ed__30))]
    public IEnumerable<Bonus> GetAttachedBonuses(EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A45 token=0x6009A45 RVA=0x253E980");
    }

    [Token(Token = "0x6009A46")]
    [Address(RVA = "0x253EA40", Offset = "0x253D440", VA = "0x18253EA40")]
    public BonusDescriptor[] ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A46 token=0x6009A46 RVA=0x253EA40");
    }

    [Token(Token = "0x6009A47")]
    [Address(RVA = "0x253ECF0", Offset = "0x253D6F0", VA = "0x18253ECF0")]
    public static void SetSingleton(BonusController bonusController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A47 token=0x6009A47 RVA=0x253ECF0");
    }

    [Token(Token = "0x6009A48")]
    [Address(RVA = "0x253EE90", Offset = "0x253D890", VA = "0x18253EE90")]
    [CompilerGenerated]
    private bool _003CToDescriptor_003Eb__31_1(BonusDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A48 token=0x6009A48 RVA=0x253EE90");
    }
}
