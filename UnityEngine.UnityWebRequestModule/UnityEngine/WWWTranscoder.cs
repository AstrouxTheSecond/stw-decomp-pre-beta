using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[VisibleToOtherModules]
	internal class WWWTranscoder
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x10510A0", Offset = "0x10504A0", VA = "0x110510A0")]
		private static byte Hex2Byte(byte[] b, int offset)
		{
			return 0;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1051120", Offset = "0x1050520", VA = "0x11051120")]
		public static byte[] URLDecode(byte[] toEncode)
		{
			return null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1050DD0", Offset = "0x10501D0", VA = "0x11050DD0")]
		private static bool ByteSubArrayEquals(byte[] array, int index, byte[] comperand)
		{
			return default(bool);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1050E40", Offset = "0x1050240", VA = "0x11050E40")]
		public static byte[] Decode(byte[] input, byte escapeChar, byte[] space)
		{
			return null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1051190", Offset = "0x1050590", VA = "0x11051190")]
		static WWWTranscoder()
		{
		}

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		private static byte[] ucHexChars;

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		private static byte[] lcHexChars;

		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		private static byte urlEscapeChar;

		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		private static byte[] urlSpace;

		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		private static byte[] dataSpace;

		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		private static byte[] urlForbidden;

		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		private static byte qpEscapeChar;

		// Token: 0x04000009 RID: 9
		[Token(Token = "0x4000009")]
		private static byte[] qpSpace;

		// Token: 0x0400000A RID: 10
		[Token(Token = "0x400000A")]
		private static byte[] qpForbidden;
	}
}
