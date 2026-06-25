using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x02000174 RID: 372
	[Token(Token = "0x2000174")]
	internal static class ValidationHelper
	{
		// Token: 0x060007ED RID: 2029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007ED")]
		[Address(RVA = "0x54BB60", Offset = "0x54AF60", VA = "0x1054BB60")]
		public static string MakeStringNull(string stringValue)
		{
			return null;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00004E18 File Offset: 0x00003018
		[Token(Token = "0x60007EE")]
		[Address(RVA = "0x54BB40", Offset = "0x54AF40", VA = "0x1054BB40")]
		public static bool IsBlankString(string stringValue)
		{
			return default(bool);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00004E30 File Offset: 0x00003030
		[Token(Token = "0x60007EF")]
		[Address(RVA = "0x54BB80", Offset = "0x54AF80", VA = "0x1054BB80")]
		public static bool ValidateTcpPort(int port)
		{
			return default(bool);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007F0")]
		[Address(RVA = "0x54BBA0", Offset = "0x54AFA0", VA = "0x1054BBA0")]
		static ValidationHelper()
		{
		}

		// Token: 0x04000580 RID: 1408
		[Token(Token = "0x4000580")]
		public static string[] EmptyArray;

		// Token: 0x04000581 RID: 1409
		[Token(Token = "0x4000581")]
		internal static readonly char[] InvalidMethodChars;

		// Token: 0x04000582 RID: 1410
		[Token(Token = "0x4000582")]
		internal static readonly char[] InvalidParamChars;
	}
}
