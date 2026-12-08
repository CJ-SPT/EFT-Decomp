// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000751")]
public class BackendException : Exception
{
    [Token(Token = "0x4002B76")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private double DownloadSeconds__BackingField;

    [Token(Token = "0x4002B77")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private double ParseSeconds__BackingField;

    [Token(Token = "0x170008E9")]
    public double DownloadSeconds
    {
        [Token(Token = "0x6003546")]
        [Address(RVA = "0x1C2EB70", Offset = "0x1C2D570", VA = "0x181C2EB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003546 nativeRVA=0x1C2EB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DownloadSeconds__BackingField;
        }
        [Token(Token = "0x6003547")]
        [Address(RVA = "0x1C2EB80", Offset = "0x1C2D580", VA = "0x181C2EB80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003547 nativeRVA=0x1C2EB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DownloadSeconds__BackingField = value;
        }
    }

    [Token(Token = "0x170008EA")]
    public double ParseSeconds
    {
        [Token(Token = "0x6003548")]
        [Address(RVA = "0x1C2EB90", Offset = "0x1C2D590", VA = "0x181C2EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003548 nativeRVA=0x1C2EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParseSeconds__BackingField;
        }
        [Token(Token = "0x6003549")]
        [Address(RVA = "0x1C2EBA0", Offset = "0x1C2D5A0", VA = "0x181C2EBA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003549 nativeRVA=0x1C2EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ParseSeconds__BackingField = value;
        }
    }

    [Token(Token = "0x600354A")]
    [Address(RVA = "0x1C2EBB0", Offset = "0x1C2D5B0", VA = "0x181C2EBB0")]
    public BackendException(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600354A token=0x600354A RVA=0x1C2EBB0");
    }

    [Token(Token = "0x600354B")]
    [Address(RVA = "0x1C2EC10", Offset = "0x1C2D610", VA = "0x181C2EC10")]
    public BackendException(string message, Exception innerException)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600354B token=0x600354B RVA=0x1C2EC10");
    }

    [Token(Token = "0x600354C")]
    [Address(RVA = "0x1C2EC80", Offset = "0x1C2D680", VA = "0x181C2EC80", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600354C token=0x600354C RVA=0x1C2EC80");
    }
}
