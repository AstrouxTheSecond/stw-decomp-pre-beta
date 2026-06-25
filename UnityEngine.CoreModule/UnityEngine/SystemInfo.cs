using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x020000E1 RID: 225
	[Token(Token = "0x20000E1")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B5E0", Offset = "0x1A9E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B5E0", Offset = "0x1A9E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B5E0", Offset = "0x1A9E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B5E0", Offset = "0x1A9E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B5E0", Offset = "0x1A9E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B5E0", Offset = "0x1A9E0")]
	public sealed class SystemInfo
	{
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000131")]
		public static string operatingSystem
		{
			[Token(Token = "0x60005E2")]
			[Address(RVA = "0xCA5270", Offset = "0xCA4670", VA = "0x10CA5270")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00005508 File Offset: 0x00003708
		[Token(Token = "0x17000132")]
		public static OperatingSystemFamily operatingSystemFamily
		{
			[Token(Token = "0x60005E3")]
			[Address(RVA = "0xCA5250", Offset = "0xCA4650", VA = "0x10CA5250")]
			get
			{
				return OperatingSystemFamily.Other;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000133")]
		public static string processorType
		{
			[Token(Token = "0x60005E4")]
			[Address(RVA = "0xCA52D0", Offset = "0xCA46D0", VA = "0x10CA52D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00005520 File Offset: 0x00003720
		[Token(Token = "0x17000134")]
		public static int processorCount
		{
			[Token(Token = "0x60005E5")]
			[Address(RVA = "0xCA52B0", Offset = "0xCA46B0", VA = "0x10CA52B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00005538 File Offset: 0x00003738
		[Token(Token = "0x17000135")]
		public static int systemMemorySize
		{
			[Token(Token = "0x60005E6")]
			[Address(RVA = "0xCA5290", Offset = "0xCA4690", VA = "0x10CA5290")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000136")]
		public static string deviceUniqueIdentifier
		{
			[Token(Token = "0x60005E7")]
			[Address(RVA = "0xCA5140", Offset = "0xCA4540", VA = "0x10CA5140")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000137")]
		public static string deviceModel
		{
			[Token(Token = "0x60005E8")]
			[Address(RVA = "0xCA5100", Offset = "0xCA4500", VA = "0x10CA5100")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00005550 File Offset: 0x00003750
		[Token(Token = "0x17000138")]
		public static DeviceType deviceType
		{
			[Token(Token = "0x60005E9")]
			[Address(RVA = "0xCA5120", Offset = "0xCA4520", VA = "0x10CA5120")]
			get
			{
				return DeviceType.Unknown;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00005568 File Offset: 0x00003768
		[Token(Token = "0x17000139")]
		public static int graphicsMemorySize
		{
			[Token(Token = "0x60005EA")]
			[Address(RVA = "0xCA51F0", Offset = "0xCA45F0", VA = "0x10CA51F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700013A")]
		public static string graphicsDeviceName
		{
			[Token(Token = "0x60005EB")]
			[Address(RVA = "0xCA5160", Offset = "0xCA4560", VA = "0x10CA5160")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00005580 File Offset: 0x00003780
		[Token(Token = "0x1700013B")]
		public static GraphicsDeviceType graphicsDeviceType
		{
			[Token(Token = "0x60005EC")]
			[Address(RVA = "0xCA5180", Offset = "0xCA4580", VA = "0x10CA5180")]
			get
			{
				return GraphicsDeviceType.OpenGL2;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00005598 File Offset: 0x00003798
		[Token(Token = "0x1700013C")]
		public static bool graphicsUVStartsAtTop
		{
			[Token(Token = "0x60005ED")]
			[Address(RVA = "0xCA5230", Offset = "0xCA4630", VA = "0x10CA5230")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700013D")]
		public static string graphicsDeviceVersion
		{
			[Token(Token = "0x60005EE")]
			[Address(RVA = "0xCA51A0", Offset = "0xCA45A0", VA = "0x10CA51A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x000055B0 File Offset: 0x000037B0
		[Token(Token = "0x1700013E")]
		public static int graphicsShaderLevel
		{
			[Token(Token = "0x60005EF")]
			[Address(RVA = "0xCA5210", Offset = "0xCA4610", VA = "0x10CA5210")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x000055C8 File Offset: 0x000037C8
		[Token(Token = "0x1700013F")]
		[Obsolete]
		public static bool supportsRenderTextures
		{
			[Token(Token = "0x60005F0")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x000055E0 File Offset: 0x000037E0
		[Token(Token = "0x17000140")]
		public static bool supportsMotionVectors
		{
			[Token(Token = "0x60005F1")]
			[Address(RVA = "0xCA5400", Offset = "0xCA4800", VA = "0x10CA5400")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x000055F8 File Offset: 0x000037F8
		[Token(Token = "0x17000141")]
		[Obsolete]
		public static bool supportsImageEffects
		{
			[Token(Token = "0x60005F2")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00005610 File Offset: 0x00003810
		[Token(Token = "0x17000142")]
		public static CopyTextureSupport copyTextureSupport
		{
			[Token(Token = "0x60005F3")]
			[Address(RVA = "0xCA50E0", Offset = "0xCA44E0", VA = "0x10CA50E0")]
			get
			{
				return CopyTextureSupport.None;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00005628 File Offset: 0x00003828
		[Token(Token = "0x17000143")]
		public static bool supportsComputeShaders
		{
			[Token(Token = "0x60005F4")]
			[Address(RVA = "0xCA53E0", Offset = "0xCA47E0", VA = "0x10CA53E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00005640 File Offset: 0x00003840
		[Token(Token = "0x17000144")]
		public static int supportedRenderTargetCount
		{
			[Token(Token = "0x60005F5")]
			[Address(RVA = "0xCA53C0", Offset = "0xCA47C0", VA = "0x10CA53C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00005658 File Offset: 0x00003858
		[Token(Token = "0x60005F6")]
		[Address(RVA = "0xCA5350", Offset = "0xCA4750", VA = "0x10CA5350")]
		private static bool IsValidEnumValue(Enum value)
		{
			return default(bool);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00005670 File Offset: 0x00003870
		[Token(Token = "0x60005F7")]
		[Address(RVA = "0xCA5420", Offset = "0xCA4820", VA = "0x10CA5420")]
		public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
		{
			return default(bool);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00005688 File Offset: 0x00003888
		[Token(Token = "0x60005F8")]
		[Address(RVA = "0xCA5550", Offset = "0xCA4950", VA = "0x10CA5550")]
		public static bool SupportsTextureFormat(TextureFormat format)
		{
			return default(bool);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005F9")]
		[Address(RVA = "0xCA5270", Offset = "0xCA4670", VA = "0x10CA5270")]
		[FreeFunction]
		private static string GetOperatingSystem()
		{
			return null;
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000056A0 File Offset: 0x000038A0
		[Token(Token = "0x60005FA")]
		[Address(RVA = "0xCA5250", Offset = "0xCA4650", VA = "0x10CA5250")]
		[FreeFunction]
		private static OperatingSystemFamily GetOperatingSystemFamily()
		{
			return OperatingSystemFamily.Other;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005FB")]
		[Address(RVA = "0xCA52D0", Offset = "0xCA46D0", VA = "0x10CA52D0")]
		[FreeFunction]
		private static string GetProcessorType()
		{
			return null;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000056B8 File Offset: 0x000038B8
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0xCA52B0", Offset = "0xCA46B0", VA = "0x10CA52B0")]
		[FreeFunction]
		private static int GetProcessorCount()
		{
			return 0;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x000056D0 File Offset: 0x000038D0
		[Token(Token = "0x60005FD")]
		[Address(RVA = "0xCA5290", Offset = "0xCA4690", VA = "0x10CA5290")]
		[FreeFunction]
		private static int GetPhysicalMemoryMB()
		{
			return 0;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005FE")]
		[Address(RVA = "0xCA5140", Offset = "0xCA4540", VA = "0x10CA5140")]
		[FreeFunction]
		private static string GetDeviceUniqueIdentifier()
		{
			return null;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005FF")]
		[Address(RVA = "0xCA5100", Offset = "0xCA4500", VA = "0x10CA5100")]
		[FreeFunction]
		private static string GetDeviceModel()
		{
			return null;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x000056E8 File Offset: 0x000038E8
		[Token(Token = "0x6000600")]
		[Address(RVA = "0xCA5120", Offset = "0xCA4520", VA = "0x10CA5120")]
		[FreeFunction]
		private static DeviceType GetDeviceType()
		{
			return DeviceType.Unknown;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00005700 File Offset: 0x00003900
		[Token(Token = "0x6000601")]
		[Address(RVA = "0xCA51F0", Offset = "0xCA45F0", VA = "0x10CA51F0")]
		[FreeFunction]
		private static int GetGraphicsMemorySize()
		{
			return 0;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000602")]
		[Address(RVA = "0xCA5160", Offset = "0xCA4560", VA = "0x10CA5160")]
		[FreeFunction]
		private static string GetGraphicsDeviceName()
		{
			return null;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00005718 File Offset: 0x00003918
		[Token(Token = "0x6000603")]
		[Address(RVA = "0xCA5180", Offset = "0xCA4580", VA = "0x10CA5180")]
		[FreeFunction]
		private static GraphicsDeviceType GetGraphicsDeviceType()
		{
			return GraphicsDeviceType.OpenGL2;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00005730 File Offset: 0x00003930
		[Token(Token = "0x6000604")]
		[Address(RVA = "0xCA5230", Offset = "0xCA4630", VA = "0x10CA5230")]
		[FreeFunction]
		private static bool GetGraphicsUVStartsAtTop()
		{
			return default(bool);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000605")]
		[Address(RVA = "0xCA51A0", Offset = "0xCA45A0", VA = "0x10CA51A0")]
		[FreeFunction]
		private static string GetGraphicsDeviceVersion()
		{
			return null;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00005748 File Offset: 0x00003948
		[Token(Token = "0x6000606")]
		[Address(RVA = "0xCA5210", Offset = "0xCA4610", VA = "0x10CA5210")]
		[FreeFunction]
		private static int GetGraphicsShaderLevel()
		{
			return 0;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00005760 File Offset: 0x00003960
		[Token(Token = "0x6000607")]
		[Address(RVA = "0xCA5400", Offset = "0xCA4800", VA = "0x10CA5400")]
		[FreeFunction]
		private static bool SupportsMotionVectors()
		{
			return default(bool);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00005778 File Offset: 0x00003978
		[Token(Token = "0x6000608")]
		[Address(RVA = "0xCA50E0", Offset = "0xCA44E0", VA = "0x10CA50E0")]
		[FreeFunction]
		private static CopyTextureSupport GetCopyTextureSupport()
		{
			return CopyTextureSupport.None;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00005790 File Offset: 0x00003990
		[Token(Token = "0x6000609")]
		[Address(RVA = "0xCA53E0", Offset = "0xCA47E0", VA = "0x10CA53E0")]
		[FreeFunction]
		private static bool SupportsComputeShaders()
		{
			return default(bool);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000057A8 File Offset: 0x000039A8
		[Token(Token = "0x600060A")]
		[Address(RVA = "0xCA53C0", Offset = "0xCA47C0", VA = "0x10CA53C0")]
		[FreeFunction]
		private static int SupportedRenderTargetCount()
		{
			return 0;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000057C0 File Offset: 0x000039C0
		[Token(Token = "0x600060B")]
		[Address(RVA = "0xCA52F0", Offset = "0xCA46F0", VA = "0x10CA52F0")]
		[FreeFunction]
		private static bool HasRenderTextureNative(RenderTextureFormat format)
		{
			return default(bool);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x000057D8 File Offset: 0x000039D8
		[Token(Token = "0x600060C")]
		[Address(RVA = "0xCA5520", Offset = "0xCA4920", VA = "0x10CA5520")]
		[FreeFunction]
		private static bool SupportsTextureFormatNative(TextureFormat format)
		{
			return default(bool);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000057F0 File Offset: 0x000039F0
		[Token(Token = "0x600060D")]
		[Address(RVA = "0xCA5320", Offset = "0xCA4720", VA = "0x10CA5320")]
		[FreeFunction]
		public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage)
		{
			return default(bool);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00005808 File Offset: 0x00003A08
		[Token(Token = "0x600060E")]
		[Address(RVA = "0xCA50B0", Offset = "0xCA44B0", VA = "0x10CA50B0")]
		[FreeFunction]
		public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, FormatUsage usage)
		{
			return GraphicsFormat.None;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00005820 File Offset: 0x00003A20
		[Token(Token = "0x600060F")]
		[Address(RVA = "0xCA51C0", Offset = "0xCA45C0", VA = "0x10CA51C0")]
		[FreeFunction]
		public static GraphicsFormat GetGraphicsFormat(DefaultFormat format)
		{
			return GraphicsFormat.None;
		}
	}
}
