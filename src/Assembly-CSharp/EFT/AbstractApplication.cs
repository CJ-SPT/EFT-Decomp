// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016CE")]
[ScriptOrder(-3000)]
public abstract class AbstractApplication : MonoBehaviour
{
    [Token(Token = "0x20016CF")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400885B")]
        [FieldOffset(Offset = "0x0")]
        public static Action<GameObject> _003C0_003E__Register;

        [Token(Token = "0x400885C")]
        [FieldOffset(Offset = "0x8")]
        public static Action<GameObject> _003C1_003E__Register;

        [Token(Token = "0x400885D")]
        [FieldOffset(Offset = "0x10")]
        public static Action<GameObject> _003C2_003E__Register;

        [Token(Token = "0x400885E")]
        [FieldOffset(Offset = "0x18")]
        public static Action<GameObject> _003C3_003E__Register;

        [Token(Token = "0x400885F")]
        [FieldOffset(Offset = "0x20")]
        public static Action<GameObject> _003C4_003E__Register;

        [Token(Token = "0x4008860")]
        [FieldOffset(Offset = "0x28")]
        public static Action<GameObject> _003C5_003E__Register;

        [Token(Token = "0x4008861")]
        [FieldOffset(Offset = "0x30")]
        public static Action<GameObject> _003C6_003E__Register;
    }

    [Serializable]
    [Token(Token = "0x20016D0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4008862")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4008863")]
        [FieldOffset(Offset = "0x8")]
        public static RemoteCertificateValidationCallback _003C_003E9__8_0;

        [Token(Token = "0x60094CB")]
        [Address(RVA = "0x24F21E0", Offset = "0x24F0BE0", VA = "0x1824F21E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094CB token=0x60094CB RVA=0x24F21E0");
        }

        [Token(Token = "0x60094CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094CC token=0x60094CC RVA=0x6C2000");
        }

        [Token(Token = "0x60094CD")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
        internal bool _003CAwake_003Eb__8_0(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094CD token=0x60094CD RVA=0x746A10");
        }
    }

    [Token(Token = "0x4008857")]
    [FieldOffset(Offset = "0x20")]
    public ApplicationLogger Logger;

    [Token(Token = "0x4008858")]
    [FieldOffset(Offset = "0x0")]
    private static bool _isTechnicalSystemsCreated;

    [Token(Token = "0x4008859")]
    [FieldOffset(Offset = "0x1")]
    [CompilerGenerated]
    private static bool Initialized__BackingField;

    [Token(Token = "0x400885A")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool Destroyed__BackingField;

    [Token(Token = "0x17001629")]
    protected abstract EUpdateQueue PlayerUpdateQueue
    {
        [Token(Token = "0x60094BC")]
        get;
    }

    [Token(Token = "0x1700162A")]
    protected static bool Initialized
    {
        [Token(Token = "0x60094BD")]
        [Address(RVA = "0x24F0550", Offset = "0x24EEF50", VA = "0x1824F0550")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094BD token=0x60094BD RVA=0x24F0550"); }
        [Token(Token = "0x60094BE")]
        [Address(RVA = "0x24F0590", Offset = "0x24EEF90", VA = "0x1824F0590")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094BE token=0x60094BE RVA=0x24F0590"); }
    }

    [Token(Token = "0x1700162B")]
    public bool Destroyed
    {
        [Token(Token = "0x60094C4")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060094C4 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Destroyed__BackingField;
        }
        [Token(Token = "0x60094C5")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060094C5 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Destroyed__BackingField = value;
        }
    }

    [Token(Token = "0x60094BF")]
    [Address(RVA = "0x24F05E0", Offset = "0x24EEFE0", VA = "0x1824F05E0", Slot = "5")]
    public virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094BF token=0x60094BF RVA=0x24F05E0");
    }

    [Token(Token = "0x60094C0")]
    protected abstract LogConfiguration CreateLogConfiguration();

    [Token(Token = "0x60094C1")]
    [Address(RVA = "0x24F1290", Offset = "0x24EFC90", VA = "0x1824F1290")]
    public static void CreateTechnicalSystems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094C1 token=0x60094C1 RVA=0x24F1290");
    }

    [Token(Token = "0x60094C2")]
    [Address(RVA = "0x24F1CE0", Offset = "0x24F06E0", VA = "0x1824F1CE0")]
    private static void CreateFrameMeasurerSingleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094C2 token=0x60094C2 RVA=0x24F1CE0");
    }

    [Token(Token = "0x60094C3")]
    [Address(RVA = "0x24F1D50", Offset = "0x24F0750", VA = "0x1824F1D50", Slot = "7")]
    public virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094C3 token=0x60094C3 RVA=0x24F1D50");
    }

    [Token(Token = "0x60094C6")]
    [Address(RVA = "0x8D1B40", Offset = "0x8D0540", VA = "0x1808D1B40", Slot = "8")]
    protected virtual void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094C6 token=0x60094C6 RVA=0x8D1B40");
    }

    [Token(Token = "0x60094C7")]
    [Address(RVA = "0x24F1EE0", Offset = "0x24F08E0", VA = "0x1824F1EE0", Slot = "9")]
    protected virtual void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094C7 token=0x60094C7 RVA=0x24F1EE0");
    }

    [Token(Token = "0x60094C8")]
    [Address(RVA = "0x24F2010", Offset = "0x24F0A10", VA = "0x1824F2010", Slot = "10")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094C8 token=0x60094C8 RVA=0x24F2010");
    }

    [Token(Token = "0x60094C9")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected AbstractApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094C9 token=0x60094C9 RVA=0x6C3700");
    }

    [Token(Token = "0x60094CA")]
    [Address(RVA = "0x24F2120", Offset = "0x24F0B20", VA = "0x1824F2120")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__8_1(string s)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094CA token=0x60094CA RVA=0x24F2120");
    }
}
