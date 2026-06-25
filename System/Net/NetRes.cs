using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x0200018F RID: 399
	[Token(Token = "0x200018F")]
	internal class NetRes
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000896")]
		[Address(RVA = "0x73FE50", Offset = "0x73F250", VA = "0x1073FE50")]
		public static string GetWebStatusString(string Res, WebExceptionStatus Status)
		{
			return null;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000897")]
		[Address(RVA = "0x73FDF0", Offset = "0x73F1F0", VA = "0x1073FDF0")]
		public static string GetWebStatusString(WebExceptionStatus Status)
		{
			return null;
		}
	}
}
