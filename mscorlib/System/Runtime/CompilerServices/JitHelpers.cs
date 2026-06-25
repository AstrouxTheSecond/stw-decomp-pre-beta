using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200050D RID: 1293
	[Token(Token = "0x200050D")]
	[FriendAccessAllowed]
	internal static class JitHelpers
	{
		// Token: 0x060026BF RID: 9919 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026BF")]
		[Address(RVA = "0x5A1E30", Offset = "0x5A1230", VA = "0x105A1E30")]
		internal static T UnsafeCast<T>(object o) where T : class
		{
			return null;
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x000152D0 File Offset: 0x000134D0
		[Token(Token = "0x60026C0")]
		[Address(RVA = "0x5A1E30", Offset = "0x5A1230", VA = "0x105A1E30")]
		internal static int UnsafeEnumCast<T>(T val) where T : struct
		{
			return 0;
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x000152E8 File Offset: 0x000134E8
		[Token(Token = "0x60026C1")]
		internal static long UnsafeEnumCastLong<T>(T val) where T : struct
		{
			return 0L;
		}
	}
}
