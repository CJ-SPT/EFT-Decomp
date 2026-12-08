// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000287")]
public class BotsPairData
{
    [Token(Token = "0x2000288")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass44_0
    {
        [Token(Token = "0x4000D13")]
        [FieldOffset(Offset = "0x10")]
        public IPlayer person;

        [Token(Token = "0x4000D14")]
        [FieldOffset(Offset = "0x18")]
        public BotsGroup botGroup;

        [Token(Token = "0x6000EBC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EBC token=0x6000EBC RVA=0x6C2000");
        }

        [Token(Token = "0x6000EBD")]
        [Address(RVA = "0x22BDB40", Offset = "0x22BC540", VA = "0x1822BDB40")]
        internal void _003CAddBotToEnemies_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EBD token=0x6000EBD RVA=0x22BDB40");
        }
    }

    [Token(Token = "0x4000D08")]
    [FieldOffset(Offset = "0x10")]
    public float _nextUpdateTime;

    [Token(Token = "0x4000D09")]
    [FieldOffset(Offset = "0x14")]
    private readonly bool _canBecomeEnemy;

    [Token(Token = "0x4000D0A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<BotsPairData> m_OnPairDataStops;

    [Token(Token = "0x4000D0B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float EndTime__BackingField;

    [Token(Token = "0x4000D0C")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly IPlayer Person1__BackingField;

    [Token(Token = "0x4000D0D")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly IPlayer Person2__BackingField;

    [Token(Token = "0x4000D0E")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float Dist__BackingField;

    [Token(Token = "0x4000D0F")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private Vector3 Dir__BackingField;

    [Token(Token = "0x4000D10")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private EBotPairActionType ActionType__BackingField;

    [Token(Token = "0x4000D11")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private bool CanInteract__BackingField;

    [Token(Token = "0x4000D12")]
    [FieldOffset(Offset = "0x4D")]
    [CompilerGenerated]
    private bool ShallStop__BackingField;

    [Token(Token = "0x170003C9")]
    public float EndTime
    {
        [Token(Token = "0x6000EA3")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000EA3 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EndTime__BackingField;
        }
        [Token(Token = "0x6000EA4")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000EA4 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EndTime__BackingField = value;
        }
    }

    [Token(Token = "0x170003CA")]
    public IPlayer Person1
    {
        [Token(Token = "0x6000EA5")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000EA5 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Person1__BackingField;
        }
    }

    [Token(Token = "0x170003CB")]
    public IPlayer Person2
    {
        [Token(Token = "0x6000EA6")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000EA6 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Person2__BackingField;
        }
    }

    [Token(Token = "0x170003CC")]
    public float Dist
    {
        [Token(Token = "0x6000EA7")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000EA7 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Dist__BackingField;
        }
        [Token(Token = "0x6000EA8")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000EA8 nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Dist__BackingField = value;
        }
    }

    [Token(Token = "0x170003CD")]
    public Vector3 Dir
    {
        [Token(Token = "0x6000EA9")]
        [Address(RVA = "0x22BCD20", Offset = "0x22BB720", VA = "0x1822BCD20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA9 token=0x6000EA9 RVA=0x22BCD20"); }
        [Token(Token = "0x6000EAA")]
        [Address(RVA = "0x22BCD40", Offset = "0x22BB740", VA = "0x1822BCD40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EAA token=0x6000EAA RVA=0x22BCD40"); }
    }

    [Token(Token = "0x170003CE")]
    public EBotPairActionType ActionType
    {
        [Token(Token = "0x6000EAB")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000EAB nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ActionType__BackingField;
        }
        [Token(Token = "0x6000EAC")]
        [Address(RVA = "0xE486C0", Offset = "0xE470C0", VA = "0x180E486C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000EAC nativeRVA=0xE486C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ActionType__BackingField = value;
        }
    }

    [Token(Token = "0x170003CF")]
    public bool CanInteract
    {
        [Token(Token = "0x6000EAD")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000EAD nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanInteract__BackingField;
        }
        [Token(Token = "0x6000EAE")]
        [Address(RVA = "0xCA9AB0", Offset = "0xCA84B0", VA = "0x180CA9AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000EAE nativeRVA=0xCA9AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanInteract__BackingField = value;
        }
    }

    [Token(Token = "0x170003D0")]
    public bool ShallStop
    {
        [Token(Token = "0x6000EAF")]
        [Address(RVA = "0xD99210", Offset = "0xD97C10", VA = "0x180D99210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000EAF nativeRVA=0xD99210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShallStop__BackingField;
        }
        [Token(Token = "0x6000EB0")]
        [Address(RVA = "0xD99220", Offset = "0xD97C20", VA = "0x180D99220")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000EB0 nativeRVA=0xD99220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShallStop__BackingField = value;
        }
    }

    [Token(Token = "0x14000012")]
    public event Action<BotsPairData> OnPairDataStops
    {
        [Token(Token = "0x6000EA1")]
        [Address(RVA = "0x22BCB00", Offset = "0x22BB500", VA = "0x1822BCB00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA1 token=0x6000EA1 RVA=0x22BCB00"); }
        [Token(Token = "0x6000EA2")]
        [Address(RVA = "0x22BCC10", Offset = "0x22BB610", VA = "0x1822BCC10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EA2 token=0x6000EA2 RVA=0x22BCC10"); }
    }

    [Token(Token = "0x6000EB1")]
    [Address(RVA = "0x22BCD50", Offset = "0x22BB750", VA = "0x1822BCD50")]
    public BotsPairData(IPlayer person1, IPlayer person2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB1 token=0x6000EB1 RVA=0x22BCD50");
    }

    [Token(Token = "0x6000EB2")]
    [Address(RVA = "0x22BCFE0", Offset = "0x22BB9E0", VA = "0x1822BCFE0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB2 token=0x6000EB2 RVA=0x22BCFE0");
    }

    [Token(Token = "0x6000EB3")]
    [Address(RVA = "0x22BD140", Offset = "0x22BBB40", VA = "0x1822BD140")]
    public IPlayer GetAnother(IPlayer gamePerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB3 token=0x6000EB3 RVA=0x22BD140");
    }

    [Token(Token = "0x6000EB4")]
    [Address(RVA = "0x22BD150", Offset = "0x22BBB50", VA = "0x1822BD150")]
    public void SetAction(EBotPairActionType clap, float length, bool shallStop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB4 token=0x6000EB4 RVA=0x22BD150");
    }

    [Token(Token = "0x6000EB5")]
    [Address(RVA = "0x22BD280", Offset = "0x22BBC80", VA = "0x1822BD280")]
    public bool CanDoSign()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB5 token=0x6000EB5 RVA=0x22BD280");
    }

    [Token(Token = "0x6000EB6")]
    [Address(RVA = "0x20C04C0", Offset = "0x20BEEC0", VA = "0x1820C04C0")]
    public void StopPosibleInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB6 token=0x6000EB6 RVA=0x20C04C0");
    }

    [Token(Token = "0x6000EB7")]
    [Address(RVA = "0x22BD2E0", Offset = "0x22BBCE0", VA = "0x1822BD2E0")]
    public bool AllAlive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB7 token=0x6000EB7 RVA=0x22BD2E0");
    }

    [Token(Token = "0x6000EB8")]
    [Address(RVA = "0x22BD3A0", Offset = "0x22BBDA0", VA = "0x1822BD3A0")]
    private void CheckIsBossAndFollower(BotOwner bot1, BotOwner bot2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB8 token=0x6000EB8 RVA=0x22BD3A0");
    }

    [Token(Token = "0x6000EB9")]
    [Address(RVA = "0x22BD440", Offset = "0x22BBE40", VA = "0x1822BD440")]
    private void DoEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB9 token=0x6000EB9 RVA=0x22BD440");
    }

    [Token(Token = "0x6000EBA")]
    [Address(RVA = "0x22BD720", Offset = "0x22BC120", VA = "0x1822BD720")]
    private void AddBotToEnemies(BotOwner bot, IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EBA token=0x6000EBA RVA=0x22BD720");
    }

    [Token(Token = "0x6000EBB")]
    [Address(RVA = "0x22BD9D0", Offset = "0x22BC3D0", VA = "0x1822BD9D0")]
    private void UpdateDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EBB token=0x6000EBB RVA=0x22BD9D0");
    }
}
