using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000E3 RID: 227
	[Token(Token = "0x20000E3")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x1D6E0", Offset = "0x1CAE0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1D6E0", Offset = "0x1CAE0")]
	public class Time
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x00005850 File Offset: 0x00003A50
		[Token(Token = "0x17000146")]
		[NativeProperty]
		public static float time
		{
			[Token(Token = "0x6000612")]
			[Address(RVA = "0xCA7800", Offset = "0xCA6C00", VA = "0x10CA7800")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00005868 File Offset: 0x00003A68
		[Token(Token = "0x17000147")]
		[NativeProperty]
		public static float timeSinceLevelLoad
		{
			[Token(Token = "0x6000613")]
			[Address(RVA = "0xCA77D0", Offset = "0xCA6BD0", VA = "0x10CA77D0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00005880 File Offset: 0x00003A80
		[Token(Token = "0x17000148")]
		public static float deltaTime
		{
			[Token(Token = "0x6000614")]
			[Address(RVA = "0xCA76C0", Offset = "0xCA6AC0", VA = "0x10CA76C0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00005898 File Offset: 0x00003A98
		[Token(Token = "0x17000149")]
		public static float unscaledTime
		{
			[Token(Token = "0x6000615")]
			[Address(RVA = "0xCA7860", Offset = "0xCA6C60", VA = "0x10CA7860")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x000058B0 File Offset: 0x00003AB0
		[Token(Token = "0x1700014A")]
		public static float unscaledDeltaTime
		{
			[Token(Token = "0x6000616")]
			[Address(RVA = "0xCA7830", Offset = "0xCA6C30", VA = "0x10CA7830")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x000058C8 File Offset: 0x00003AC8
		[Token(Token = "0x1700014B")]
		public static float fixedUnscaledDeltaTime
		{
			[Token(Token = "0x6000617")]
			[Address(RVA = "0xCA7720", Offset = "0xCA6B20", VA = "0x10CA7720")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x000058E0 File Offset: 0x00003AE0
		[Token(Token = "0x1700014C")]
		public static float fixedDeltaTime
		{
			[Token(Token = "0x6000618")]
			[Address(RVA = "0xCA76F0", Offset = "0xCA6AF0", VA = "0x10CA76F0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x000058F8 File Offset: 0x00003AF8
		[Token(Token = "0x1700014D")]
		public static float timeScale
		{
			[Token(Token = "0x6000619")]
			[Address(RVA = "0xCA77A0", Offset = "0xCA6BA0", VA = "0x10CA77A0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00005910 File Offset: 0x00003B10
		[Token(Token = "0x1700014E")]
		public static int frameCount
		{
			[Token(Token = "0x600061A")]
			[Address(RVA = "0xCA7750", Offset = "0xCA6B50", VA = "0x10CA7750")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00005928 File Offset: 0x00003B28
		[Token(Token = "0x1700014F")]
		[NativeProperty]
		public static float realtimeSinceStartup
		{
			[Token(Token = "0x600061B")]
			[Address(RVA = "0xCA7770", Offset = "0xCA6B70", VA = "0x10CA7770")]
			get
			{
				return 0f;
			}
		}
	}
}
