// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000A7")]
[ExecuteInEditMode]
public class TOD_Components : MonoBehaviour
{
    [Token(Token = "0x4000342")]
    [FieldOffset(Offset = "0x20")]
    public GameObject Sun;

    [Token(Token = "0x4000343")]
    [FieldOffset(Offset = "0x28")]
    public GameObject Moon;

    [Token(Token = "0x4000344")]
    [FieldOffset(Offset = "0x30")]
    public GameObject Atmosphere;

    [Token(Token = "0x4000345")]
    [FieldOffset(Offset = "0x38")]
    public GameObject Clear;

    [Token(Token = "0x4000346")]
    [FieldOffset(Offset = "0x40")]
    public GameObject Space;

    [Token(Token = "0x4000347")]
    [FieldOffset(Offset = "0x48")]
    public GameObject Light;

    [Token(Token = "0x4000348")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Transform DomeTransform__BackingField;

    [Token(Token = "0x4000349")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Transform SunTransform__BackingField;

    [Token(Token = "0x400034A")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Transform MoonTransform__BackingField;

    [Token(Token = "0x400034B")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Transform LightTransform__BackingField;

    [Token(Token = "0x400034C")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Transform SpaceTransform__BackingField;

    [Token(Token = "0x400034D")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Renderer SpaceRenderer__BackingField;

    [Token(Token = "0x400034E")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Renderer AtmosphereRenderer__BackingField;

    [Token(Token = "0x400034F")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Renderer ClearRenderer__BackingField;

    [Token(Token = "0x4000350")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Renderer CloudRenderer__BackingField;

    [Token(Token = "0x4000351")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Renderer SunRenderer__BackingField;

    [Token(Token = "0x4000352")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Renderer MoonRenderer__BackingField;

    [Token(Token = "0x4000353")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private MeshFilter SpaceMeshFilter__BackingField;

    [Token(Token = "0x4000354")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private MeshFilter AtmosphereMeshFilter__BackingField;

    [Token(Token = "0x4000355")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private MeshFilter ClearMeshFilter__BackingField;

    [Token(Token = "0x4000356")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private MeshFilter CloudMeshFilter__BackingField;

    [Token(Token = "0x4000357")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private MeshFilter SunMeshFilter__BackingField;

    [Token(Token = "0x4000358")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private MeshFilter MoonMeshFilter__BackingField;

    [Token(Token = "0x4000359")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private Material SpaceMaterial__BackingField;

    [Token(Token = "0x400035A")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Material AtmosphereMaterial__BackingField;

    [Token(Token = "0x400035B")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Material ClearMaterial__BackingField;

    [Token(Token = "0x400035C")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Material CloudMaterial__BackingField;

    [Token(Token = "0x400035D")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private Material SunMaterial__BackingField;

    [Token(Token = "0x400035E")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private Material MoonMaterial__BackingField;

    [Token(Token = "0x400035F")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Light LightSource__BackingField;

    [Token(Token = "0x4000360")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private TOD_Sky Sky__BackingField;

    [Token(Token = "0x4000361")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private ITOD_Time Time__BackingField;

    [Token(Token = "0x4000362")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private TOD_Camera Camera__BackingField;

    [Token(Token = "0x4000363")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private TOD_Rays Rays__BackingField;

    [Token(Token = "0x4000364")]
    [FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private TOD_Scattering Scattering__BackingField;

    [Token(Token = "0x4000365")]
    [FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private MBOIT_Scattering MBOITScattering__BackingField;

    [Token(Token = "0x17000141")]
    public Transform DomeTransform
    {
        [Token(Token = "0x60003E9")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003E9 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DomeTransform__BackingField;
        }
        [Token(Token = "0x60003EA")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EA token=0x60003EA RVA=0x7226F0"); }
    }

    [Token(Token = "0x17000142")]
    public Transform SunTransform
    {
        [Token(Token = "0x60003EB")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003EB nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SunTransform__BackingField;
        }
        [Token(Token = "0x60003EC")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EC token=0x60003EC RVA=0x722760"); }
    }

    [Token(Token = "0x17000143")]
    public Transform MoonTransform
    {
        [Token(Token = "0x60003ED")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003ED nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoonTransform__BackingField;
        }
        [Token(Token = "0x60003EE")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EE token=0x60003EE RVA=0x7227D0"); }
    }

    [Token(Token = "0x17000144")]
    public Transform LightTransform
    {
        [Token(Token = "0x60003EF")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003EF nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LightTransform__BackingField;
        }
        [Token(Token = "0x60003F0")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F0 token=0x60003F0 RVA=0x722840"); }
    }

    [Token(Token = "0x17000145")]
    public Transform SpaceTransform
    {
        [Token(Token = "0x60003F1")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003F1 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpaceTransform__BackingField;
        }
        [Token(Token = "0x60003F2")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F2 token=0x60003F2 RVA=0x7228A0"); }
    }

    [Token(Token = "0x17000146")]
    public Renderer SpaceRenderer
    {
        [Token(Token = "0x60003F3")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003F3 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpaceRenderer__BackingField;
        }
        [Token(Token = "0x60003F4")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F4 token=0x60003F4 RVA=0x722910"); }
    }

    [Token(Token = "0x17000147")]
    public Renderer AtmosphereRenderer
    {
        [Token(Token = "0x60003F5")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003F5 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AtmosphereRenderer__BackingField;
        }
        [Token(Token = "0x60003F6")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F6 token=0x60003F6 RVA=0x722970"); }
    }

    [Token(Token = "0x17000148")]
    public Renderer ClearRenderer
    {
        [Token(Token = "0x60003F7")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003F7 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClearRenderer__BackingField;
        }
        [Token(Token = "0x60003F8")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F8 token=0x60003F8 RVA=0x7229E0"); }
    }

    [Token(Token = "0x17000149")]
    public Renderer CloudRenderer
    {
        [Token(Token = "0x60003F9")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003F9 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CloudRenderer__BackingField;
        }
        [Token(Token = "0x60003FA")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FA token=0x60003FA RVA=0x722A40"); }
    }

    [Token(Token = "0x1700014A")]
    public Renderer SunRenderer
    {
        [Token(Token = "0x60003FB")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003FB nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SunRenderer__BackingField;
        }
        [Token(Token = "0x60003FC")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FC token=0x60003FC RVA=0x722AA0"); }
    }

    [Token(Token = "0x1700014B")]
    public Renderer MoonRenderer
    {
        [Token(Token = "0x60003FD")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003FD nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoonRenderer__BackingField;
        }
        [Token(Token = "0x60003FE")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FE token=0x60003FE RVA=0x722B00"); }
    }

    [Token(Token = "0x1700014C")]
    public MeshFilter SpaceMeshFilter
    {
        [Token(Token = "0x60003FF")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003FF nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpaceMeshFilter__BackingField;
        }
        [Token(Token = "0x6000400")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000400 token=0x6000400 RVA=0x722B60"); }
    }

    [Token(Token = "0x1700014D")]
    public MeshFilter AtmosphereMeshFilter
    {
        [Token(Token = "0x6000401")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000401 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AtmosphereMeshFilter__BackingField;
        }
        [Token(Token = "0x6000402")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000402 token=0x6000402 RVA=0x722BD0"); }
    }

    [Token(Token = "0x1700014E")]
    public MeshFilter ClearMeshFilter
    {
        [Token(Token = "0x6000403")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000403 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClearMeshFilter__BackingField;
        }
        [Token(Token = "0x6000404")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000404 token=0x6000404 RVA=0x722C40"); }
    }

    [Token(Token = "0x1700014F")]
    public MeshFilter CloudMeshFilter
    {
        [Token(Token = "0x6000405")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000405 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CloudMeshFilter__BackingField;
        }
        [Token(Token = "0x6000406")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000406 token=0x6000406 RVA=0x722CB0"); }
    }

    [Token(Token = "0x17000150")]
    public MeshFilter SunMeshFilter
    {
        [Token(Token = "0x6000407")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000407 nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SunMeshFilter__BackingField;
        }
        [Token(Token = "0x6000408")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000408 token=0x6000408 RVA=0x722D20"); }
    }

    [Token(Token = "0x17000151")]
    public MeshFilter MoonMeshFilter
    {
        [Token(Token = "0x6000409")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000409 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoonMeshFilter__BackingField;
        }
        [Token(Token = "0x600040A")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040A token=0x600040A RVA=0x722D80"); }
    }

    [Token(Token = "0x17000152")]
    public Material SpaceMaterial
    {
        [Token(Token = "0x600040B")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600040B nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpaceMaterial__BackingField;
        }
        [Token(Token = "0x600040C")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040C token=0x600040C RVA=0x722DF0"); }
    }

    [Token(Token = "0x17000153")]
    public Material AtmosphereMaterial
    {
        [Token(Token = "0x600040D")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600040D nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AtmosphereMaterial__BackingField;
        }
        [Token(Token = "0x600040E")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040E token=0x600040E RVA=0x722E60"); }
    }

    [Token(Token = "0x17000154")]
    public Material ClearMaterial
    {
        [Token(Token = "0x600040F")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600040F nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClearMaterial__BackingField;
        }
        [Token(Token = "0x6000410")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000410 token=0x6000410 RVA=0x722ED0"); }
    }

    [Token(Token = "0x17000155")]
    public Material CloudMaterial
    {
        [Token(Token = "0x6000411")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000411 nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CloudMaterial__BackingField;
        }
        [Token(Token = "0x6000412")]
        [Address(RVA = "0x722F40", Offset = "0x721940", VA = "0x180722F40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000412 token=0x6000412 RVA=0x722F40"); }
    }

    [Token(Token = "0x17000156")]
    public Material SunMaterial
    {
        [Token(Token = "0x6000413")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000413 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SunMaterial__BackingField;
        }
        [Token(Token = "0x6000414")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000414 token=0x6000414 RVA=0x722FB0"); }
    }

    [Token(Token = "0x17000157")]
    public Material MoonMaterial
    {
        [Token(Token = "0x6000415")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000415 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoonMaterial__BackingField;
        }
        [Token(Token = "0x6000416")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000416 token=0x6000416 RVA=0x723020"); }
    }

    [Token(Token = "0x17000158")]
    public Light LightSource
    {
        [Token(Token = "0x6000417")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000417 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LightSource__BackingField;
        }
        [Token(Token = "0x6000418")]
        [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000418 token=0x6000418 RVA=0x723090"); }
    }

    [Token(Token = "0x17000159")]
    public TOD_Sky Sky
    {
        [Token(Token = "0x6000419")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000419 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Sky__BackingField;
        }
        [Token(Token = "0x600041A")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041A token=0x600041A RVA=0x7230F0"); }
    }

    [Token(Token = "0x1700015A")]
    public ITOD_Time Time
    {
        [Token(Token = "0x600041B")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600041B nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Time__BackingField;
        }
        [Token(Token = "0x600041C")]
        [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041C token=0x600041C RVA=0x723150"); }
    }

    [Token(Token = "0x1700015B")]
    public TOD_Camera Camera
    {
        [Token(Token = "0x600041D")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600041D nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Camera__BackingField;
        }
        [Token(Token = "0x600041E")]
        [Address(RVA = "0x7231C0", Offset = "0x721BC0", VA = "0x1807231C0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041E token=0x600041E RVA=0x7231C0"); }
    }

    [Token(Token = "0x1700015C")]
    public TOD_Rays Rays
    {
        [Token(Token = "0x600041F")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600041F nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Rays__BackingField;
        }
        [Token(Token = "0x6000420")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000420 token=0x6000420 RVA=0x723230"); }
    }

    [Token(Token = "0x1700015D")]
    public TOD_Scattering Scattering
    {
        [Token(Token = "0x6000421")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000421 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Scattering__BackingField;
        }
        [Token(Token = "0x6000422")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000422 token=0x6000422 RVA=0x7232A0"); }
    }

    [Token(Token = "0x1700015E")]
    public MBOIT_Scattering MBOITScattering
    {
        [Token(Token = "0x6000423")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000423 nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MBOITScattering__BackingField;
        }
        [Token(Token = "0x6000424")]
        [Address(RVA = "0x723310", Offset = "0x721D10", VA = "0x180723310")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000424 token=0x6000424 RVA=0x723310"); }
    }

    [Token(Token = "0x6000425")]
    [Address(RVA = "0x723370", Offset = "0x721D70", VA = "0x180723370")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000425 token=0x6000425 RVA=0x723370");
    }

    [Token(Token = "0x6000426")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TOD_Components()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000426 token=0x6000426 RVA=0x6C3700");
    }
}
