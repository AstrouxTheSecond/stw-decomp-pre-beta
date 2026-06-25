using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000512 RID: 1298
	[Token(Token = "0x2000512")]
	internal static class Unsafe
	{
		// Token: 0x060026D8 RID: 9944 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026D8")]
		[Address(RVA = "0xBE2690", Offset = "0xBE1A90", VA = "0x10BE2690")]
		public static T Add<T>(ref T source, int elementOffset)
		{
			return null;
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026D9")]
		[Address(RVA = "0xBE2690", Offset = "0xBE1A90", VA = "0x10BE2690")]
		public static T AddByteOffset<T>(ref T source, IntPtr byteOffset)
		{
			return null;
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026DA")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public static T As<T>(object o) where T : class
		{
			return null;
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026DB")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public unsafe static T AsRef<T>(void* source)
		{
			return null;
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x000153A8 File Offset: 0x000135A8
		[Token(Token = "0x60026DC")]
		[Address(RVA = "0x5AB900", Offset = "0x5AAD00", VA = "0x105AB900")]
		public static IntPtr ByteOffset<T>(ref T origin, ref T target)
		{
			return 0;
		}
	}
}
