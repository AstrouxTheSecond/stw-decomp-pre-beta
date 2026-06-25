using System;
using System.Net;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mono.Http
{
	// Token: 0x0200006F RID: 111
	[Token(Token = "0x200006F")]
	internal class NtlmClient : IAuthenticationModule
	{
		// Token: 0x060001CD RID: 461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x5DB550", Offset = "0x5DA950", VA = "0x105DB550", Slot = "4")]
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CE")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003E")]
		public string AuthenticationType
		{
			[Token(Token = "0x60001CF")]
			[Address(RVA = "0x5DB8C0", Offset = "0x5DACC0", VA = "0x105DB8C0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public NtlmClient()
		{
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x5DB870", Offset = "0x5DAC70", VA = "0x105DB870")]
		static NtlmClient()
		{
		}

		// Token: 0x04000125 RID: 293
		[Token(Token = "0x4000125")]
		private static readonly ConditionalWeakTable<HttpWebRequest, NtlmSession> cache;

		// Token: 0x02000070 RID: 112
		[Token(Token = "0x2000070")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060001D2 RID: 466 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60001D2")]
			[Address(RVA = "0x5DE6B0", Offset = "0x5DDAB0", VA = "0x105DE6B0")]
			static <>c()
			{
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60001D3")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001D4")]
			[Address(RVA = "0x5DE2A0", Offset = "0x5DD6A0", VA = "0x105DE2A0")]
			internal NtlmSession <Authenticate>b__1_0(HttpWebRequest x)
			{
				return null;
			}

			// Token: 0x04000126 RID: 294
			[Token(Token = "0x4000126")]
			public static readonly NtlmClient.<>c <>9;

			// Token: 0x04000127 RID: 295
			[Token(Token = "0x4000127")]
			public static ConditionalWeakTable<HttpWebRequest, NtlmSession>.CreateValueCallback <>9__1_0;
		}
	}
}
