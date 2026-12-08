// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x200071B")]
internal class BackendRequestParams
{
    [Token(Token = "0x4002A5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly Dictionary<ETransportProtocolType, string> TransportPrefixes;

    [Token(Token = "0x4002A5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public string BackendName;

    [Token(Token = "0x4002A5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public string BackendMethod;

    [Token(Token = "0x4002A5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public string Method;

    [Token(Token = "0x4002A60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public string[] FallbackBackendNames;

    [Token(Token = "0x4002A61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public bool ShouldUseCache;

    [Token(Token = "0x4002A62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public string OverrideCacheId;

    [Token(Token = "0x4002A63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public object DefaultObjectInCaseOfCache;

    [Token(Token = "0x4002A64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public object Params;

    [Token(Token = "0x4002A65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public Dictionary<string, string> Headers;

    [Token(Token = "0x4002A66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public byte? Retries;

    [Token(Token = "0x4002A67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    public int TimeoutSeconds;

    [Token(Token = "0x4002A68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public ERequestHandlingMode HandlingMode;

    [Token(Token = "0x4002A69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    public bool RunInMainThread;

    [Token(Token = "0x4002A6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x65")]
    public bool IgnoreResponseBody;

    [Token(Token = "0x4002A6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x66")]
    public bool CompleteOnConfirm;

    [Token(Token = "0x4002A6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private object m_CachedObject;

    [Token(Token = "0x4002A6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private IBackendCache m_BackendCache;

    [Token(Token = "0x4002A6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private byte[] m_Data;

    [Token(Token = "0x4002A6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private string m_ParamsJsonText;

    [Token(Token = "0x4002A70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private string m_QueryString;

    [Token(Token = "0x4002A71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private byte m_SelectedURLIndex;

    [Token(Token = "0x4002A72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x91")]
    private byte m_CurrentRetryCycle;

    [Token(Token = "0x4002A73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x92")]
    private byte m_RetryIndex;

    [Token(Token = "0x4002A74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private long RequestId__BackingField;

    [Token(Token = "0x4002A75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private ETransportProtocolType ProtocolType__BackingField;

    [Token(Token = "0x4002A76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private string CachedETag__BackingField;

    [Token(Token = "0x4002A77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private string IncomingETag__BackingField;

    [Token(Token = "0x4002A78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private string CacheMatchedLogMarker__BackingField;

    [Token(Token = "0x170008AA")]
    public long RequestId
    {
        [Token(Token = "0x600343B")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600343B token=0x600343B RVA=0x702D40"); }
        [Token(Token = "0x600343C")]
        [Address(RVA = "0x1C1CDA0", Offset = "0x1C1B7A0", VA = "0x181C1CDA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600343C token=0x600343C RVA=0x1C1CDA0"); }
    }

    [Token(Token = "0x170008AB")]
    public ETransportProtocolType ProtocolType
    {
        [Token(Token = "0x600343D")]
        [Address(RVA = "0x7298B0", Offset = "0x7282B0", VA = "0x1807298B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600343D nativeRVA=0x7298B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProtocolType__BackingField;
        }
        [Token(Token = "0x600343E")]
        [Address(RVA = "0x7298C0", Offset = "0x7282C0", VA = "0x1807298C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600343E nativeRVA=0x7298C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ProtocolType__BackingField = value;
        }
    }

    [Token(Token = "0x170008AC")]
    public string CachedETag
    {
        [Token(Token = "0x600343F")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600343F nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedETag__BackingField;
        }
        [Token(Token = "0x6003440")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003440 token=0x6003440 RVA=0x722B60"); }
    }

    [Token(Token = "0x170008AD")]
    public string IncomingETag
    {
        [Token(Token = "0x6003441")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003441 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IncomingETag__BackingField;
        }
        [Token(Token = "0x6003442")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003442 token=0x6003442 RVA=0x722BD0"); }
    }

    [Token(Token = "0x170008AE")]
    public bool CacheValidationConfigured
    {
        [Token(Token = "0x6003443")]
        [Address(RVA = "0x145FDE0", Offset = "0x145E7E0", VA = "0x18145FDE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003443 token=0x6003443 RVA=0x145FDE0"); }
    }

    [Token(Token = "0x170008AF")]
    public string CacheMatchedLogMarker
    {
        [Token(Token = "0x6003444")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003444 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CacheMatchedLogMarker__BackingField;
        }
        [Token(Token = "0x6003445")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003445 token=0x6003445 RVA=0x722C40"); }
    }

    [Token(Token = "0x170008B0")]
    public byte[] Data
    {
        [Token(Token = "0x6003446")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06003446 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_Data;
        }
    }

    [Token(Token = "0x170008B1")]
    public string ParamsJsonText
    {
        [Token(Token = "0x6003447")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x06003447 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_ParamsJsonText;
        }
    }

    [Token(Token = "0x170008B2")]
    public string MainURLNamePath
    {
        [Token(Token = "0x6003448")]
        [Address(RVA = "0x1C1CDB0", Offset = "0x1C1B7B0", VA = "0x181C1CDB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003448 token=0x6003448 RVA=0x1C1CDB0"); }
    }

    [Token(Token = "0x170008B3")]
    public string MainURLFull
    {
        [Token(Token = "0x6003449")]
        [Address(RVA = "0x1C1CDC0", Offset = "0x1C1B7C0", VA = "0x181C1CDC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003449 token=0x6003449 RVA=0x1C1CDC0"); }
    }

    [Token(Token = "0x170008B4")]
    public string CurSelectedURLNamePath
    {
        [Token(Token = "0x600344A")]
        [Address(RVA = "0x1C1CE80", Offset = "0x1C1B880", VA = "0x181C1CE80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600344A token=0x600344A RVA=0x1C1CE80"); }
    }

    [Token(Token = "0x170008B5")]
    public string CurSelectedURLFull
    {
        [Token(Token = "0x600344B")]
        [Address(RVA = "0x1C1CF60", Offset = "0x1C1B960", VA = "0x181C1CF60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600344B token=0x600344B RVA=0x1C1CF60"); }
    }

    [Token(Token = "0x170008B6")]
    public byte CurrentRetryCycle
    {
        [Token(Token = "0x600344C")]
        [Address(RVA = "0x1C1D0E0", Offset = "0x1C1BAE0", VA = "0x181C1D0E0")]
        get
        {
            // Reimplemented token=0x0600344C nativeRVA=0x1C1D0E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_CurrentRetryCycle;
        }
    }

    [Token(Token = "0x170008B7")]
    private string CacheID
    {
        [Token(Token = "0x600344D")]
        [Address(RVA = "0x1C1D0F0", Offset = "0x1C1BAF0", VA = "0x181C1D0F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600344D token=0x600344D RVA=0x1C1D0F0"); }
    }

    [Token(Token = "0x600343A")]
    [Address(RVA = "0x1C1C600", Offset = "0x1C1B000", VA = "0x181C1C600")]
    public static BackendRequestParams CreateFromLegacyParams(SendRequest legacyParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600343A token=0x600343A RVA=0x1C1C600");
    }

    [Token(Token = "0x600344E")]
    [Address(RVA = "0x1C1D110", Offset = "0x1C1BB10", VA = "0x181C1D110")]
    public void SetupIdAndProtocol(long id, ETransportProtocolType protocol)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600344E token=0x600344E RVA=0x1C1D110");
    }

    [Token(Token = "0x600344F")]
    [Address(RVA = "0x1C1D120", Offset = "0x1C1BB20", VA = "0x181C1D120")]
    public void SetupCacheValidation(BackendCache cache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600344F token=0x600344F RVA=0x1C1D120");
    }

    [Token(Token = "0x6003450")]
    public T ParseCachedData<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003450 token=0x6003450 RVA=unavailable");
    }

    [Token(Token = "0x6003451")]
    [Address(RVA = "0x1C1D280", Offset = "0x1C1BC80", VA = "0x181C1D280")]
    public void SetupDataBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003451 token=0x6003451 RVA=0x1C1D280");
    }

    [Token(Token = "0x6003452")]
    [Address(RVA = "0x1C1D520", Offset = "0x1C1BF20", VA = "0x181C1D520")]
    private static bool HasQueryParameters(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003452 token=0x6003452 RVA=0x1C1D520");
    }

    [Token(Token = "0x6003453")]
    [Address(RVA = "0x1C1D560", Offset = "0x1C1BF60", VA = "0x181C1D560")]
    private static string AppendQueryParameter(string path, string name, string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003453 token=0x6003453 RVA=0x1C1D560");
    }

    [Token(Token = "0x6003454")]
    [Address(RVA = "0x1C1D700", Offset = "0x1C1C100", VA = "0x181C1D700")]
    private static string BuildQueryString(object paramsObj, string basePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003454 token=0x6003454 RVA=0x1C1D700");
    }

    [Token(Token = "0x6003455")]
    public void SaveResponseToCache<T>(T parsedData, [Optional] string etag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003455 token=0x6003455 RVA=unavailable");
    }

    [Token(Token = "0x6003456")]
    [Address(RVA = "0x1C1DA20", Offset = "0x1C1C420", VA = "0x181C1DA20")]
    public void IncreaseRetryIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003456 token=0x6003456 RVA=0x1C1DA20");
    }

    [Token(Token = "0x6003457")]
    [Address(RVA = "0x1C1DA90", Offset = "0x1C1C490", VA = "0x181C1DA90")]
    public BackendRequestParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003457 token=0x6003457 RVA=0x1C1DA90");
    }

    [Token(Token = "0x6003458")]
    [Address(RVA = "0x1C1DBF0", Offset = "0x1C1C5F0", VA = "0x181C1DBF0")]
    static BackendRequestParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003458 token=0x6003458 RVA=0x1C1DBF0");
    }
}
