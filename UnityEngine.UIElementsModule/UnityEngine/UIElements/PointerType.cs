using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000072 RID: 114
	[Token(Token = "0x2000072")]
	public static class PointerType
	{
		// Token: 0x06000215 RID: 533 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000215")]
		[Address(RVA = "0x374440", Offset = "0x373840", VA = "0x10374440")]
		internal static string GetPointerType(int pointerId)
		{
			return null;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002C58 File Offset: 0x00000E58
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x3744E0", Offset = "0x3738E0", VA = "0x103744E0")]
		internal static bool IsDirectManipulationDevice(string pointerType)
		{
			return default(bool);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000217")]
		[Address(RVA = "0x374540", Offset = "0x373940", VA = "0x10374540")]
		static PointerType()
		{
		}

		// Token: 0x0400010F RID: 271
		[Token(Token = "0x400010F")]
		public static readonly string mouse;

		// Token: 0x04000110 RID: 272
		[Token(Token = "0x4000110")]
		public static readonly string touch;

		// Token: 0x04000111 RID: 273
		[Token(Token = "0x4000111")]
		public static readonly string pen;

		// Token: 0x04000112 RID: 274
		[Token(Token = "0x4000112")]
		public static readonly string unknown;
	}
}
