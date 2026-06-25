using System;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001D4 RID: 468
	[Token(Token = "0x20001D4")]
	internal static class StringBuilderCache
	{
		// Token: 0x06001159 RID: 4441 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001159")]
		[Address(RVA = "0xB8CD70", Offset = "0xB8C170", VA = "0x10B8CD70")]
		public static StringBuilder Acquire(int capacity = 16)
		{
			return null;
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600115A")]
		[Address(RVA = "0xB8CEC0", Offset = "0xB8C2C0", VA = "0x10B8CEC0")]
		public static void Release(StringBuilder sb)
		{
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600115B")]
		[Address(RVA = "0xB8CE50", Offset = "0xB8C250", VA = "0x10B8CE50")]
		public static string GetStringAndRelease(StringBuilder sb)
		{
			return null;
		}

		// Token: 0x04000950 RID: 2384
		[Token(Token = "0x4000950")]
		[ThreadStatic]
		private static StringBuilder CachedInstance;
	}
}
