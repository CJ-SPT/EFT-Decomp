// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using EFT.Weather;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016D1")]
public abstract class AbstractGameSession : AbstractSession
{
    [Token(Token = "0x20016D2")]
    internal sealed class AcceptRequest : ISerializableMessage
    {
        [Token(Token = "0x4008864")]
        [FieldOffset(Offset = "0x10")]
        internal string ProfileId;

        [Token(Token = "0x4008865")]
        [FieldOffset(Offset = "0x18")]
        internal string Token;

        [Token(Token = "0x4008866")]
        [FieldOffset(Offset = "0x20")]
        internal bool ObserveOnly;

        [Token(Token = "0x4008867")]
        [FieldOffset(Offset = "0x28")]
        internal byte[] OpenEncryptionKey;

        [Token(Token = "0x4008868")]
        [FieldOffset(Offset = "0x30")]
        internal int OpenEncryptionKeyLength;

        [Token(Token = "0x4008869")]
        [FieldOffset(Offset = "0x38")]
        internal string LocationId;

        [Token(Token = "0x60094D0")]
        [Address(RVA = "0x24F2380", Offset = "0x24F0D80", VA = "0x1824F2380", Slot = "5")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D0 token=0x60094D0 RVA=0x24F2380");
        }

        [Token(Token = "0x60094D1")]
        [Address(RVA = "0x24F25A0", Offset = "0x24F0FA0", VA = "0x1824F25A0", Slot = "4")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D1 token=0x60094D1 RVA=0x24F25A0");
        }

        [Token(Token = "0x60094D2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AcceptRequest()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D2 token=0x60094D2 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20016D3")]
    internal class TraceMessageBase : ISerializableMessage
    {
        [Token(Token = "0x400886A")]
        [FieldOffset(Offset = "0x10")]
        public byte TracerId;

        [Token(Token = "0x400886B")]
        [FieldOffset(Offset = "0x18")]
        public string[] Context;

        [Token(Token = "0x60094D3")]
        [Address(RVA = "0x24F26E0", Offset = "0x24F10E0", VA = "0x1824F26E0", Slot = "5")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D3 token=0x60094D3 RVA=0x24F26E0");
        }

        [Token(Token = "0x60094D4")]
        [Address(RVA = "0x24F28F0", Offset = "0x24F12F0", VA = "0x1824F28F0", Slot = "4")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D4 token=0x60094D4 RVA=0x24F28F0");
        }

        [Token(Token = "0x60094D5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TraceMessageBase()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D5 token=0x60094D5 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20016D4")]
    internal sealed class TraceMessage : TraceMessageBase
    {
        [Token(Token = "0x400886C")]
        [FieldOffset(Offset = "0x20")]
        public string Message;

        [Token(Token = "0x60094D6")]
        [Address(RVA = "0x24F2A50", Offset = "0x24F1450", VA = "0x1824F2A50")]
        public new void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D6 token=0x60094D6 RVA=0x24F2A50");
        }

        [Token(Token = "0x60094D7")]
        [Address(RVA = "0x24F2AD0", Offset = "0x24F14D0", VA = "0x1824F2AD0")]
        public new void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D7 token=0x60094D7 RVA=0x24F2AD0");
        }

        [Token(Token = "0x60094D8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TraceMessage()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D8 token=0x60094D8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20016D5")]
    internal sealed class TraceMessageWithCode : TraceMessageBase
    {
        [Token(Token = "0x400886D")]
        [FieldOffset(Offset = "0x20")]
        public ETraceCode Code;

        [Token(Token = "0x60094D9")]
        [Address(RVA = "0x24F2B10", Offset = "0x24F1510", VA = "0x1824F2B10")]
        public new void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094D9 token=0x60094D9 RVA=0x24F2B10");
        }

        [Token(Token = "0x60094DA")]
        [Address(RVA = "0x24F2B80", Offset = "0x24F1580", VA = "0x1824F2B80")]
        public new void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094DA token=0x60094DA RVA=0x24F2B80");
        }

        [Token(Token = "0x60094DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TraceMessageWithCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094DB token=0x60094DB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20016D6")]
    internal sealed class AcceptResponse : ISerializableMessage
    {
        [Token(Token = "0x400886E")]
        [FieldOffset(Offset = "0x10")]
        internal bool EncryptionEnabled;

        [Token(Token = "0x400886F")]
        [FieldOffset(Offset = "0x11")]
        internal bool DecryptionEnabled;

        [Token(Token = "0x4008870")]
        [FieldOffset(Offset = "0x18")]
        internal GameDateTime GameDateTime;

        [Token(Token = "0x4008871")]
        [FieldOffset(Offset = "0x20")]
        internal byte[] Prefabs;

        [Token(Token = "0x4008872")]
        [FieldOffset(Offset = "0x28")]
        internal byte[] Customizations;

        [Token(Token = "0x4008873")]
        [FieldOffset(Offset = "0x30")]
        internal byte[] Weather;

        [Token(Token = "0x4008874")]
        [FieldOffset(Offset = "0x38")]
        internal ESeason Season;

        [Token(Token = "0x4008875")]
        [FieldOffset(Offset = "0x40")]
        internal SeasonsSettings SeasonsSettings;

        [Token(Token = "0x4008876")]
        [FieldOffset(Offset = "0x48")]
        internal bool CanRespawn;

        [Token(Token = "0x4008877")]
        [FieldOffset(Offset = "0x4C")]
        internal EMemberCategory MemberCategory;

        [Token(Token = "0x4008878")]
        [FieldOffset(Offset = "0x50")]
        internal float FixedDeltaTime;

        [Token(Token = "0x4008879")]
        [FieldOffset(Offset = "0x58")]
        internal byte[] Interactables;

        [Token(Token = "0x400887A")]
        [FieldOffset(Offset = "0x60")]
        internal byte[] AnticheatSession;

        [Token(Token = "0x400887B")]
        [FieldOffset(Offset = "0x68")]
        internal Bounds PositionQuantizer;

        [Token(Token = "0x400887C")]
        [FieldOffset(Offset = "0x80")]
        internal ushort SaberServerAnticheatPort;

        [Token(Token = "0x400887D")]
        [FieldOffset(Offset = "0x84")]
        internal ENetLogsLevel LogsLevel;

        [Token(Token = "0x400887E")]
        [FieldOffset(Offset = "0x88")]
        internal GitVersion GitVersion;

        [Token(Token = "0x400887F")]
        [FieldOffset(Offset = "0x90")]
        internal bool SpeedLimitsEnabled;

        [Token(Token = "0x4008880")]
        [FieldOffset(Offset = "0x98")]
        internal SpeedLimiter.Config SpeedLimits;

        [Token(Token = "0x4008881")]
        [FieldOffset(Offset = "0xA0")]
        internal VoipSettings VoipSettings;

        [Token(Token = "0x60094DC")]
        [Address(RVA = "0x24F2BD0", Offset = "0x24F15D0", VA = "0x1824F2BD0", Slot = "5")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094DC token=0x60094DC RVA=0x24F2BD0");
        }

        [Token(Token = "0x60094DD")]
        [Address(RVA = "0x24F34A0", Offset = "0x24F1EA0", VA = "0x1824F34A0", Slot = "4")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094DD token=0x60094DD RVA=0x24F34A0");
        }

        [Token(Token = "0x60094DE")]
        [Address(RVA = "0x24F3BD0", Offset = "0x24F25D0", VA = "0x1824F3BD0")]
        public AcceptResponse()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094DE token=0x60094DE RVA=0x24F3BD0");
        }
    }

    [Token(Token = "0x20016D7")]
    internal sealed class AcceptReject : ISerializableMessage
    {
        [Token(Token = "0x4008882")]
        internal const int LOCATION_MISMATCH_ERROR_CODE = 100500;

        [Token(Token = "0x4008883")]
        internal const int INVALID_PROFILE_ERROR_CODE = 100501;

        [Token(Token = "0x4008884")]
        internal const int INVALID_PROFILE_TOKEN_ERROR_CODE = 100502;

        [Token(Token = "0x4008885")]
        internal const int CLIENT_MESSAGING_QUEUE_ERROR_CODE = 100503;

        [Token(Token = "0x4008886")]
        [FieldOffset(Offset = "0x10")]
        internal int ErrorCode;

        [Token(Token = "0x60094DF")]
        [Address(RVA = "0x24F3C80", Offset = "0x24F2680", VA = "0x1824F3C80", Slot = "5")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094DF token=0x60094DF RVA=0x24F3C80");
        }

        [Token(Token = "0x60094E0")]
        [Address(RVA = "0x24F3CE0", Offset = "0x24F26E0", VA = "0x1824F3CE0", Slot = "4")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E0 token=0x60094E0 RVA=0x24F3CE0");
        }

        [Token(Token = "0x60094E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AcceptReject()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E1 token=0x60094E1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20016D8")]
    internal sealed class TotalProgressReport : ISerializableMessage
    {
        [Token(Token = "0x4008887")]
        [FieldOffset(Offset = "0x10")]
        internal float Progress;

        [Token(Token = "0x60094E2")]
        [Address(RVA = "0xF17390", Offset = "0xF15D90", VA = "0x180F17390", Slot = "5")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E2 token=0x60094E2 RVA=0xF17390");
        }

        [Token(Token = "0x60094E3")]
        [Address(RVA = "0xF17310", Offset = "0xF15D10", VA = "0x180F17310", Slot = "4")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E3 token=0x60094E3 RVA=0xF17310");
        }

        [Token(Token = "0x60094E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TotalProgressReport()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E4 token=0x60094E4 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20016D9")]
    internal sealed class BattlEyeAnticheatPacket : ISerializableMessage
    {
        [Token(Token = "0x4008888")]
        [FieldOffset(Offset = "0x10")]
        internal byte[] Packet;

        [Token(Token = "0x60094E5")]
        [Address(RVA = "0x24F3D60", Offset = "0x24F2760", VA = "0x1824F3D60", Slot = "4")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E5 token=0x60094E5 RVA=0x24F3D60");
        }

        [Token(Token = "0x60094E6")]
        [Address(RVA = "0x24F3DA0", Offset = "0x24F27A0", VA = "0x1824F3DA0", Slot = "5")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E6 token=0x60094E6 RVA=0x24F3DA0");
        }

        [Token(Token = "0x60094E7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BattlEyeAnticheatPacket()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E7 token=0x60094E7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20016DA")]
    internal sealed class ProfileResources : ISerializableMessage
    {
        [Token(Token = "0x4008889")]
        [FieldOffset(Offset = "0x10")]
        internal int Id;

        [Token(Token = "0x400888A")]
        [FieldOffset(Offset = "0x18")]
        internal byte[] Resources;

        [Token(Token = "0x400888B")]
        [FieldOffset(Offset = "0x20")]
        internal byte[] Customization;

        [Token(Token = "0x60094E8")]
        [Address(RVA = "0x24F3E10", Offset = "0x24F2810", VA = "0x1824F3E10", Slot = "5")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E8 token=0x60094E8 RVA=0x24F3E10");
        }

        [Token(Token = "0x60094E9")]
        [Address(RVA = "0x24F3F40", Offset = "0x24F2940", VA = "0x1824F3F40", Slot = "4")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094E9 token=0x60094E9 RVA=0x24F3F40");
        }

        [Token(Token = "0x60094EA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ProfileResources()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094EA token=0x60094EA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20016DB")]
    internal sealed class ProgressReport : ISerializableMessage
    {
        [Token(Token = "0x400888C")]
        [FieldOffset(Offset = "0x10")]
        internal string SessionId;

        [Token(Token = "0x400888D")]
        [FieldOffset(Offset = "0x18")]
        internal int Id;

        [Token(Token = "0x400888E")]
        [FieldOffset(Offset = "0x1C")]
        internal float Progress;

        [Token(Token = "0x60094EB")]
        [Address(RVA = "0x24F4010", Offset = "0x24F2A10", VA = "0x1824F4010", Slot = "5")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094EB token=0x60094EB RVA=0x24F4010");
        }

        [Token(Token = "0x60094EC")]
        [Address(RVA = "0x24F4100", Offset = "0x24F2B00", VA = "0x1824F4100", Slot = "4")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094EC token=0x60094EC RVA=0x24F4100");
        }

        [Token(Token = "0x60094ED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ProgressReport()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094ED token=0x60094ED RVA=0x6C2000");
        }
    }

    [Token(Token = "0x60094CE")]
    protected static T Create<T>(Transform parent, string name, string profileId, string token)
        where T : AbstractGameSession
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094CE token=0x60094CE RVA=unavailable");
    }

    [Token(Token = "0x60094CF")]
    [Address(RVA = "0x24F2280", Offset = "0x24F0C80", VA = "0x1824F2280")]
    protected AbstractGameSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094CF token=0x60094CF RVA=0x24F2280");
    }
}
