using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001C4 RID: 452
	[Token(Token = "0x20001C4")]
	internal class FtpStatus
	{
		// Token: 0x060009DE RID: 2526 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009DE")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public FtpStatus(FtpStatusCode statusCode, string statusDescription)
		{
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00005718 File Offset: 0x00003918
		[Token(Token = "0x170001C9")]
		public FtpStatusCode StatusCode
		{
			[Token(Token = "0x60009DF")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return FtpStatusCode.Undefined;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CA")]
		public string StatusDescription
		{
			[Token(Token = "0x60009E0")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x040006B1 RID: 1713
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006B1")]
		private readonly FtpStatusCode statusCode;

		// Token: 0x040006B2 RID: 1714
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006B2")]
		private readonly string statusDescription;
	}
}
