// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000752")]
public class BackendWithCodeException : BackendException
{
    [Token(Token = "0x4002B78")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly int Code__BackingField;

    [Token(Token = "0x170008EB")]
    public int Code
    {
        [Token(Token = "0x600354D")]
        [Address(RVA = "0x7298B0", Offset = "0x7282B0", VA = "0x1807298B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600354D nativeRVA=0x7298B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Code__BackingField;
        }
    }

    [Token(Token = "0x600354E")]
    [Address(RVA = "0x1C2ED20", Offset = "0x1C2D720", VA = "0x181C2ED20")]
    public BackendWithCodeException(int code, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600354E token=0x600354E RVA=0x1C2ED20");
    }

    [Token(Token = "0x600354F")]
    [Address(RVA = "0x1C2EDA0", Offset = "0x1C2D7A0", VA = "0x181C2EDA0")]
    public BackendWithCodeException(int code, string message, Exception innerException)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600354F token=0x600354F RVA=0x1C2EDA0");
    }

    [Token(Token = "0x6003550")]
    [Address(RVA = "0x1C2EE10", Offset = "0x1C2D810", VA = "0x181C2EE10", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003550 token=0x6003550 RVA=0x1C2EE10");
    }
}
