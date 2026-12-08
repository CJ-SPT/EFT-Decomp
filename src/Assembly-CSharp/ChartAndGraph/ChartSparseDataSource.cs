// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChartAndGraph.DataSource;
using Il2CppDummyDll;

namespace ChartAndGraph;

[Token(Token = "0x2001671")]
internal class ChartSparseDataSource : ChartDataSourceBase
{
    [Token(Token = "0x2001672")]
    private struct KeyElement
    {
        [Token(Token = "0x4008687")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private ChartDataRow Row__BackingField;

        [Token(Token = "0x4008688")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private ChartDataColumn Column__BackingField;

        [Token(Token = "0x17001545")]
        public ChartDataRow Row
        {
            [Token(Token = "0x6009106")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009106 token=0x6009106 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6009107")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009107 token=0x6009107 RVA=0xAB4690"); }
        }

        [Token(Token = "0x17001546")]
        public ChartDataColumn Column
        {
            [Token(Token = "0x6009108")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009108 token=0x6009108 RVA=0x911A20");
            }
            [Token(Token = "0x6009109")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009109 token=0x6009109 RVA=0x911A30"); }
        }

        [Token(Token = "0x60090FE")]
        [Address(RVA = "0x24A85B0", Offset = "0x24A6FB0", VA = "0x1824A85B0")]
        public KeyElement(ChartDataRow row, ChartDataColumn column)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090FE token=0x60090FE RVA=0x24A85B0");
        }

        [Token(Token = "0x60090FF")]
        [Address(RVA = "0x24A8670", Offset = "0x24A7070", VA = "0x1824A8670")]
        public bool IsIn(IDataItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090FF token=0x60090FF RVA=0x24A8670");
        }

        [Token(Token = "0x6009100")]
        [Address(RVA = "0x24A8680", Offset = "0x24A7080", VA = "0x1824A8680")]
        public bool IsInRow(ChartDataRow row)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009100 token=0x6009100 RVA=0x24A8680");
        }

        [Token(Token = "0x6009101")]
        [Address(RVA = "0x24A8690", Offset = "0x24A7090", VA = "0x1824A8690")]
        public bool IsInColumn(ChartDataColumn column)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009101 token=0x6009101 RVA=0x24A8690");
        }

        [Token(Token = "0x6009102")]
        [Address(RVA = "0x24A86A0", Offset = "0x24A70A0", VA = "0x1824A86A0")]
        public static bool operator ==(KeyElement a, KeyElement b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009102 token=0x6009102 RVA=0x24A86A0");
        }

        [Token(Token = "0x6009103")]
        [Address(RVA = "0x24A8710", Offset = "0x24A7110", VA = "0x1824A8710")]
        public static bool operator !=(KeyElement a, KeyElement b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009103 token=0x6009103 RVA=0x24A8710");
        }

        [Token(Token = "0x6009104")]
        [Address(RVA = "0x24A8780", Offset = "0x24A7180", VA = "0x1824A8780", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009104 token=0x6009104 RVA=0x24A8780");
        }

        [Token(Token = "0x6009105")]
        [Address(RVA = "0x24A8840", Offset = "0x24A7240", VA = "0x1824A8840", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009105 token=0x6009105 RVA=0x24A8840");
        }
    }

    [Token(Token = "0x400867E")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<KeyElement, double> mData;

    [Token(Token = "0x400867F")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<ChartDataItemBase, int> mChartDataToIndex;

    [Token(Token = "0x4008680")]
    [FieldOffset(Offset = "0x30")]
    private KeyValuePair<KeyElement, double>? mMaxValue;

    [Token(Token = "0x4008681")]
    [FieldOffset(Offset = "0x50")]
    private KeyValuePair<KeyElement, double>? mMinValue;

    [Token(Token = "0x4008682")]
    [FieldOffset(Offset = "0x70")]
    private bool mFireEvent;

    [Token(Token = "0x4008683")]
    [FieldOffset(Offset = "0x71")]
    private bool mSuspendEvents;

    [Token(Token = "0x4008684")]
    [FieldOffset(Offset = "0x78")]
    private double[,] mRawData;

    [Token(Token = "0x4008685")]
    [FieldOffset(Offset = "0x80")]
    public ChartColumnCollection mColumns;

    [Token(Token = "0x4008686")]
    [FieldOffset(Offset = "0x88")]
    public ChartRowCollection mRows;

    [Token(Token = "0x17001542")]
    public bool SuspendEvents
    {
        [Token(Token = "0x60090E4")]
        [Address(RVA = "0x16D2BA0", Offset = "0x16D15A0", VA = "0x1816D2BA0")]
        get
        {
            // Reimplemented token=0x060090E4 nativeRVA=0x16D2BA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mSuspendEvents;
        }
        [Token(Token = "0x60090E5")]
        [Address(RVA = "0x24A6140", Offset = "0x24A4B40", VA = "0x1824A6140")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090E5 token=0x60090E5 RVA=0x24A6140"); }
    }

    [Token(Token = "0x17001543")]
    public override ChartColumnCollection Columns
    {
        [Token(Token = "0x60090E6")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "5")]
        get
        {
            // Reimplemented token=0x060090E6 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mColumns;
        }
    }

    [Token(Token = "0x17001544")]
    public override ChartRowCollection Rows
    {
        [Token(Token = "0x60090E7")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "6")]
        get
        {
            // Reimplemented token=0x060090E7 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mRows;
        }
    }

    [Token(Token = "0x60090E1")]
    [Address(RVA = "0x24A5C00", Offset = "0x24A4600", VA = "0x1824A5C00")]
    public ChartSparseDataSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090E1 token=0x60090E1 RVA=0x24A5C00");
    }

    [Token(Token = "0x60090E2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void MRows_NameChanged(string arg1, IDataItem arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090E2 token=0x60090E2 RVA=0x6C2000");
    }

    [Token(Token = "0x60090E3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void MColumns_NameChanged(string arg1, IDataItem arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090E3 token=0x60090E3 RVA=0x6C2000");
    }

    [Token(Token = "0x60090E8")]
    [Address(RVA = "0x24A6190", Offset = "0x24A4B90", VA = "0x1824A6190")]
    private void OrderChanged(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090E8 token=0x60090E8 RVA=0x24A6190");
    }

    [Token(Token = "0x60090E9")]
    [Address(RVA = "0x24A6250", Offset = "0x24A4C50", VA = "0x1824A6250")]
    private void FindMinMaxValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090E9 token=0x60090E9 RVA=0x24A6250");
    }

    [Token(Token = "0x60090EA")]
    [Address(RVA = "0x24A6750", Offset = "0x24A5150", VA = "0x1824A6750")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090EA token=0x60090EA RVA=0x24A6750");
    }

    [Token(Token = "0x60090EB")]
    [Address(RVA = "0x24A67F0", Offset = "0x24A51F0", VA = "0x1824A67F0")]
    private void PrepareRawData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090EB token=0x60090EB RVA=0x24A67F0");
    }

    [Token(Token = "0x60090EC")]
    [Address(RVA = "0x24A6F30", Offset = "0x24A5930", VA = "0x1824A6F30")]
    private bool HasZeroItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090EC token=0x60090EC RVA=0x24A6F30");
    }

    [Token(Token = "0x60090ED")]
    [Address(RVA = "0x24A6FD0", Offset = "0x24A59D0", VA = "0x1824A6FD0")]
    internal double? getRawMaxValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090ED token=0x60090ED RVA=0x24A6FD0");
    }

    [Token(Token = "0x60090EE")]
    [Address(RVA = "0x24A7150", Offset = "0x24A5B50", VA = "0x1824A7150")]
    internal double? getRawMinValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090EE token=0x60090EE RVA=0x24A7150");
    }

    [Token(Token = "0x60090EF")]
    [Address(RVA = "0x24A72D0", Offset = "0x24A5CD0", VA = "0x1824A72D0")]
    private void ItemRemoved(IDataItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090EF token=0x60090EF RVA=0x24A72D0");
    }

    [Token(Token = "0x60090F0")]
    [Address(RVA = "0x24A7630", Offset = "0x24A6030", VA = "0x1824A7630")]
    private void Rows_ItemRemoved(ChartDataRow obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F0 token=0x60090F0 RVA=0x24A7630");
    }

    [Token(Token = "0x60090F1")]
    [Address(RVA = "0x24A7630", Offset = "0x24A6030", VA = "0x1824A7630")]
    private void Columns_ItemRemoved(ChartDataColumn obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F1 token=0x60090F1 RVA=0x24A7630");
    }

    [Token(Token = "0x60090F2")]
    [Address(RVA = "0x24A7640", Offset = "0x24A6040", VA = "0x1824A7640")]
    private void EnsureRawData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F2 token=0x60090F2 RVA=0x24A7640");
    }

    [Token(Token = "0x60090F3")]
    [Address(RVA = "0x24A7650", Offset = "0x24A6050", VA = "0x1824A7650", Slot = "4")]
    public override double[,] getRawData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F3 token=0x60090F3 RVA=0x24A7650");
    }

    [Token(Token = "0x60090F4")]
    [Address(RVA = "0x24A7680", Offset = "0x24A6080", VA = "0x1824A7680")]
    private bool VerifyMinMaxValue(KeyElement element, double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F4 token=0x60090F4 RVA=0x24A7680");
    }

    [Token(Token = "0x60090F5")]
    [Address(RVA = "0x24A7C10", Offset = "0x24A6610", VA = "0x1824A7C10")]
    private void InnerSetValue(ChartDataColumn column, ChartDataRow row, double amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F5 token=0x60090F5 RVA=0x24A7C10");
    }

    [Token(Token = "0x60090F6")]
    [Address(RVA = "0x24A7FE0", Offset = "0x24A69E0", VA = "0x1824A7FE0")]
    private double InnerGetValue(ChartDataColumn column, ChartDataRow row)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F6 token=0x60090F6 RVA=0x24A7FE0");
    }

    [Token(Token = "0x60090F7")]
    [Address(RVA = "0x24A80C0", Offset = "0x24A6AC0", VA = "0x1824A80C0")]
    public double GetValue(string ColumnName, string RowName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F7 token=0x60090F7 RVA=0x24A80C0");
    }

    [Token(Token = "0x60090F8")]
    [Address(RVA = "0x24A8170", Offset = "0x24A6B70", VA = "0x1824A8170")]
    public double GetValue(string ColumnName, int rowIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F8 token=0x60090F8 RVA=0x24A8170");
    }

    [Token(Token = "0x60090F9")]
    [Address(RVA = "0x24A8240", Offset = "0x24A6C40", VA = "0x1824A8240")]
    public double GetValue(int columnIndex, int rowIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090F9 token=0x60090F9 RVA=0x24A8240");
    }

    [Token(Token = "0x60090FA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void AddLabel(string columnName, int rowIndex, string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090FA token=0x60090FA RVA=0x6C2000");
    }

    [Token(Token = "0x60090FB")]
    [Address(RVA = "0x24A8320", Offset = "0x24A6D20", VA = "0x1824A8320")]
    public void SetValue(string ColumnName, string RowName, double amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090FB token=0x60090FB RVA=0x24A8320");
    }

    [Token(Token = "0x60090FC")]
    [Address(RVA = "0x24A83E0", Offset = "0x24A6DE0", VA = "0x1824A83E0")]
    public void SetValue(string ColumnName, int rowIndex, double amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090FC token=0x60090FC RVA=0x24A83E0");
    }

    [Token(Token = "0x60090FD")]
    [Address(RVA = "0x24A84C0", Offset = "0x24A6EC0", VA = "0x1824A84C0")]
    public void SetValue(int columnIndex, int rowIndex, double amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090FD token=0x60090FD RVA=0x24A84C0");
    }
}
