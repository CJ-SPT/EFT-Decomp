// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002596")]
public sealed class QteResult
{
    [Token(Token = "0x400D3A0")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Energy__BackingField;

    [Token(Token = "0x400D3A1")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float Hydration__BackingField;

    [Token(Token = "0x400D3A2")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private QteEffect[] Effects__BackingField;

    [Token(Token = "0x17002233")]
    [JsonProperty("Energy")]
    public float Energy
    {
        [Token(Token = "0x600EC8E")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC8E nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Energy__BackingField;
        }
        [Token(Token = "0x600EC8F")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC8F nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Energy__BackingField = value;
        }
    }

    [Token(Token = "0x17002234")]
    [JsonProperty("Hydration")]
    public float Hydration
    {
        [Token(Token = "0x600EC90")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC90 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Hydration__BackingField;
        }
        [Token(Token = "0x600EC91")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC91 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Hydration__BackingField = value;
        }
    }

    [Token(Token = "0x17002235")]
    [JsonProperty("RewardsRange")]
    public QteEffect[] Effects
    {
        [Token(Token = "0x600EC92")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC92 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Effects__BackingField;
        }
        [Token(Token = "0x600EC93")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC93 token=0x600EC93 RVA=0x759C30"); }
    }

    [Token(Token = "0x600EC94")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QteResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC94 token=0x600EC94 RVA=0x6C2000");
    }
}

[Token(Token = "0x20026A5")]
public class QTEResult
{
    [Token(Token = "0x400D874")]
    [FieldOffset(Offset = "0x10")]
    public bool Succeed;

    [Token(Token = "0x400D875")]
    [FieldOffset(Offset = "0x14")]
    public int ActionsPassed;

    [Token(Token = "0x400D876")]
    [FieldOffset(Offset = "0x18")]
    public int ActionsFailed;

    [Token(Token = "0x400D877")]
    [FieldOffset(Offset = "0x20")]
    public List<bool> SequenceResults;

    [Token(Token = "0x600F250")]
    [Address(RVA = "0xDD87A0", Offset = "0xDD71A0", VA = "0x180DD87A0")]
    public QTEResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F250 token=0x600F250 RVA=0xDD87A0");
    }
}
