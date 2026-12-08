// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20004DB")]
public class BotEnemiesController : BotData
{
    [Serializable]
    [Token(Token = "0x20004DC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001AB7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001AB8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IPlayer, bool> _003C_003E9__18_0;

        [Token(Token = "0x60023D9")]
        [Address(RVA = "0x1A944D0", Offset = "0x1A92ED0", VA = "0x181A944D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D9 token=0x60023D9 RVA=0x1A944D0");
        }

        [Token(Token = "0x60023DA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023DA token=0x60023DA RVA=0x6C2000");
        }

        [Token(Token = "0x60023DB")]
        [Address(RVA = "0x1A94570", Offset = "0x1A92F70", VA = "0x181A94570")]
        internal bool _003CRemove_003Eb__18_0(IPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023DB token=0x60023DB RVA=0x1A94570");
        }
    }

    [Token(Token = "0x4001AAE")]
    public const int CLOSE = 6;

    [Token(Token = "0x4001AAF")]
    public const int MID = 8;

    [Token(Token = "0x4001AB0")]
    [FieldOffset(Offset = "0x18")]
    private readonly EnemyInfo[] SortedInfos;

    [Token(Token = "0x4001AB1")]
    [FieldOffset(Offset = "0x20")]
    private int _countEnemies;

    [Token(Token = "0x4001AB2")]
    [FieldOffset(Offset = "0x24")]
    private bool _havePersuitableEnemy;

    [Token(Token = "0x4001AB3")]
    [FieldOffset(Offset = "0x25")]
    private bool _canPersueAxeman;

    [Token(Token = "0x4001AB4")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly Dictionary<IPlayer, EnemyInfo> EnemyInfos__BackingField;

    [Token(Token = "0x4001AB5")]
    [FieldOffset(Offset = "0x30")]
    public EnemyInfo BestObservedEnemy;

    [Token(Token = "0x4001AB6")]
    [FieldOffset(Offset = "0x38")]
    public BotEnemiesMissController MissController;

    [Token(Token = "0x17000596")]
    public Dictionary<IPlayer, EnemyInfo> EnemyInfos
    {
        [Token(Token = "0x60023C6")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060023C6 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemyInfos__BackingField;
        }
    }

    [Token(Token = "0x17000597")]
    public bool CanPursueAxeman
    {
        [Token(Token = "0x60023C7")]
        [Address(RVA = "0x1A92B60", Offset = "0x1A91560", VA = "0x181A92B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C7 token=0x60023C7 RVA=0x1A92B60"); }
    }

    [Token(Token = "0x17000598")]
    public bool HavePursuitableEnemy
    {
        [Token(Token = "0x60023C8")]
        [Address(RVA = "0x1A92BA0", Offset = "0x1A915A0", VA = "0x181A92BA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C8 token=0x60023C8 RVA=0x1A92BA0"); }
        [Token(Token = "0x60023C9")]
        [Address(RVA = "0x1A92BE0", Offset = "0x1A915E0", VA = "0x181A92BE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C9 token=0x60023C9 RVA=0x1A92BE0"); }
    }

    [Token(Token = "0x60023C5")]
    [Address(RVA = "0x1A92A80", Offset = "0x1A91480", VA = "0x181A92A80")]
    public static BotEnemiesController Create([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C5 token=0x60023C5 RVA=0x1A92A80");
    }

    [Token(Token = "0x60023CA")]
    [Address(RVA = "0x1A92C20", Offset = "0x1A91620", VA = "0x181A92C20")]
    protected BotEnemiesController([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023CA token=0x60023CA RVA=0x1A92C20");
    }

    [Token(Token = "0x60023CB")]
    [Address(RVA = "0x1A92EE0", Offset = "0x1A918E0", VA = "0x181A92EE0")]
    public void Remove(IPlayer info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023CB token=0x60023CB RVA=0x1A92EE0");
    }

    [Token(Token = "0x60023CC")]
    [Address(RVA = "0x1A93230", Offset = "0x1A91C30", VA = "0x181A93230", Slot = "4")]
    public virtual EnemyInfo AddNew(BotsGroup botsGroup, IPlayer enemy, BotGroupEnemyInfo groupInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023CC token=0x60023CC RVA=0x1A93230");
    }

    [Token(Token = "0x60023CD")]
    [Address(RVA = "0x1A932D0", Offset = "0x1A91CD0", VA = "0x181A932D0")]
    public void Activate(bool globalPossibility)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023CD token=0x60023CD RVA=0x1A932D0");
    }

    [Token(Token = "0x60023CE")]
    [Address(RVA = "0x1A93670", Offset = "0x1A92070", VA = "0x181A93670")]
    public void SetInfo(IPlayer enemy, EnemyInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023CE token=0x60023CE RVA=0x1A93670");
    }

    [Token(Token = "0x60023CF")]
    [Address(RVA = "0x1A93810", Offset = "0x1A92210", VA = "0x181A93810")]
    public void UpdateFor(EnemyInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023CF token=0x60023CF RVA=0x1A93810");
    }

    [Token(Token = "0x60023D0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void UpdateFor(EnemyInfo info, bool mainEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D0 token=0x60023D0 RVA=0x6C2000");
    }

    [Token(Token = "0x60023D1")]
    [Address(RVA = "0x1A93980", Offset = "0x1A92380", VA = "0x181A93980")]
    public void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D1 token=0x60023D1 RVA=0x1A93980");
    }

    [Token(Token = "0x60023D2")]
    [Address(RVA = "0x1A93C90", Offset = "0x1A92690", VA = "0x181A93C90")]
    public void CheckEnemyPursuit(AIData aiData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D2 token=0x60023D2 RVA=0x1A93C90");
    }

    [Token(Token = "0x60023D3")]
    [Address(RVA = "0x1A93F40", Offset = "0x1A92940", VA = "0x181A93F40")]
    public bool IsEnemy(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D3 token=0x60023D3 RVA=0x1A93F40");
    }

    [Token(Token = "0x60023D4")]
    [Address(RVA = "0x1A93FC0", Offset = "0x1A929C0", VA = "0x181A93FC0")]
    public void SetSameEnemy(EnemyInfo enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D4 token=0x60023D4 RVA=0x1A93FC0");
    }

    [Token(Token = "0x60023D5")]
    [Address(RVA = "0x1A94220", Offset = "0x1A92C20", VA = "0x181A94220")]
    public void HitTarget(Player target, DamageInfo damageInfo, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D5 token=0x60023D5 RVA=0x1A94220");
    }

    [Token(Token = "0x60023D6")]
    [Address(RVA = "0x1A942E0", Offset = "0x1A92CE0", VA = "0x181A942E0")]
    private void ChangeByIndex(int a, int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D6 token=0x60023D6 RVA=0x1A942E0");
    }

    [Token(Token = "0x60023D7")]
    [Address(RVA = "0x1A94410", Offset = "0x1A92E10", VA = "0x181A94410")]
    public void ShootDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D7 token=0x60023D7 RVA=0x1A94410");
    }

    [Token(Token = "0x60023D8")]
    [Address(RVA = "0x1A944B0", Offset = "0x1A92EB0", VA = "0x181A944B0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023D8 token=0x60023D8 RVA=0x1A944B0");
    }
}
