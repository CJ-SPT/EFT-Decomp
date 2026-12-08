// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013DE")]
public class AnimatorValue : IDisposable
{
    [Token(Token = "0x20013DF")]
    public class AnimatorValueException : Exception
    {
        [Token(Token = "0x60080D3")]
        [Address(RVA = "0x232F560", Offset = "0x232DF60", VA = "0x18232F560")]
        public AnimatorValueException()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080D3 token=0x60080D3 RVA=0x232F560");
        }

        [Token(Token = "0x60080D4")]
        [Address(RVA = "0x232F5B0", Offset = "0x232DFB0", VA = "0x18232F5B0")]
        public AnimatorValueException(string message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080D4 token=0x60080D4 RVA=0x232F5B0");
        }
    }

    [Token(Token = "0x20013E0")]
    public enum EAnimatorValueType
    {
        [Token(Token = "0x4007905")]
        Undefined = -1,

        [Token(Token = "0x4007906")]
        Int,

        [Token(Token = "0x4007907")]
        Float,

        [Token(Token = "0x4007908")]
        Boolean,

        [Token(Token = "0x4007909")]
        Trigger,
    }

    [Token(Token = "0x4007900")]
    [FieldOffset(Offset = "0x10")]
    private bool _boolValue;

    [Token(Token = "0x4007901")]
    [FieldOffset(Offset = "0x14")]
    private float _floatValue;

    [Token(Token = "0x4007902")]
    [FieldOffset(Offset = "0x18")]
    private int _intValue;

    [Token(Token = "0x4007903")]
    [FieldOffset(Offset = "0x1C")]
    public readonly EAnimatorValueType ValueType;

    [Token(Token = "0x60080C0")]
    [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
    public AnimatorValue(EAnimatorValueType valueType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C0 token=0x60080C0 RVA=0x7DDD30");
    }

    [Token(Token = "0x60080C1")]
    [Address(RVA = "0x232EF20", Offset = "0x232D920", VA = "0x18232EF20")]
    public float GetFloatValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C1 token=0x60080C1 RVA=0x232EF20");
    }

    [Token(Token = "0x60080C2")]
    [Address(RVA = "0x232EF30", Offset = "0x232D930", VA = "0x18232EF30")]
    public int GetIntValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C2 token=0x60080C2 RVA=0x232EF30");
    }

    [Token(Token = "0x60080C3")]
    [Address(RVA = "0x232EF40", Offset = "0x232D940", VA = "0x18232EF40")]
    public bool GetBoolValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C3 token=0x60080C3 RVA=0x232EF40");
    }

    [Token(Token = "0x60080C4")]
    [Address(RVA = "0x232EF60", Offset = "0x232D960", VA = "0x18232EF60")]
    public string GetStringValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C4 token=0x60080C4 RVA=0x232EF60");
    }

    [Token(Token = "0x60080C5")]
    [Address(RVA = "0x232F1B0", Offset = "0x232DBB0", VA = "0x18232F1B0")]
    public void SetValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C5 token=0x60080C5 RVA=0x232F1B0");
    }

    [Token(Token = "0x60080C6")]
    [Address(RVA = "0x232F250", Offset = "0x232DC50", VA = "0x18232F250")]
    public void SetValue(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C6 token=0x60080C6 RVA=0x232F250");
    }

    [Token(Token = "0x60080C7")]
    [Address(RVA = "0x232F280", Offset = "0x232DC80", VA = "0x18232F280")]
    public void SetValue(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C7 token=0x60080C7 RVA=0x232F280");
    }

    [Token(Token = "0x60080C8")]
    [Address(RVA = "0x232F2B0", Offset = "0x232DCB0", VA = "0x18232F2B0")]
    public void SetValue(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C8 token=0x60080C8 RVA=0x232F2B0");
    }

    [Token(Token = "0x60080C9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    protected virtual void ValueChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080C9 token=0x60080C9 RVA=0x6C2000");
    }

    [Token(Token = "0x60080CA")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0")]
    private float WrongGetFloatValueDelegate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080CA token=0x60080CA RVA=0x7D5FC0");
    }

    [Token(Token = "0x60080CB")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    private int WrongGetIntValueDelegate()
    {
        // Reimplemented token=0x060080CB nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return 0;
    }

    [Token(Token = "0x60080CC")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private bool WrongGetBoolValueDelegate()
    {
        // Reimplemented token=0x060080CC nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x60080CD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void WrongSetFloatValueDelegate(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080CD token=0x60080CD RVA=0x6C2000");
    }

    [Token(Token = "0x60080CE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void WrongSetIntValueDelegate(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080CE token=0x60080CE RVA=0x6C2000");
    }

    [Token(Token = "0x60080CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void WrongSetBoolValueDelegate(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080CF token=0x60080CF RVA=0x6C2000");
    }

    [Token(Token = "0x60080D0")]
    [Address(RVA = "0x232F430", Offset = "0x232DE30", VA = "0x18232F430", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080D0 token=0x60080D0 RVA=0x232F430");
    }

    [Token(Token = "0x60080D1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    protected virtual void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080D1 token=0x60080D1 RVA=0x6C2000");
    }

    [Token(Token = "0x60080D2")]
    [Address(RVA = "0x232F4F0", Offset = "0x232DEF0", VA = "0x18232F4F0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080D2 token=0x60080D2 RVA=0x232F4F0");
    }
}
