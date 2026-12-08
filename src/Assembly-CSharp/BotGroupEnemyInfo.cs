// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005D3")]
public class BotGroupEnemyInfo
{
    [Token(Token = "0x4001FB9")]
    [FieldOffset(Offset = "0x10")]
    public IPlayer Player;

    [Token(Token = "0x4001FBA")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 _enemyLastPosition;

    [Token(Token = "0x4001FBB")]
    [FieldOffset(Offset = "0x24")]
    private Vector3 _enemyLastPositionSense;

    [Token(Token = "0x4001FBC")]
    [FieldOffset(Offset = "0x30")]
    private readonly BotsGroup _botGroup;

    [Token(Token = "0x4001FBD")]
    [FieldOffset(Offset = "0x38")]
    private readonly Vector3[] _searchPositions;

    [Token(Token = "0x4001FBE")]
    [FieldOffset(Offset = "0x40")]
    private float _lastRefreshSearchPositions;

    [Token(Token = "0x4001FBF")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private bool IsLastPositionChecked__BackingField;

    [Token(Token = "0x4001FC0")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private float LastChangeVisionTime__BackingField;

    [Token(Token = "0x4001FC1")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float EnemyLastSeenTimeSense__BackingField;

    [Token(Token = "0x4001FC2")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float EnemyLastSeenTimeReal__BackingField;

    [Token(Token = "0x4001FC3")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private Vector3 SuppressedPos__BackingField;

    [Token(Token = "0x4001FC4")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private string LastHostilityRule__BackingField;

    [Token(Token = "0x4001FC5")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private float SuppressedEndTime__BackingField;

    [Token(Token = "0x4001FC6")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private bool IsHaveSeen__BackingField;

    [Token(Token = "0x4001FC7")]
    [FieldOffset(Offset = "0x0")]
    private static int _nextId;

    [Token(Token = "0x4001FC8")]
    [FieldOffset(Offset = "0x70")]
    private int _id;

    [Token(Token = "0x4001FC9")]
    [FieldOffset(Offset = "0x74")]
    [CompilerGenerated]
    private float LastShootTime__BackingField;

    [Token(Token = "0x170006C8")]
    public bool IsLastPositionChecked
    {
        [Token(Token = "0x6002B7C")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B7C nativeRVA=0x8A8D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsLastPositionChecked__BackingField;
        }
        [Token(Token = "0x6002B7D")]
        [Address(RVA = "0x8A8DA0", Offset = "0x8A77A0", VA = "0x1808A8DA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002B7D nativeRVA=0x8A8DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsLastPositionChecked__BackingField = value;
        }
    }

    [Token(Token = "0x170006C9")]
    public float LastChangeVisionTime
    {
        [Token(Token = "0x6002B7E")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B7E nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastChangeVisionTime__BackingField;
        }
        [Token(Token = "0x6002B7F")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002B7F nativeRVA=0xE16DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastChangeVisionTime__BackingField = value;
        }
    }

    [Token(Token = "0x170006CA")]
    public float EnemyLastSeenTimeSense
    {
        [Token(Token = "0x6002B80")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B80 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemyLastSeenTimeSense__BackingField;
        }
        [Token(Token = "0x6002B81")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002B81 nativeRVA=0xE486E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnemyLastSeenTimeSense__BackingField = value;
        }
    }

    [Token(Token = "0x170006CB")]
    public float EnemyLastSeenTimeReal
    {
        [Token(Token = "0x6002B82")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B82 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemyLastSeenTimeReal__BackingField;
        }
        [Token(Token = "0x6002B83")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002B83 nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnemyLastSeenTimeReal__BackingField = value;
        }
    }

    [Token(Token = "0x170006CC")]
    public Vector3 SuppressedPos
    {
        [Token(Token = "0x6002B84")]
        [Address(RVA = "0x1B4C070", Offset = "0x1B4AA70", VA = "0x181B4C070")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B84 token=0x6002B84 RVA=0x1B4C070"); }
        [Token(Token = "0x6002B85")]
        [Address(RVA = "0x1B4C090", Offset = "0x1B4AA90", VA = "0x181B4C090")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B85 token=0x6002B85 RVA=0x1B4C090"); }
    }

    [Token(Token = "0x170006CD")]
    public string LastHostilityRule
    {
        [Token(Token = "0x6002B86")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B86 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastHostilityRule__BackingField;
        }
        [Token(Token = "0x6002B87")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B87 token=0x6002B87 RVA=0x7227D0"); }
    }

    [Token(Token = "0x170006CE")]
    private float SuppressedEndTime
    {
        [Token(Token = "0x6002B88")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B88 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SuppressedEndTime__BackingField;
        }
        [Token(Token = "0x6002B89")]
        [Address(RVA = "0xFBB7F0", Offset = "0xFBA1F0", VA = "0x180FBB7F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002B89 nativeRVA=0xFBB7F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SuppressedEndTime__BackingField = value;
        }
    }

    [Token(Token = "0x170006CF")]
    public bool IsHaveSeen
    {
        [Token(Token = "0x6002B8A")]
        [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B8A nativeRVA=0x8F0E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsHaveSeen__BackingField;
        }
        [Token(Token = "0x6002B8B")]
        [Address(RVA = "0x8F0E90", Offset = "0x8EF890", VA = "0x1808F0E90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002B8B nativeRVA=0x8F0E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsHaveSeen__BackingField = value;
        }
    }

    [Token(Token = "0x170006D0")]
    public Vector3 EnemyLastVisiblePosition
    {
        [Token(Token = "0x6002B8C")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B8C token=0x6002B8C RVA=0x75CC30"); }
        [Token(Token = "0x6002B8D")]
        [Address(RVA = "0x1B4C0A0", Offset = "0x1B4AAA0", VA = "0x181B4C0A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B8D token=0x6002B8D RVA=0x1B4C0A0"); }
    }

    [Token(Token = "0x170006D1")]
    public Vector3 EnemyLastPosition
    {
        [Token(Token = "0x6002B8E")]
        [Address(RVA = "0xE833D0", Offset = "0xE81DD0", VA = "0x180E833D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B8E token=0x6002B8E RVA=0xE833D0"); }
        [Token(Token = "0x6002B8F")]
        [Address(RVA = "0x1B4C130", Offset = "0x1B4AB30", VA = "0x181B4C130")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B8F token=0x6002B8F RVA=0x1B4C130"); }
    }

    [Token(Token = "0x170006D2")]
    public float LastShootTime
    {
        [Token(Token = "0x6002B90")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B90 nativeRVA=0xBE6AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastShootTime__BackingField;
        }
        [Token(Token = "0x6002B91")]
        [Address(RVA = "0x1ADA110", Offset = "0x1AD8B10", VA = "0x181ADA110")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002B91 nativeRVA=0x1ADA110.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastShootTime__BackingField = value;
        }
    }

    [Token(Token = "0x6002B92")]
    [Address(RVA = "0x1B4C1D0", Offset = "0x1B4ABD0", VA = "0x181B4C1D0")]
    public BotGroupEnemyInfo(IPlayer player, BotsGroup botGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B92 token=0x6002B92 RVA=0x1B4C1D0");
    }

    [Token(Token = "0x6002B93")]
    [Address(RVA = "0x1B4C370", Offset = "0x1B4AD70", VA = "0x181B4C370")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B93 token=0x6002B93 RVA=0x1B4C370");
    }

    [Token(Token = "0x6002B94")]
    [Address(RVA = "0x1B4C3D0", Offset = "0x1B4ADD0", VA = "0x181B4C3D0")]
    public Vector3 GetPositionForSearch(int searchIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B94 token=0x6002B94 RVA=0x1B4C3D0");
    }

    [Token(Token = "0x6002B95")]
    [Address(RVA = "0x1B4C740", Offset = "0x1B4B140", VA = "0x181B4C740")]
    public void Sync(EnemyInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B95 token=0x6002B95 RVA=0x1B4C740");
    }

    [Token(Token = "0x6002B96")]
    [Address(RVA = "0x1B4C780", Offset = "0x1B4B180", VA = "0x181B4C780")]
    public void SetSuppressEndTime(float suppressedEndTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B96 token=0x6002B96 RVA=0x1B4C780");
    }

    [Token(Token = "0x6002B97")]
    [Address(RVA = "0x1B4C7A0", Offset = "0x1B4B1A0", VA = "0x181B4C7A0")]
    public bool IsSuppressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B97 token=0x6002B97 RVA=0x1B4C7A0");
    }

    [Token(Token = "0x6002B98")]
    [Address(RVA = "0x1B4C800", Offset = "0x1B4B200", VA = "0x181B4C800")]
    public bool ShallISuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B98 token=0x6002B98 RVA=0x1B4C800");
    }

    [Token(Token = "0x6002B99")]
    [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
    public void SetLastVisionChange(float lastChangeVisionTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B99 token=0x6002B99 RVA=0xE16DC0");
    }

    [Token(Token = "0x6002B9A")]
    [Address(RVA = "0x748750", Offset = "0x747150", VA = "0x180748750")]
    public void SetLastShootTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B9A token=0x6002B9A RVA=0x748750");
    }
}
