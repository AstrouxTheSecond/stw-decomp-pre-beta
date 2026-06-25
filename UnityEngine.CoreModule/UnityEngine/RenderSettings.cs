using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000056 RID: 86
	[Token(Token = "0x2000056")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E120", Offset = "0x4D520")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E120", Offset = "0x4D520")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E120", Offset = "0x4D520")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4E120", Offset = "0x4D520")]
	public sealed class RenderSettings : Object
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00002FA0 File Offset: 0x000011A0
		[Token(Token = "0x1700007D")]
		[NativeProperty]
		public static bool fog
		{
			[Token(Token = "0x60001CD")]
			[Address(RVA = "0xA2EE00", Offset = "0xA2E200", VA = "0x10A2EE00")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00002FB8 File Offset: 0x000011B8
		[Token(Token = "0x1700007E")]
		[NativeProperty]
		public static float fogStartDistance
		{
			[Token(Token = "0x60001CE")]
			[Address(RVA = "0xA2EDD0", Offset = "0xA2E1D0", VA = "0x10A2EDD0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00002FD0 File Offset: 0x000011D0
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007F")]
		[NativeProperty]
		public static float fogEndDistance
		{
			[Token(Token = "0x60001CF")]
			[Address(RVA = "0xA2ED80", Offset = "0xA2E180", VA = "0x10A2ED80")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60001D0")]
			[Address(RVA = "0xA2EEB0", Offset = "0xA2E2B0", VA = "0x10A2EEB0")]
			set
			{
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00002FE8 File Offset: 0x000011E8
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000080")]
		public static FogMode fogMode
		{
			[Token(Token = "0x60001D1")]
			[Address(RVA = "0xA2EDB0", Offset = "0xA2E1B0", VA = "0x10A2EDB0")]
			get
			{
				return (FogMode)0;
			}
			[Token(Token = "0x60001D2")]
			[Address(RVA = "0xA2EEE0", Offset = "0xA2E2E0", VA = "0x10A2EEE0")]
			set
			{
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00003000 File Offset: 0x00001200
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000081")]
		public static Color fogColor
		{
			[Token(Token = "0x60001D3")]
			[Address(RVA = "0xA2ED10", Offset = "0xA2E110", VA = "0x10A2ED10")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x60001D4")]
			[Address(RVA = "0xA2EE80", Offset = "0xA2E280", VA = "0x10A2EE80")]
			set
			{
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00003018 File Offset: 0x00001218
		[Token(Token = "0x17000082")]
		public static float fogDensity
		{
			[Token(Token = "0x60001D5")]
			[Address(RVA = "0xA2ED50", Offset = "0xA2E150", VA = "0x10A2ED50")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000083 RID: 131
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000083")]
		public static float ambientIntensity
		{
			[Token(Token = "0x60001D6")]
			[Address(RVA = "0xA2EE20", Offset = "0xA2E220", VA = "0x10A2EE20")]
			set
			{
			}
		}

		// Token: 0x17000084 RID: 132
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000084")]
		public static float reflectionIntensity
		{
			[Token(Token = "0x60001D7")]
			[Address(RVA = "0xA2EF10", Offset = "0xA2E310", VA = "0x10A2EF10")]
			set
			{
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0xA2ECE0", Offset = "0xA2E0E0", VA = "0x10A2ECE0")]
		private static void get_fogColor_Injected(out Color ret)
		{
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0xA2EE50", Offset = "0xA2E250", VA = "0x10A2EE50")]
		private static void set_fogColor_Injected(ref Color value)
		{
		}
	}
}
