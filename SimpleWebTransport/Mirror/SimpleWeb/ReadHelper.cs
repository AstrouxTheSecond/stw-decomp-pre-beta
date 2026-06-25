using System;
using System.IO;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000014")]
	public static class ReadHelper
	{
		// Token: 0x0600006B RID: 107 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x6000069")]
		[Address(RVA = "0xFECB90", Offset = "0xFEBF90", VA = "0x10FECB90")]
		public static int Read(Stream stream, byte[] outBuffer, int outOffset, int length)
		{
			return 0;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x600006A")]
		[Address(RVA = "0xFECF60", Offset = "0xFEC360", VA = "0x10FECF60")]
		public static bool TryRead(Stream stream, byte[] outBuffer, int outOffset, int length)
		{
			return default(bool);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x600006B")]
		[Address(RVA = "0xFECD90", Offset = "0xFEC190", VA = "0x10FECD90")]
		public static int? SafeReadTillMatch(Stream stream, byte[] outBuffer, int outOffset, int maxLength, byte[] endOfHeader)
		{
			return null;
		}

		// Token: 0x02000017 RID: 23
		[Token(Token = "0x2000026")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600006E RID: 110 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60000CD")]
			[Address(RVA = "0xFF20F0", Offset = "0xFF14F0", VA = "0x10FF20F0")]
			static <>c()
			{
			}

			// Token: 0x0600006F RID: 111 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000CE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000070 RID: 112 RVA: 0x00002238 File Offset: 0x00000438
			[Token(Token = "0x60000CF")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
			internal bool <Read>b__0_0(Exception e)
			{
				return default(bool);
			}

			// Token: 0x0400004D RID: 77
			[Token(Token = "0x4000089")]
			public static readonly ReadHelper.<>c <>9;

			// Token: 0x0400004E RID: 78
			[Token(Token = "0x400008A")]
			public static Func<Exception, bool> <>9__0_0;
		}
	}
}
