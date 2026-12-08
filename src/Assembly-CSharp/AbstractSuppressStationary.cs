// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200058F")]
public abstract class AbstractSuppressStationary : BotData
{
    [Token(Token = "0x4001E90")]
    [FieldOffset(Offset = "0x18")]
    private readonly BotSuppressStationary _suppressStationary;

    [Token(Token = "0x4001E91")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float EndSuppressTime__BackingField;

    [Token(Token = "0x4001E92")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float StartArtSupress__BackingField;

    [Token(Token = "0x17000675")]
    public float EndSuppressTime
    {
        [Token(Token = "0x600295F")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600295F nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EndSuppressTime__BackingField;
        }
        [Token(Token = "0x6002960")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002960 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EndSuppressTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000676")]
    public float StartArtSupress
    {
        [Token(Token = "0x6002961")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002961 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartArtSupress__BackingField;
        }
        [Token(Token = "0x6002962")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002962 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StartArtSupress__BackingField = value;
        }
    }

    [Token(Token = "0x17000677")]
    public abstract bool Usable
    {
        [Token(Token = "0x6002963")]
        get;
    }

    [Token(Token = "0x17000678")]
    public bool IsInProcess
    {
        [Token(Token = "0x6002967")]
        [Address(RVA = "0x1B20560", Offset = "0x1B1EF60", VA = "0x181B20560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002967 token=0x6002967 RVA=0x1B20560"); }
    }

    [Token(Token = "0x6002964")]
    [Address(RVA = "0x1181240", Offset = "0x117FC40", VA = "0x181181240")]
    protected AbstractSuppressStationary(BotSuppressStationary suppressStationary, BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002964 token=0x6002964 RVA=0x1181240");
    }

    [Token(Token = "0x6002965")]
    public abstract bool CanStartSuppressAt(Vector3 enemyPos);

    [Token(Token = "0x6002966")]
    public abstract bool CanStartSupressEnemy(EnemyInfo memoryGoalEnemy);

    [Token(Token = "0x6002968")]
    [Address(RVA = "0x1B205C0", Offset = "0x1B1EFC0", VA = "0x181B205C0", Slot = "7")]
    public virtual bool IsReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002968 token=0x6002968 RVA=0x1B205C0");
    }

    [Token(Token = "0x6002969")]
    public abstract void StopExternal(Vector3 badPos);

    [Token(Token = "0x600296A")]
    [Address(RVA = "0x1B20640", Offset = "0x1B1F040", VA = "0x181B20640")]
    public void SetPeriod(float sec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600296A token=0x600296A RVA=0x1B20640");
    }

    [Token(Token = "0x600296B")]
    [Address(RVA = "0x1B206F0", Offset = "0x1B1F0F0", VA = "0x181B206F0")]
    public bool IsAtSector(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600296B token=0x600296B RVA=0x1B206F0");
    }

    [Token(Token = "0x600296C")]
    [Address(RVA = "0x926400", Offset = "0x924E00", VA = "0x180926400")]
    protected void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600296C token=0x600296C RVA=0x926400");
    }
}
