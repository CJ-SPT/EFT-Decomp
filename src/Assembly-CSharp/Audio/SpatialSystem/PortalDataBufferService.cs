// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Collections;

namespace Audio.SpatialSystem;

[Token(Token = "0x200114A")]
public class PortalDataBufferService : IDisposable
{
    [Token(Token = "0x200114B")]
    private struct PendingUpdate
    {
        [Token(Token = "0x4006A0E")]
        [FieldOffset(Offset = "0x0")]
        public short portalID;

        [Token(Token = "0x4006A0F")]
        [FieldOffset(Offset = "0x4")]
        public RoomPair.AudioPortalData data;
    }

    [Token(Token = "0x4006A08")]
    [FieldOffset(Offset = "0x10")]
    private NativeList<RoomPair.AudioPortalData> _buffer0;

    [Token(Token = "0x4006A09")]
    [FieldOffset(Offset = "0x18")]
    private NativeList<RoomPair.AudioPortalData> _buffer1;

    [Token(Token = "0x4006A0A")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<short, int> _indexMap;

    [Token(Token = "0x4006A0B")]
    [FieldOffset(Offset = "0x28")]
    private bool _usingBuffer0;

    [Token(Token = "0x4006A0C")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<PendingUpdate> _pending0;

    [Token(Token = "0x4006A0D")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<PendingUpdate> _pending1;

    [Token(Token = "0x1700114E")]
    public bool HasPendingUpdates
    {
        [Token(Token = "0x6007213")]
        [Address(RVA = "0x21DE1A0", Offset = "0x21DCBA0", VA = "0x1821DE1A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007213 token=0x6007213 RVA=0x21DE1A0"); }
    }

    [Token(Token = "0x6007214")]
    [Address(RVA = "0x21DE200", Offset = "0x21DCC00", VA = "0x1821DE200")]
    public PortalDataBufferService(int initialCapacity = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007214 token=0x6007214 RVA=0x21DE200");
    }

    [Token(Token = "0x6007215")]
    [Address(RVA = "0x21DE4B0", Offset = "0x21DCEB0", VA = "0x1821DE4B0")]
    public void AddPortal(short portalID, RoomPair.AudioPortalData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007215 token=0x6007215 RVA=0x21DE4B0");
    }

    [Token(Token = "0x6007216")]
    [Address(RVA = "0x21DE650", Offset = "0x21DD050", VA = "0x1821DE650")]
    public void UpdatePortalData(short portalID, RoomPair.AudioPortalData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007216 token=0x6007216 RVA=0x21DE650");
    }

    [Token(Token = "0x6007217")]
    [Address(RVA = "0x21DE790", Offset = "0x21DD190", VA = "0x1821DE790")]
    public NativeList<RoomPair.AudioPortalData> GetActiveList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007217 token=0x6007217 RVA=0x21DE790");
    }

    [Token(Token = "0x6007218")]
    [Address(RVA = "0x21DE7A0", Offset = "0x21DD1A0", VA = "0x1821DE7A0")]
    public void SwapBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007218 token=0x6007218 RVA=0x21DE7A0");
    }

    [Token(Token = "0x6007219")]
    [Address(RVA = "0x21DEB10", Offset = "0x21DD510", VA = "0x1821DEB10")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007219 token=0x6007219 RVA=0x21DEB10");
    }

    [Token(Token = "0x600721A")]
    [Address(RVA = "0x21DEC60", Offset = "0x21DD660", VA = "0x1821DEC60", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600721A token=0x600721A RVA=0x21DEC60");
    }

    [Token(Token = "0x600721B")]
    [Address(RVA = "0x21DECE0", Offset = "0x21DD6E0", VA = "0x1821DECE0")]
    public int GetIndex(short portalID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600721B token=0x600721B RVA=0x21DECE0");
    }
}
