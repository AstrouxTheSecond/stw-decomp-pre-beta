using System;
using Cpp2IlInjected;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000013 RID: 19
	[Token(Token = "0x2000013")]
	public static class ChallengeResponse2
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000098")]
		[Address(RVA = "0xBFB1C0", Offset = "0xBFA5C0", VA = "0x10BFB1C0")]
		private static byte[] Compute_LM(string password, byte[] challenge)
		{
			return null;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000099")]
		[Address(RVA = "0xBFB410", Offset = "0xBFA810", VA = "0x10BFB410")]
		private static byte[] Compute_NTLM_Password(string password)
		{
			return null;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009A")]
		[Address(RVA = "0xBFB4F0", Offset = "0xBFA8F0", VA = "0x10BFB4F0")]
		private static byte[] Compute_NTLM(string password, byte[] challenge)
		{
			return null;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009B")]
		[Address(RVA = "0xBFB550", Offset = "0xBFA950", VA = "0x10BFB550")]
		private static void Compute_NTLMv2_Session(string password, byte[] challenge, out byte[] lm, out byte[] ntlm)
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009C")]
		[Address(RVA = "0xBFB720", Offset = "0xBFAB20", VA = "0x10BFB720")]
		private static byte[] Compute_NTLMv2(Type2Message type2, string username, string password, string domain)
		{
			return null;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009D")]
		[Address(RVA = "0xBFBAF0", Offset = "0xBFAEF0", VA = "0x10BFBAF0")]
		public static void Compute(Type2Message type2, NtlmAuthLevel level, string username, string password, string domain, out byte[] lm, out byte[] ntlm)
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009E")]
		[Address(RVA = "0xBFBCC0", Offset = "0xBFB0C0", VA = "0x10BFBCC0")]
		private static byte[] GetResponse(byte[] challenge, byte[] pwd)
		{
			return null;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009F")]
		[Address(RVA = "0xBFBF80", Offset = "0xBFB380", VA = "0x10BFBF80")]
		private static byte[] PrepareDESKey(byte[] key56bits, int position)
		{
			return null;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0xBFBE60", Offset = "0xBFB260", VA = "0x10BFBE60")]
		private static byte[] PasswordToKey(string password, int position)
		{
			return null;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0xBFC260", Offset = "0xBFB660", VA = "0x10BFC260")]
		static ChallengeResponse2()
		{
		}

		// Token: 0x0400004E RID: 78
		[Token(Token = "0x400004E")]
		private static byte[] magic;

		// Token: 0x0400004F RID: 79
		[Token(Token = "0x400004F")]
		private static byte[] nullEncMagic;
	}
}
