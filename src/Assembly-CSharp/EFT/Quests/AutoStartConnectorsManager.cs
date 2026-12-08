// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004169")]
public abstract class AutoStartConnectorsManager
{
    [Token(Token = "0x4015438")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<QuestTemplate> m_OnQuestAutoStartCondition;

    [Token(Token = "0x4015439")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly QuestBook Quests__BackingField;

    [Token(Token = "0x401543A")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly Profile Profile__BackingField;

    [Token(Token = "0x401543B")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly InventoryController InventoryController__BackingField;

    [Token(Token = "0x401543C")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<IQuestAutoStarter> _starters;

    [Token(Token = "0x401543D")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<string> _alreadyStartedQuests;

    [Token(Token = "0x17003E2D")]
    protected QuestBook Quests
    {
        [Token(Token = "0x6018ECD")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018ECD nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Quests__BackingField;
        }
    }

    [Token(Token = "0x17003E2E")]
    protected Profile Profile
    {
        [Token(Token = "0x6018ECE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018ECE nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17003E2F")]
    protected InventoryController InventoryController
    {
        [Token(Token = "0x6018ECF")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018ECF nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController__BackingField;
        }
    }

    [Token(Token = "0x1400050E")]
    public event Action<QuestTemplate> OnQuestAutoStartCondition
    {
        [Token(Token = "0x6018ECB")]
        [Address(RVA = "0x19CDEA0", Offset = "0x19CC8A0", VA = "0x1819CDEA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ECB token=0x6018ECB RVA=0x19CDEA0"); }
        [Token(Token = "0x6018ECC")]
        [Address(RVA = "0x19CDFB0", Offset = "0x19CC9B0", VA = "0x1819CDFB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ECC token=0x6018ECC RVA=0x19CDFB0"); }
    }

    [Token(Token = "0x6018ED0")]
    [Address(RVA = "0x19CE0C0", Offset = "0x19CCAC0", VA = "0x1819CE0C0")]
    public AutoStartConnectorsManager(QuestBook quests, Profile profile, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ED0 token=0x6018ED0 RVA=0x19CE0C0");
    }

    [Token(Token = "0x6018ED1")]
    protected abstract IEnumerable<IQuestAutoStarter> CreateStartersInternal();

    [Token(Token = "0x6018ED2")]
    [Address(RVA = "0x19CE330", Offset = "0x19CCD30", VA = "0x1819CE330")]
    public void CreateStarters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ED2 token=0x6018ED2 RVA=0x19CE330");
    }

    [Token(Token = "0x6018ED3")]
    [Address(RVA = "0x19CE6F0", Offset = "0x19CD0F0", VA = "0x1819CE6F0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ED3 token=0x6018ED3 RVA=0x19CE6F0");
    }

    [Token(Token = "0x6018ED4")]
    [Address(RVA = "0x8E3730", Offset = "0x8E2130", VA = "0x1808E3730")]
    protected void RaiseAutoStartEvent(QuestTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ED4 token=0x6018ED4 RVA=0x8E3730");
    }

    [Token(Token = "0x6018ED5")]
    [Address(RVA = "0x19CEA10", Offset = "0x19CD410", VA = "0x1819CEA10")]
    private void CacheAlreadyStartedQuests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ED5 token=0x6018ED5 RVA=0x19CEA10");
    }

    [Token(Token = "0x6018ED6")]
    [Address(RVA = "0x19CEC80", Offset = "0x19CD680", VA = "0x1819CEC80")]
    protected bool CanAutoStartQuest(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ED6 token=0x6018ED6 RVA=0x19CEC80");
    }
}
