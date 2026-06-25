using System;
using Cpp2IlInjected;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	public static class NtlmSettings
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x1700002D")]
		public static NtlmAuthLevel DefaultAuthLevel
		{
			[Token(Token = "0x60000AB")]
			[Address(RVA = "0xC01D50", Offset = "0xC01150", VA = "0x10C01D50")]
			get
			{
				return NtlmAuthLevel.LM_and_NTLM;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0xC01D20", Offset = "0xC01120", VA = "0x10C01D20")]
		static NtlmSettings()
		{
		}

		// Token: 0x04000063 RID: 99
		[Token(Token = "0x4000063")]
		private static NtlmAuthLevel defaultAuthLevel;
	}
}
