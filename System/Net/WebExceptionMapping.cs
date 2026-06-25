using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x0200017E RID: 382
	[Token(Token = "0x200017E")]
	internal static class WebExceptionMapping
	{
		// Token: 0x06000824 RID: 2084 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000824")]
		[Address(RVA = "0x554840", Offset = "0x553C40", VA = "0x10554840")]
		internal static string GetWebStatusString(WebExceptionStatus status)
		{
			return null;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000825")]
		[Address(RVA = "0x5549C0", Offset = "0x553DC0", VA = "0x105549C0")]
		static WebExceptionMapping()
		{
		}

		// Token: 0x040005AB RID: 1451
		[Token(Token = "0x40005AB")]
		private static readonly string[] s_Mapping;
	}
}
