// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x20021E6")]
public abstract class FinalConditionChecks
{
    [Token(Token = "0x20021E7")]
    private sealed class TempConditional : IConditional, IDisposable
    {
        [Serializable]
        [Token(Token = "0x20021E8")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400C34A")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400C34B")]
            [FieldOffset(Offset = "0x8")]
            public static Func<KeyValuePair<EQuestStatus, ConditionCollection>, IEnumerable<Condition>> _003C_003E9__35_0;

            [Token(Token = "0x400C34C")]
            [FieldOffset(Offset = "0x10")]
            public static Func<KeyValuePair<EQuestStatus, ConditionCollection>, IEnumerable<Condition>> _003C_003E9__36_0;

            [Token(Token = "0x400C34D")]
            [FieldOffset(Offset = "0x18")]
            public static Func<Condition, IEnumerable<Condition>> _003C_003E9__36_1;

            [Token(Token = "0x600DACB")]
            [Address(RVA = "0xBD87D0", Offset = "0xBD71D0", VA = "0x180BD87D0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DACB token=0x600DACB RVA=0xBD87D0");
            }

            [Token(Token = "0x600DACC")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DACC token=0x600DACC RVA=0x6C2000");
            }

            [Token(Token = "0x600DACD")]
            [Address(RVA = "0xBD8870", Offset = "0xBD7270", VA = "0x180BD8870")]
            internal IEnumerable<Condition> _003CGetCondition_003Eb__35_0(KeyValuePair<EQuestStatus, ConditionCollection> collection)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DACD token=0x600DACD RVA=0xBD8870");
            }

            [Token(Token = "0x600DACE")]
            [Address(RVA = "0xBD88B0", Offset = "0xBD72B0", VA = "0x180BD88B0")]
            internal IEnumerable<Condition> _003CGetVisibilityCondition_003Eb__36_0(
                KeyValuePair<EQuestStatus, ConditionCollection> collection
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DACE token=0x600DACE RVA=0xBD88B0");
            }

            [Token(Token = "0x600DACF")]
            [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
            internal IEnumerable<Condition> _003CGetVisibilityCondition_003Eb__36_1(Condition x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DACF token=0x600DACF RVA=0x76A280");
            }
        }

        [Token(Token = "0x20021E9")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass35_0
        {
            [Token(Token = "0x400C34E")]
            [FieldOffset(Offset = "0x10")]
            public MongoID conditionId;

            [Token(Token = "0x600DAD0")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass35_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD0 token=0x600DAD0 RVA=0x6C2000");
            }

            [Token(Token = "0x600DAD1")]
            [Address(RVA = "0xBD88F0", Offset = "0xBD72F0", VA = "0x180BD88F0")]
            internal bool _003CGetCondition_003Eb__1(Condition cond)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD1 token=0x600DAD1 RVA=0xBD88F0");
            }
        }

        [Token(Token = "0x20021EA")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass36_0
        {
            [Token(Token = "0x400C34F")]
            [FieldOffset(Offset = "0x10")]
            public MongoID conditionId;

            [Token(Token = "0x600DAD2")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass36_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD2 token=0x600DAD2 RVA=0x6C2000");
            }

            [Token(Token = "0x600DAD3")]
            [Address(RVA = "0xBD89E0", Offset = "0xBD73E0", VA = "0x180BD89E0")]
            internal bool _003CGetVisibilityCondition_003Eb__2(Condition cond)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD3 token=0x600DAD3 RVA=0xBD89E0");
            }
        }

        [Token(Token = "0x400C342")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly string Id__BackingField;

        [Token(Token = "0x400C343")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly ConditionsDict Conditions__BackingField;

        [Token(Token = "0x400C344")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private readonly ConditionCounterManager ConditionCountersManager__BackingField;

        [Token(Token = "0x400C345")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private readonly Dictionary<Condition, ConditionProgressChecker> ProgressCheckers__BackingField;

        [Token(Token = "0x400C346")]
        [FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private readonly CompletedConditionsCollection CompletedConditions__BackingField;

        [Token(Token = "0x400C347")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private EQuestStatus QuestStatus__BackingField;

        [Token(Token = "0x400C348")]
        [FieldOffset(Offset = "0x3C")]
        [CompilerGenerated]
        private readonly bool InstantComplete__BackingField;

        [Token(Token = "0x400C349")]
        [FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private readonly Profile Profile__BackingField;

        [Token(Token = "0x17001F26")]
        public string Id
        {
            [Token(Token = "0x600DAB6")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600DAB6 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Id__BackingField;
            }
        }

        [Token(Token = "0x17001F27")]
        public ConditionsDict Conditions
        {
            [Token(Token = "0x600DAB7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600DAB7 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Conditions__BackingField;
            }
        }

        [Token(Token = "0x17001F28")]
        public ConditionCounterManager ConditionCountersManager
        {
            [Token(Token = "0x600DAB8")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600DAB8 nativeRVA=0x710A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ConditionCountersManager__BackingField;
            }
        }

        [Token(Token = "0x17001F29")]
        public Dictionary<Condition, ConditionProgressChecker> ProgressCheckers
        {
            [Token(Token = "0x600DAB9")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "7")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600DAB9 nativeRVA=0x7246A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ProgressCheckers__BackingField;
            }
        }

        [Token(Token = "0x17001F2A")]
        public CompletedConditionsCollection CompletedConditions
        {
            [Token(Token = "0x600DABA")]
            [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "8")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600DABA nativeRVA=0x78C440.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CompletedConditions__BackingField;
            }
        }

        [Token(Token = "0x17001F2B")]
        public EQuestStatus QuestStatus
        {
            [Token(Token = "0x600DABB")]
            [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70", Slot = "9")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600DABB nativeRVA=0x871A70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.QuestStatus__BackingField;
            }
            [Token(Token = "0x600DABC")]
            [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600DABC nativeRVA=0x7C4DB0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.QuestStatus__BackingField = value;
            }
        }

        [Token(Token = "0x17001F2C")]
        public bool InstantComplete
        {
            [Token(Token = "0x600DABD")]
            [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00", Slot = "12")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600DABD nativeRVA=0xBD7B00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.InstantComplete__BackingField;
            }
        }

        [Token(Token = "0x17001F2D")]
        public EQuestStatus[] CurrentStatusTransitions
        {
            [Token(Token = "0x600DABF")]
            [Address(RVA = "0xBD7B20", Offset = "0xBD6520", VA = "0x180BD7B20", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DABF token=0x600DABF RVA=0xBD7B20"); }
        }

        [Token(Token = "0x17001F2E")]
        public ETaskPlayerSide PlayerSide
        {
            [Token(Token = "0x600DAC0")]
            [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "11")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC0 token=0x600DAC0 RVA=0xB5B940"); }
        }

        [Token(Token = "0x17001F2F")]
        public Profile Profile
        {
            [Token(Token = "0x600DAC1")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600DAC1 nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Profile__BackingField;
            }
        }

        [Token(Token = "0x600DABE")]
        [Address(RVA = "0xBD7B10", Offset = "0xBD6510", VA = "0x180BD7B10", Slot = "13")]
        public bool IsDone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DABE token=0x600DABE RVA=0xBD7B10");
        }

        [Token(Token = "0x600DAC2")]
        [Address(RVA = "0xBD7B80", Offset = "0xBD6580", VA = "0x180BD7B80")]
        public TempConditional(string id, Profile profile, ConditionsDict conditions)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC2 token=0x600DAC2 RVA=0xBD7B80");
        }

        [Token(Token = "0x600DAC3")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0", Slot = "14")]
        public void SetStatus(EQuestStatus status, bool notify, bool fromServer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC3 token=0x600DAC3 RVA=0x7C4DB0");
        }

        [Token(Token = "0x600DAC4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
        public void CheckForStatusChange(bool fromServer, bool canFail, bool notify = true)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC4 token=0x600DAC4 RVA=0x6C2000");
        }

        [Token(Token = "0x600DAC5")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
        public bool CheckVisibilityStatus(Condition condition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC5 token=0x600DAC5 RVA=0x746A10");
        }

        [Token(Token = "0x600DAC6")]
        [Address(RVA = "0xBD7EC0", Offset = "0xBD68C0", VA = "0x180BD7EC0", Slot = "17")]
        public void DisconnectConditions()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC6 token=0x600DAC6 RVA=0xBD7EC0");
        }

        [Token(Token = "0x600DAC7")]
        [Address(RVA = "0xBD80F0", Offset = "0xBD6AF0", VA = "0x180BD80F0", Slot = "18")]
        [CanBeNull]
        public Condition GetCondition(MongoID conditionId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC7 token=0x600DAC7 RVA=0xBD80F0");
        }

        [Token(Token = "0x600DAC8")]
        [Address(RVA = "0xBD8380", Offset = "0xBD6D80", VA = "0x180BD8380", Slot = "19")]
        [CanBeNull]
        public Condition GetVisibilityCondition(MongoID conditionId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC8 token=0x600DAC8 RVA=0xBD8380");
        }

        [Token(Token = "0x600DAC9")]
        [Address(RVA = "0xBD8740", Offset = "0xBD7140", VA = "0x180BD8740", Slot = "20")]
        public bool IsConditionDone(Condition condition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAC9 token=0x600DAC9 RVA=0xBD8740");
        }

        [Token(Token = "0x600DACA")]
        [Address(RVA = "0xBD87C0", Offset = "0xBD71C0", VA = "0x180BD87C0", Slot = "21")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DACA token=0x600DACA RVA=0xBD87C0");
        }
    }

    [Token(Token = "0x20021EB")]
    private sealed class EndingConditionsConnectors : ConditionsConnectorsManager<TempConditional>, IDisposable
    {
        [Token(Token = "0x600DAD4")]
        [Address(RVA = "0xBD8AD0", Offset = "0xBD74D0", VA = "0x180BD8AD0")]
        public EndingConditionsConnectors(Profile profile, InventoryController inventoryController, QuestBook questBook)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD4 token=0x600DAD4 RVA=0xBD8AD0");
        }

        [Token(Token = "0x600DAD5")]
        [Address(RVA = "0xBD8B50", Offset = "0xBD7550", VA = "0x180BD8B50", Slot = "4")]
        public override EPlayerItems GetPlayerItemSource(ConditionItem condition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD5 token=0x600DAD5 RVA=0xBD8B50");
        }

        [Token(Token = "0x600DAD6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public override void SetConditionCurrentValue(
            Profile profile,
            TempConditional conditional,
            Condition condition,
            double value,
            bool notify = true
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD6 token=0x600DAD6 RVA=0x6C2000");
        }

        [Token(Token = "0x600DAD7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD7 token=0x600DAD7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x600DAB2")]
    [Address(RVA = "0xBD6F50", Offset = "0xBD5950", VA = "0x180BD6F50")]
    public static bool TryParseEndingType(IPlayerProfileDataContainer profile, FinalsResponse finalsResponse, out EFinalType finalType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAB2 token=0x600DAB2 RVA=0xBD6F50");
    }

    [Token(Token = "0x600DAB3")]
    [Address(RVA = "0xBD70D0", Offset = "0xBD5AD0", VA = "0x180BD70D0")]
    private static bool TryParseEndingType(string endingId, FinalsResponse finalsResponse, out EFinalType finalType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAB3 token=0x600DAB3 RVA=0xBD70D0");
    }

    [Token(Token = "0x600DAB4")]
    [Address(RVA = "0xBD7320", Offset = "0xBD5D20", VA = "0x180BD7320")]
    public static bool TryGetEnding(
        IEftSession session,
        Profile profile,
        InventoryController inventoryController,
        QuestBook questBook,
        out EndingElement ending,
        out EFinalType finalType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAB4 token=0x600DAB4 RVA=0xBD7320");
    }

    [Token(Token = "0x600DAB5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected FinalConditionChecks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAB5 token=0x600DAB5 RVA=0x6C2000");
    }
}
