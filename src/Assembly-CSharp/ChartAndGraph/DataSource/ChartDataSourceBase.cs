// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChartAndGraph.Common;
using Il2CppDummyDll;

namespace ChartAndGraph.DataSource;

[Token(Token = "0x20016A4")]
internal abstract class ChartDataSourceBase
{
    [Token(Token = "0x20016A5")]
    public class DataValueChangedEventArgs : EventArgs
    {
        [Token(Token = "0x400876E")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private ChartItemIndex ItemIndex__BackingField;

        [Token(Token = "0x400876F")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private double OldValue__BackingField;

        [Token(Token = "0x4008770")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private double NewValue__BackingField;

        [Token(Token = "0x4008771")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private bool MinMaxChanged__BackingField;

        [Token(Token = "0x170015A5")]
        public ChartItemIndex ItemIndex
        {
            [Token(Token = "0x60092EA")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092EA token=0x60092EA RVA=0x747140"); }
            [Token(Token = "0x60092EB")]
            [Address(RVA = "0xE10590", Offset = "0xE0EF90", VA = "0x180E10590")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092EB token=0x60092EB RVA=0xE10590"); }
        }

        [Token(Token = "0x170015A6")]
        public double OldValue
        {
            [Token(Token = "0x60092EC")]
            [Address(RVA = "0xD45D70", Offset = "0xD44770", VA = "0x180D45D70")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060092EC nativeRVA=0xD45D70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.OldValue__BackingField;
            }
            [Token(Token = "0x60092ED")]
            [Address(RVA = "0xD45D80", Offset = "0xD44780", VA = "0x180D45D80")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060092ED nativeRVA=0xD45D80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.OldValue__BackingField = value;
            }
        }

        [Token(Token = "0x170015A7")]
        public double NewValue
        {
            [Token(Token = "0x60092EE")]
            [Address(RVA = "0xD45D90", Offset = "0xD44790", VA = "0x180D45D90")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060092EE nativeRVA=0xD45D90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.NewValue__BackingField;
            }
            [Token(Token = "0x60092EF")]
            [Address(RVA = "0xD45DA0", Offset = "0xD447A0", VA = "0x180D45DA0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060092EF nativeRVA=0xD45DA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.NewValue__BackingField = value;
            }
        }

        [Token(Token = "0x170015A8")]
        public bool MinMaxChanged
        {
            [Token(Token = "0x60092F0")]
            [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060092F0 nativeRVA=0x90B210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MinMaxChanged__BackingField;
            }
            [Token(Token = "0x60092F1")]
            [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060092F1 nativeRVA=0x90B200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.MinMaxChanged__BackingField = value;
            }
        }

        [Token(Token = "0x60092F2")]
        [Address(RVA = "0x24D1050", Offset = "0x24CFA50", VA = "0x1824D1050")]
        public DataValueChangedEventArgs(int group, int category, double oldValue, double newValue, bool minMaxChanged)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092F2 token=0x60092F2 RVA=0x24D1050");
        }
    }

    [Token(Token = "0x400876C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private EventHandler m_DataStructureChanged;

    [Token(Token = "0x400876D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EventHandler<DataValueChangedEventArgs> m_DataValueChanged;

    [Token(Token = "0x170015A3")]
    public abstract ChartColumnCollection Columns
    {
        [Token(Token = "0x60092E7")]
        get;
    }

    [Token(Token = "0x170015A4")]
    public abstract ChartRowCollection Rows
    {
        [Token(Token = "0x60092E8")]
        get;
    }

    [Token(Token = "0x14000189")]
    public event EventHandler DataStructureChanged
    {
        [Token(Token = "0x60092E0")]
        [Address(RVA = "0x24D0BA0", Offset = "0x24CF5A0", VA = "0x1824D0BA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092E0 token=0x60092E0 RVA=0x24D0BA0"); }
        [Token(Token = "0x60092E1")]
        [Address(RVA = "0x24D0C90", Offset = "0x24CF690", VA = "0x1824D0C90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092E1 token=0x60092E1 RVA=0x24D0C90"); }
    }

    [Token(Token = "0x1400018A")]
    public event EventHandler<DataValueChangedEventArgs> DataValueChanged
    {
        [Token(Token = "0x60092E2")]
        [Address(RVA = "0x24D0D80", Offset = "0x24CF780", VA = "0x1824D0D80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092E2 token=0x60092E2 RVA=0x24D0D80"); }
        [Token(Token = "0x60092E3")]
        [Address(RVA = "0x24D0E90", Offset = "0x24CF890", VA = "0x1824D0E90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092E3 token=0x60092E3 RVA=0x24D0E90"); }
    }

    [Token(Token = "0x60092E4")]
    [Address(RVA = "0x24D0FA0", Offset = "0x24CF9A0", VA = "0x1824D0FA0")]
    protected void OnDataStructureChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092E4 token=0x60092E4 RVA=0x24D0FA0");
    }

    [Token(Token = "0x60092E5")]
    [Address(RVA = "0x24D1020", Offset = "0x24CFA20", VA = "0x1824D1020")]
    protected void OnDataValueChanged(DataValueChangedEventArgs data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092E5 token=0x60092E5 RVA=0x24D1020");
    }

    [Token(Token = "0x60092E6")]
    public abstract double[,] getRawData();

    [Token(Token = "0x60092E9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected ChartDataSourceBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092E9 token=0x60092E9 RVA=0x6C2000");
    }
}
