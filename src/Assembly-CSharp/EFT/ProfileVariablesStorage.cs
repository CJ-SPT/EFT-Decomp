// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C88")]
public sealed class ProfileVariablesStorage
{
    [Token(Token = "0x2001C89")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400A70B")]
        [FieldOffset(Offset = "0x10")]
        public ProfileVariablesStorage _003C_003E4__this;

        [Token(Token = "0x400A70C")]
        [FieldOffset(Offset = "0x18")]
        public MongoID groupVariableId;

        [Token(Token = "0x600BCDC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCDC token=0x600BCDC RVA=0x6C2000");
        }

        [Token(Token = "0x600BCDD")]
        [Address(RVA = "0x909350", Offset = "0x907D50", VA = "0x180909350")]
        internal void _003CRegisterGroupVariable_003Eg__NewVariableChangedHandler_007C0(int variableValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCDD token=0x600BCDD RVA=0x909350");
        }
    }

    [Token(Token = "0x2001C8A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x400A70D")]
        [FieldOffset(Offset = "0x10")]
        public ProfileVariablesStorage _003C_003E4__this;

        [Token(Token = "0x400A70E")]
        [FieldOffset(Offset = "0x18")]
        public MongoID variableId;

        [Token(Token = "0x600BCDE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCDE token=0x600BCDE RVA=0x6C2000");
        }

        [Token(Token = "0x600BCDF")]
        [Address(RVA = "0x909350", Offset = "0x907D50", VA = "0x180909350")]
        internal void _003CSetVariableValue_003Eg__NewVariableChangedHandler_007C0(int variableValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCDF token=0x600BCDF RVA=0x909350");
        }
    }

    [Token(Token = "0x400A709")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<MongoID, BaseProfileVariable> _profileVariables;

    [Token(Token = "0x400A70A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<MongoID, int> m_OnVariableChanged;

    [Token(Token = "0x17001C53")]
    public IEnumerable<MongoID> VariableIds
    {
        [Token(Token = "0x600BCD4")]
        [Address(RVA = "0x908540", Offset = "0x906F40", VA = "0x180908540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD4 token=0x600BCD4 RVA=0x908540"); }
    }

    [Token(Token = "0x14000228")]
    public event Action<MongoID, int> OnVariableChanged
    {
        [Token(Token = "0x600BCD5")]
        [Address(RVA = "0x908590", Offset = "0x906F90", VA = "0x180908590")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD5 token=0x600BCD5 RVA=0x908590"); }
        [Token(Token = "0x600BCD6")]
        [Address(RVA = "0x9086A0", Offset = "0x9070A0", VA = "0x1809086A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD6 token=0x600BCD6 RVA=0x9086A0"); }
    }

    [Token(Token = "0x600BCD3")]
    [Address(RVA = "0x907E30", Offset = "0x906830", VA = "0x180907E30")]
    public ProfileVariablesStorage(Dictionary<MongoID, int> variableValues)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD3 token=0x600BCD3 RVA=0x907E30");
    }

    [Token(Token = "0x600BCD7")]
    [Address(RVA = "0x9087B0", Offset = "0x9071B0", VA = "0x1809087B0")]
    public void SetVariableValue(MongoID variableId, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD7 token=0x600BCD7 RVA=0x9087B0");
    }

    [Token(Token = "0x600BCD8")]
    [Address(RVA = "0x908B80", Offset = "0x907580", VA = "0x180908B80")]
    private void VariableChangedHandler(MongoID id, int variableValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD8 token=0x600BCD8 RVA=0x908B80");
    }

    [Token(Token = "0x600BCD9")]
    [Address(RVA = "0x908BC0", Offset = "0x9075C0", VA = "0x180908BC0")]
    public int GetVariableValue(MongoID variableId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCD9 token=0x600BCD9 RVA=0x908BC0");
    }

    [Token(Token = "0x600BCDA")]
    [Address(RVA = "0x908D00", Offset = "0x907700", VA = "0x180908D00")]
    private void RegisterGroupVariable(MongoID groupVariableId, IReadOnlyList<MongoID> variables)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCDA token=0x600BCDA RVA=0x908D00");
    }

    [Token(Token = "0x600BCDB")]
    [Address(RVA = "0x908F50", Offset = "0x907950", VA = "0x180908F50")]
    public Dictionary<MongoID, int> ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCDB token=0x600BCDB RVA=0x908F50");
    }
}
