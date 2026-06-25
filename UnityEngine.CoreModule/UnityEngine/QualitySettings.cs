using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000052 RID: 82
	[Token(Token = "0x2000052")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4CFB0", Offset = "0x4C3B0")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4CFB0", Offset = "0x4C3B0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4CFB0", Offset = "0x4C3B0")]
	public sealed class QualitySettings : Object
	{
		// Token: 0x060001AD RID: 429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0xA29350", Offset = "0xA28750", VA = "0x10A29350")]
		public static void SetQualityLevel(int index)
		{
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00002E98 File Offset: 0x00001098
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006E")]
		public static int pixelLightCount
		{
			[Token(Token = "0x60001AE")]
			[Address(RVA = "0xA29440", Offset = "0xA28840", VA = "0x10A29440")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001AF")]
			[Address(RVA = "0xA29510", Offset = "0xA28910", VA = "0x10A29510")]
			set
			{
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00002EB0 File Offset: 0x000010B0
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006F")]
		public static float shadowDistance
		{
			[Token(Token = "0x60001B0")]
			[Address(RVA = "0xA29460", Offset = "0xA28860", VA = "0x10A29460")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60001B1")]
			[Address(RVA = "0xA29540", Offset = "0xA28940", VA = "0x10A29540")]
			set
			{
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00002EC8 File Offset: 0x000010C8
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000070")]
		[NativeProperty]
		public static float lodBias
		{
			[Token(Token = "0x60001B2")]
			[Address(RVA = "0xA293F0", Offset = "0xA287F0", VA = "0x10A293F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60001B3")]
			[Address(RVA = "0xA294E0", Offset = "0xA288E0", VA = "0x10A294E0")]
			set
			{
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00002EE0 File Offset: 0x000010E0
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000071")]
		public static int vSyncCount
		{
			[Token(Token = "0x60001B4")]
			[Address(RVA = "0xA29490", Offset = "0xA28890", VA = "0x10A29490")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001B5")]
			[Address(RVA = "0xA29570", Offset = "0xA28970", VA = "0x10A29570")]
			set
			{
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00002EF8 File Offset: 0x000010F8
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000072")]
		public static int antiAliasing
		{
			[Token(Token = "0x60001B6")]
			[Address(RVA = "0xA293D0", Offset = "0xA287D0", VA = "0x10A293D0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001B7")]
			[Address(RVA = "0xA294B0", Offset = "0xA288B0", VA = "0x10A294B0")]
			set
			{
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002F10 File Offset: 0x00001110
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0xA29330", Offset = "0xA28730", VA = "0x10A29330")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4D210", Offset = "0x4C610")]
		public static int GetQualityLevel()
		{
			return 0;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0xA29380", Offset = "0xA28780", VA = "0x10A29380")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4D2F0", Offset = "0x4C6F0")]
		public static void SetQualityLevel(int index, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool applyExpensiveChanges)
		{
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000073")]
		[NativeProperty]
		public static string[] names
		{
			[Token(Token = "0x60001BA")]
			[Address(RVA = "0xA29420", Offset = "0xA28820", VA = "0x10A29420")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00002F28 File Offset: 0x00001128
		[Token(Token = "0x17000074")]
		public static ColorSpace activeColorSpace
		{
			[Token(Token = "0x60001BB")]
			[Address(RVA = "0xA293B0", Offset = "0xA287B0", VA = "0x10A293B0")]
			[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4D4E0", Offset = "0x4C8E0")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x4D4E0", Offset = "0x4C8E0")]
			get
			{
				return ColorSpace.Gamma;
			}
		}
	}
}
