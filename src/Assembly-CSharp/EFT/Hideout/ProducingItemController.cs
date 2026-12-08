// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x2002582")]
public sealed class ProducingItemController
{
    [Token(Token = "0x2002583")]
    private sealed class ProducingProcess
    {
        [Token(Token = "0x400D350")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private double BaseProductionTime__BackingField;

        [Token(Token = "0x400D351")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private double Progress__BackingField;

        [Token(Token = "0x400D352")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private double EndTime__BackingField;

        [Token(Token = "0x400D353")]
        [FieldOffset(Offset = "0x28")]
        private double _timeLeft;

        [Token(Token = "0x400D354")]
        [FieldOffset(Offset = "0x30")]
        private bool _isInProgress;

        [Token(Token = "0x400D355")]
        [FieldOffset(Offset = "0x38")]
        private double _speedCoefficient;

        [Token(Token = "0x17002210")]
        public double BaseProductionTime
        {
            [Token(Token = "0x600EC1E")]
            [Address(RVA = "0xD45D50", Offset = "0xD44750", VA = "0x180D45D50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600EC1E nativeRVA=0xD45D50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BaseProductionTime__BackingField;
            }
            [Token(Token = "0x600EC1F")]
            [Address(RVA = "0xD45D60", Offset = "0xD44760", VA = "0x180D45D60")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x0600EC1F nativeRVA=0xD45D60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.BaseProductionTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002211")]
        public double Progress
        {
            [Token(Token = "0x600EC20")]
            [Address(RVA = "0xD45D70", Offset = "0xD44770", VA = "0x180D45D70")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600EC20 nativeRVA=0xD45D70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Progress__BackingField;
            }
            [Token(Token = "0x600EC21")]
            [Address(RVA = "0xD45D80", Offset = "0xD44780", VA = "0x180D45D80")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x0600EC21 nativeRVA=0xD45D80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Progress__BackingField = value;
            }
        }

        [Token(Token = "0x17002212")]
        public double EndTime
        {
            [Token(Token = "0x600EC22")]
            [Address(RVA = "0xD45D90", Offset = "0xD44790", VA = "0x180D45D90")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600EC22 nativeRVA=0xD45D90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.EndTime__BackingField;
            }
            [Token(Token = "0x600EC23")]
            [Address(RVA = "0xD45DA0", Offset = "0xD447A0", VA = "0x180D45DA0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600EC23 nativeRVA=0xD45DA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.EndTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002213")]
        public double TimeLeft
        {
            [Token(Token = "0x600EC24")]
            [Address(RVA = "0xD45DB0", Offset = "0xD447B0", VA = "0x180D45DB0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC24 token=0x600EC24 RVA=0xD45DB0"); }
        }

        [Token(Token = "0x17002214")]
        public bool IsInProgress
        {
            [Token(Token = "0x600EC25")]
            [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
            get
            {
                // Reimplemented token=0x0600EC25 nativeRVA=0x70EAC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isInProgress;
            }
            [Token(Token = "0x600EC26")]
            [Address(RVA = "0xD45E70", Offset = "0xD44870", VA = "0x180D45E70")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC26 token=0x600EC26 RVA=0xD45E70"); }
        }

        [Token(Token = "0x17002215")]
        public double SpeedCoefficient
        {
            [Token(Token = "0x600EC27")]
            [Address(RVA = "0x829820", Offset = "0x828220", VA = "0x180829820")]
            get
            {
                // Reimplemented token=0x0600EC27 nativeRVA=0x829820.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._speedCoefficient;
            }
            [Token(Token = "0x600EC28")]
            [Address(RVA = "0xD45EF0", Offset = "0xD448F0", VA = "0x180D45EF0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC28 token=0x600EC28 RVA=0xD45EF0"); }
        }

        [Token(Token = "0x600EC29")]
        [Address(RVA = "0xD45F80", Offset = "0xD44980", VA = "0x180D45F80")]
        public ProducingProcess(bool isInProgress, double baseProductionTime, double speedCoefficient)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC29 token=0x600EC29 RVA=0xD45F80");
        }

        [Token(Token = "0x600EC2A")]
        [Address(RVA = "0xD45FD0", Offset = "0xD449D0", VA = "0x180D45FD0")]
        public void UpdateProductionTimeAndProgressStatus()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC2A token=0x600EC2A RVA=0xD45FD0");
        }

        [Token(Token = "0x600EC2B")]
        [Address(RVA = "0xD460D0", Offset = "0xD44AD0", VA = "0x180D460D0")]
        private void UpdateEndTime()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC2B token=0x600EC2B RVA=0xD460D0");
        }
    }

    [Token(Token = "0x400D34B")]
    [FieldOffset(Offset = "0x10")]
    private readonly ProducingProcess _producingProcess;

    [Token(Token = "0x400D34C")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool ErrorChecked__BackingField;

    [Token(Token = "0x400D34D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly string SchemeId__BackingField;

    [Token(Token = "0x400D34E")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsCodeProducer__BackingField;

    [Token(Token = "0x400D34F")]
    [FieldOffset(Offset = "0x29")]
    [CompilerGenerated]
    private bool AvailableForFinish__BackingField;

    [Token(Token = "0x17002209")]
    public bool ErrorChecked
    {
        [Token(Token = "0x600EC0F")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC0F nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ErrorChecked__BackingField;
        }
        [Token(Token = "0x600EC10")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600EC10 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ErrorChecked__BackingField = value;
        }
    }

    [Token(Token = "0x1700220A")]
    public string SchemeId
    {
        [Token(Token = "0x600EC11")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC11 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SchemeId__BackingField;
        }
    }

    [Token(Token = "0x1700220B")]
    public double Progress
    {
        [Token(Token = "0x600EC12")]
        [Address(RVA = "0xD45840", Offset = "0xD44240", VA = "0x180D45840")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC12 token=0x600EC12 RVA=0xD45840"); }
    }

    [Token(Token = "0x1700220C")]
    public float EstimatedTimeLeft
    {
        [Token(Token = "0x600EC13")]
        [Address(RVA = "0xD45860", Offset = "0xD44260", VA = "0x180D45860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC13 token=0x600EC13 RVA=0xD45860"); }
    }

    [Token(Token = "0x1700220D")]
    public int EstimatedTimeInt
    {
        [Token(Token = "0x600EC14")]
        [Address(RVA = "0xD45930", Offset = "0xD44330", VA = "0x180D45930")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC14 token=0x600EC14 RVA=0xD45930"); }
    }

    [Token(Token = "0x1700220E")]
    public bool IsCodeProducer
    {
        [Token(Token = "0x600EC15")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC15 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCodeProducer__BackingField;
        }
        [Token(Token = "0x600EC16")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC16 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCodeProducer__BackingField = value;
        }
    }

    [Token(Token = "0x1700220F")]
    public bool AvailableForFinish
    {
        [Token(Token = "0x600EC17")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC17 nativeRVA=0xD45950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AvailableForFinish__BackingField;
        }
        [Token(Token = "0x600EC18")]
        [Address(RVA = "0xD45960", Offset = "0xD44360", VA = "0x180D45960")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC18 nativeRVA=0xD45960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AvailableForFinish__BackingField = value;
        }
    }

    [Token(Token = "0x600EC0E")]
    [Address(RVA = "0xD45830", Offset = "0xD44230", VA = "0x180D45830")]
    public static double CalculateProductionTime(double time, double reductionCoefficient = 1.0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC0E token=0x600EC0E RVA=0xD45830");
    }

    [Token(Token = "0x600EC19")]
    [Address(RVA = "0xD45970", Offset = "0xD44370", VA = "0x180D45970")]
    public ProducingItemController(string schemeId, float baseProductionTime, float speedCoefficient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC19 token=0x600EC19 RVA=0xD45970");
    }

    [Token(Token = "0x600EC1A")]
    [Address(RVA = "0xD45AE0", Offset = "0xD444E0", VA = "0x180D45AE0")]
    public void ResetProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC1A token=0x600EC1A RVA=0xD45AE0");
    }

    [Token(Token = "0x600EC1B")]
    [Address(RVA = "0xD45B10", Offset = "0xD44510", VA = "0x180D45B10")]
    public void UpdateFromProductionData(ProductionData productionData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC1B token=0x600EC1B RVA=0xD45B10");
    }

    [Token(Token = "0x600EC1C")]
    [Address(RVA = "0xD45BF0", Offset = "0xD445F0", VA = "0x180D45BF0")]
    public void UpdateSpeedCoefficient(float speedCoefficient)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC1C token=0x600EC1C RVA=0xD45BF0");
    }

    [Token(Token = "0x600EC1D")]
    [Address(RVA = "0xD45C20", Offset = "0xD44620", VA = "0x180D45C20")]
    public void Produce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC1D token=0x600EC1D RVA=0xD45C20");
    }
}
