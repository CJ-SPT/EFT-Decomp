// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B37")]
public abstract class NetworkPlayer : Player
{
    [Serializable]
    [Token(Token = "0x2001B38")]
    public struct ClientShot
    {
        [Token(Token = "0x4009EA4")]
        [FieldOffset(Offset = "0x0")]
        public bool Approved;

        [Token(Token = "0x4009EA5")]
        [FieldOffset(Offset = "0x4")]
        public int BodyPart;

        [Token(Token = "0x4009EA6")]
        [FieldOffset(Offset = "0x8")]
        public float Damage;

        [Token(Token = "0x4009EA7")]
        [FieldOffset(Offset = "0xC")]
        public float LeftBodyPartHealth;

        [Token(Token = "0x4009EA8")]
        [FieldOffset(Offset = "0x10")]
        public string TargetName;

        [Token(Token = "0x600B265")]
        [Address(RVA = "0x82DEE0", Offset = "0x82C8E0", VA = "0x18082DEE0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B265 token=0x600B265 RVA=0x82DEE0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001B39")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4009EA9")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4009EAA")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, Item> _003C_003E9__17_0;

        [Token(Token = "0x600B266")]
        [Address(RVA = "0x82E160", Offset = "0x82CB60", VA = "0x18082E160")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B266 token=0x600B266 RVA=0x82E160");
        }

        [Token(Token = "0x600B267")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B267 token=0x600B267 RVA=0x6C2000");
        }

        [Token(Token = "0x600B268")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CProcessPoisonResourceChange_003Eb__17_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B268 token=0x600B268 RVA=0x7BF060");
        }
    }

    [Token(Token = "0x2001B3A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4009EAB")]
        [FieldOffset(Offset = "0x10")]
        public string id;

        [Token(Token = "0x600B269")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B269 token=0x600B269 RVA=0x6C2000");
        }

        [Token(Token = "0x600B26A")]
        [Address(RVA = "0x82E200", Offset = "0x82CC00", VA = "0x18082E200")]
        internal bool _003CProcessPoisonResourceChange_003Eb__1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B26A token=0x600B26A RVA=0x82E200");
        }

        [Token(Token = "0x600B26B")]
        [Address(RVA = "0x82E250", Offset = "0x82CC50", VA = "0x18082E250")]
        internal bool _003CProcessPoisonResourceChange_003Eb__2(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B26B token=0x600B26B RVA=0x82E250");
        }
    }

    [Token(Token = "0x4009EA1")]
    [FieldOffset(Offset = "0x0")]
    public static readonly EPhraseTrigger[] LocalPhrases;

    [Token(Token = "0x4009EA2")]
    [FieldOffset(Offset = "0xCB8")]
    [CompilerGenerated]
    private bool IsVisible__BackingField;

    [Token(Token = "0x4009EA3")]
    [FieldOffset(Offset = "0xCC0")]
    [CompilerGenerated]
    private IFrameIndexer FrameIndexer__BackingField;

    [Token(Token = "0x17001AC0")]
    public override bool IsVisible
    {
        [Token(Token = "0x600B256")]
        [Address(RVA = "0x82CED0", Offset = "0x82B8D0", VA = "0x18082CED0", Slot = "184")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B256 nativeRVA=0x82CED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisible__BackingField;
        }
        [Token(Token = "0x600B257")]
        [Address(RVA = "0x82CEE0", Offset = "0x82B8E0", VA = "0x18082CEE0", Slot = "185")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B257 nativeRVA=0x82CEE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVisible__BackingField = value;
        }
    }

    [Token(Token = "0x17001AC1")]
    public override AbstractHandsController HandsController
    {
        [Token(Token = "0x600B258")]
        [Address(RVA = "0x82CEF0", Offset = "0x82B8F0", VA = "0x18082CEF0", Slot = "164")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B258 token=0x600B258 RVA=0x82CEF0"); }
        [Token(Token = "0x600B259")]
        [Address(RVA = "0x82CF00", Offset = "0x82B900", VA = "0x18082CF00", Slot = "165")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B259 token=0x600B259 RVA=0x82CF00"); }
    }

    [Token(Token = "0x17001AC2")]
    internal new abstract PlayerInventoryController InventoryController
    {
        [Token(Token = "0x600B25A")]
        get;
    }

    [Token(Token = "0x17001AC3")]
    protected IFrameIndexer FrameIndexer
    {
        [Token(Token = "0x600B25C")]
        [Address(RVA = "0x82CF70", Offset = "0x82B970", VA = "0x18082CF70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B25C nativeRVA=0x82CF70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FrameIndexer__BackingField;
        }
        [Token(Token = "0x600B25D")]
        [Address(RVA = "0x82CF80", Offset = "0x82B980", VA = "0x18082CF80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B25D token=0x600B25D RVA=0x82CF80"); }
    }

    [Token(Token = "0x600B255")]
    internal static T CreateNetworkPlayer<T>(
        GameWorld gameWorld,
        ResourceKey assetName,
        int playerId,
        Vector3 position,
        string prefix,
        IFrameIndexer frameIndexer,
        EUpdateQueue updateQueue,
        EUpdateMode armsUpdateMode,
        EUpdateMode bodyUpdateMode,
        CharacterControllerSpawner.Mode characterControllerMode,
        Func<float> getSensitivity,
        Func<float> getAimingSensitivity,
        bool isThirdPerson,
        bool useSimplifiedSkeleton = false
    )
        where T : NetworkPlayer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B255 token=0x600B255 RVA=unavailable");
    }

    [Token(Token = "0x600B25B")]
    [Address(RVA = "0x82CF20", Offset = "0x82B920", VA = "0x18082CF20", Slot = "163")]
    public override void OnDeserializeFromServer(byte channelId, IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B25B token=0x600B25B RVA=0x82CF20");
    }

    [Token(Token = "0x600B25E")]
    [Address(RVA = "0x82CFE0", Offset = "0x82B9E0", VA = "0x18082CFE0", Slot = "245")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B25E token=0x600B25E RVA=0x82CFE0");
    }

    [Token(Token = "0x600B25F")]
    [Address(RVA = "0x82D050", Offset = "0x82BA50", VA = "0x18082D050")]
    protected void ProcessPoisonResourceChange(string id, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B25F token=0x600B25F RVA=0x82D050");
    }

    [Token(Token = "0x600B260")]
    [Address(RVA = "0x82D570", Offset = "0x82BF70", VA = "0x18082D570")]
    protected void ProcessArmorPointsChange(string id, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B260 token=0x600B260 RVA=0x82D570");
    }

    [Token(Token = "0x600B261")]
    [Address(RVA = "0x82D990", Offset = "0x82C390", VA = "0x18082D990")]
    protected void ProcessChangeSkillExperience(ChangeSkillExperiencePacket? packet, bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B261 token=0x600B261 RVA=0x82D990");
    }

    [Token(Token = "0x600B262")]
    [Address(RVA = "0x82DC00", Offset = "0x82C600", VA = "0x18082DC00")]
    protected void ProcessChangeMasteringExperience(ChangeMasteringExperiencePacket? packet, bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B262 token=0x600B262 RVA=0x82DC00");
    }

    [Token(Token = "0x600B263")]
    [Address(RVA = "0x82DDB0", Offset = "0x82C7B0", VA = "0x18082DDB0")]
    protected NetworkPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B263 token=0x600B263 RVA=0x82DDB0");
    }

    [Token(Token = "0x600B264")]
    [Address(RVA = "0x82DE00", Offset = "0x82C800", VA = "0x18082DE00")]
    static NetworkPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B264 token=0x600B264 RVA=0x82DE00");
    }
}
