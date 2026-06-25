using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020001F5 RID: 501
	[Token(Token = "0x20001F5")]
	public class SupportedRenderingFeatures
	{
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B8")]
		public static SupportedRenderingFeatures active
		{
			[Token(Token = "0x60008C7")]
			[Address(RVA = "0xA32330", Offset = "0xA31730", VA = "0x10A32330")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008C8")]
			[Address(RVA = "0xA323F0", Offset = "0xA317F0", VA = "0x10A323F0")]
			set
			{
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00006630 File Offset: 0x00004830
		[Token(Token = "0x170001B9")]
		public SupportedRenderingFeatures.LightmapMixedBakeModes defaultMixedLightingModes
		{
			[Token(Token = "0x60008C9")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return SupportedRenderingFeatures.LightmapMixedBakeModes.None;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x00006648 File Offset: 0x00004848
		[Token(Token = "0x170001BA")]
		public SupportedRenderingFeatures.LightmapMixedBakeModes mixedLightingModes
		{
			[Token(Token = "0x60008CA")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return SupportedRenderingFeatures.LightmapMixedBakeModes.None;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x00006660 File Offset: 0x00004860
		[Token(Token = "0x170001BB")]
		public LightmapBakeType lightmapBakeTypes
		{
			[Token(Token = "0x60008CB")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return (LightmapBakeType)0;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x00006678 File Offset: 0x00004878
		[Token(Token = "0x170001BC")]
		public LightmapsMode lightmapsModes
		{
			[Token(Token = "0x60008CC")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return LightmapsMode.NonDirectional;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x00006690 File Offset: 0x00004890
		[Token(Token = "0x170001BD")]
		public bool enlighten
		{
			[Token(Token = "0x60008CD")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x000066A8 File Offset: 0x000048A8
		[Token(Token = "0x170001BE")]
		public bool autoAmbientProbeBaking
		{
			[Token(Token = "0x60008CE")]
			[Address(RVA = "0x5FDE10", Offset = "0x5FD210", VA = "0x105FDE10")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x000066C0 File Offset: 0x000048C0
		[Token(Token = "0x170001BF")]
		public bool autoDefaultReflectionProbeBaking
		{
			[Token(Token = "0x60008CF")]
			[Address(RVA = "0x615810", Offset = "0x614C10", VA = "0x10615810")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D0")]
		[Address(RVA = "0xA31910", Offset = "0xA30D10", VA = "0x10A31910")]
		[RequiredByNativeCode]
		internal static void FallbackMixedLightingModeByRef(IntPtr fallbackModePtr)
		{
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x000066D8 File Offset: 0x000048D8
		[Token(Token = "0x60008D1")]
		[Address(RVA = "0xA320B0", Offset = "0xA314B0", VA = "0x10A320B0")]
		internal static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode)
		{
			return default(bool);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D2")]
		[Address(RVA = "0xA31F80", Offset = "0xA31380", VA = "0x10A31F80")]
		[RequiredByNativeCode]
		internal static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, IntPtr isSupportedPtr)
		{
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x000066F0 File Offset: 0x000048F0
		[Token(Token = "0x60008D3")]
		[Address(RVA = "0xA31CD0", Offset = "0xA310D0", VA = "0x10A31CD0")]
		internal static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType)
		{
			return default(bool);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D4")]
		[Address(RVA = "0xA31B90", Offset = "0xA30F90", VA = "0x10A31B90")]
		[RequiredByNativeCode]
		internal static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, IntPtr isSupportedPtr)
		{
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D5")]
		[Address(RVA = "0xA31F00", Offset = "0xA31300", VA = "0x10A31F00")]
		[RequiredByNativeCode]
		internal static void IsLightmapsModeSupportedByRef(LightmapsMode mode, IntPtr isSupportedPtr)
		{
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D6")]
		[Address(RVA = "0xA31E60", Offset = "0xA31260", VA = "0x10A31E60")]
		[RequiredByNativeCode]
		internal static void IsLightmapperSupportedByRef(int lightmapper, IntPtr isSupportedPtr)
		{
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D7")]
		[Address(RVA = "0xA31AB0", Offset = "0xA30EB0", VA = "0x10A31AB0")]
		[RequiredByNativeCode]
		internal static void IsAutoAmbientProbeBakingSupported(IntPtr isSupportedPtr)
		{
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D8")]
		[Address(RVA = "0xA31B20", Offset = "0xA30F20", VA = "0x10A31B20")]
		[RequiredByNativeCode]
		internal static void IsAutoDefaultReflectionProbeBakingSupported(IntPtr isSupportedPtr)
		{
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D9")]
		[Address(RVA = "0xA318F0", Offset = "0xA30CF0", VA = "0x10A318F0")]
		[RequiredByNativeCode]
		internal static void FallbackLightmapperByRef(IntPtr lightmapperPtr)
		{
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008DA")]
		[Address(RVA = "0xA322D0", Offset = "0xA316D0", VA = "0x10A322D0")]
		public SupportedRenderingFeatures()
		{
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008DB")]
		[Address(RVA = "0xA32240", Offset = "0xA31640", VA = "0x10A32240")]
		static SupportedRenderingFeatures()
		{
		}

		// Token: 0x040005AF RID: 1455
		[Token(Token = "0x40005AF")]
		private static SupportedRenderingFeatures s_Active;

		// Token: 0x040005B0 RID: 1456
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005B0")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private SupportedRenderingFeatures.ReflectionProbeModes <reflectionProbeModes>k__BackingField;

		// Token: 0x040005B1 RID: 1457
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005B1")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private SupportedRenderingFeatures.LightmapMixedBakeModes <defaultMixedLightingModes>k__BackingField;

		// Token: 0x040005B2 RID: 1458
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005B2")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private SupportedRenderingFeatures.LightmapMixedBakeModes <mixedLightingModes>k__BackingField;

		// Token: 0x040005B3 RID: 1459
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005B3")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private LightmapBakeType <lightmapBakeTypes>k__BackingField;

		// Token: 0x040005B4 RID: 1460
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005B4")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private LightmapsMode <lightmapsModes>k__BackingField;

		// Token: 0x040005B5 RID: 1461
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40005B5")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <enlighten>k__BackingField;

		// Token: 0x040005B6 RID: 1462
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005B6")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <lightProbeProxyVolumes>k__BackingField;

		// Token: 0x040005B7 RID: 1463
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005B7")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <motionVectors>k__BackingField;

		// Token: 0x040005B8 RID: 1464
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005B8")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <receiveShadows>k__BackingField;

		// Token: 0x040005B9 RID: 1465
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005B9")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <reflectionProbes>k__BackingField;

		// Token: 0x040005BA RID: 1466
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005BA")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <rendererPriority>k__BackingField;

		// Token: 0x040005BB RID: 1467
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005BB")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <terrainDetailUnsupported>k__BackingField;

		// Token: 0x040005BC RID: 1468
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005BC")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <overridesEnvironmentLighting>k__BackingField;

		// Token: 0x040005BD RID: 1469
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005BD")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <overridesFog>k__BackingField;

		// Token: 0x040005BE RID: 1470
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005BE")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <overridesOtherLightingSettings>k__BackingField;

		// Token: 0x040005BF RID: 1471
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005BF")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <editableMaterialRenderQueue>k__BackingField;

		// Token: 0x040005C0 RID: 1472
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005C0")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <overridesLODBias>k__BackingField;

		// Token: 0x040005C1 RID: 1473
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005C1")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <overridesMaximumLODLevel>k__BackingField;

		// Token: 0x040005C2 RID: 1474
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005C2")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <autoAmbientProbeBaking>k__BackingField;

		// Token: 0x040005C3 RID: 1475
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005C3")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <autoDefaultReflectionProbeBaking>k__BackingField;

		// Token: 0x020001F6 RID: 502
		[Token(Token = "0x20001F6")]
		[Flags]
		public enum ReflectionProbeModes
		{
			// Token: 0x040005C5 RID: 1477
			[Token(Token = "0x40005C5")]
			None = 0,
			// Token: 0x040005C6 RID: 1478
			[Token(Token = "0x40005C6")]
			Rotation = 1
		}

		// Token: 0x020001F7 RID: 503
		[Token(Token = "0x20001F7")]
		[Flags]
		public enum LightmapMixedBakeModes
		{
			// Token: 0x040005C8 RID: 1480
			[Token(Token = "0x40005C8")]
			None = 0,
			// Token: 0x040005C9 RID: 1481
			[Token(Token = "0x40005C9")]
			IndirectOnly = 1,
			// Token: 0x040005CA RID: 1482
			[Token(Token = "0x40005CA")]
			Subtractive = 2,
			// Token: 0x040005CB RID: 1483
			[Token(Token = "0x40005CB")]
			Shadowmask = 4
		}
	}
}
