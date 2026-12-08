// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20009CB")]
public class QueueSum
{
    [Token(Token = "0x40038C7")]
    [FieldOffset(Offset = "0x10")]
    private Queue<float> _queue;

    [Token(Token = "0x40038C8")]
    [FieldOffset(Offset = "0x18")]
    private float _sum;

    [Token(Token = "0x17000B14")]
    public float Sum
    {
        [Token(Token = "0x6004626")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06004626 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sum;
        }
    }

    [Token(Token = "0x6004627")]
    [Address(RVA = "0x1DB2ED0", Offset = "0x1DB18D0", VA = "0x181DB2ED0")]
    public QueueSum(int capacity = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004627 token=0x6004627 RVA=0x1DB2ED0");
    }

    [Token(Token = "0x6004628")]
    [Address(RVA = "0x1DB2FA0", Offset = "0x1DB19A0", VA = "0x181DB2FA0")]
    public void Enqueue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004628 token=0x6004628 RVA=0x1DB2FA0");
    }

    [Token(Token = "0x6004629")]
    [Address(RVA = "0x1DB3010", Offset = "0x1DB1A10", VA = "0x181DB3010")]
    public float Dequeue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004629 token=0x6004629 RVA=0x1DB3010");
    }

    [Token(Token = "0x600462A")]
    [Address(RVA = "0x1DB3070", Offset = "0x1DB1A70", VA = "0x181DB3070")]
    public void DequeueCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600462A token=0x600462A RVA=0x1DB3070");
    }
}
