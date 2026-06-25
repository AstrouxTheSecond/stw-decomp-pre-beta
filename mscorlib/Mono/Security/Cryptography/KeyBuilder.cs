using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200003E RID: 62
	[Token(Token = "0x200003E")]
	internal sealed class KeyBuilder
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000039")]
		private static RandomNumberGenerator Rng
		{
			[Token(Token = "0x6000167")]
			[Address(RVA = "0x924BD0", Offset = "0x923FD0", VA = "0x10924BD0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x924B20", Offset = "0x923F20", VA = "0x10924B20")]
		public static byte[] Key(int size)
		{
			return null;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x924A70", Offset = "0x923E70", VA = "0x10924A70")]
		public static byte[] IV(int size)
		{
			return null;
		}

		// Token: 0x04000106 RID: 262
		[Token(Token = "0x4000106")]
		private static RandomNumberGenerator rng;
	}
}
