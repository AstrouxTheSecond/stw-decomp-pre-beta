using System;
using Cpp2IlInjected;

namespace System.Security.Util
{
	// Token: 0x02000392 RID: 914
	[Token(Token = "0x2000392")]
	internal sealed class TokenizerStream
	{
		// Token: 0x06001EA8 RID: 7848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EA8")]
		[Address(RVA = "0xABD380", Offset = "0xABC780", VA = "0x10ABD380")]
		internal TokenizerStream()
		{
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EA9")]
		[Address(RVA = "0xABD010", Offset = "0xABC410", VA = "0x10ABD010")]
		internal void AddToken(short token)
		{
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EAA")]
		[Address(RVA = "0xABCEF0", Offset = "0xABC2F0", VA = "0x10ABCEF0")]
		internal void AddString(string str)
		{
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EAB")]
		[Address(RVA = "0xABD290", Offset = "0xABC690", VA = "0x10ABD290")]
		internal void Reset()
		{
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000135F0 File Offset: 0x000117F0
		[Token(Token = "0x6001EAC")]
		[Address(RVA = "0xABD110", Offset = "0xABC510", VA = "0x10ABD110")]
		internal short GetNextFullToken()
		{
			return 0;
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x00013608 File Offset: 0x00011808
		[Token(Token = "0x6001EAD")]
		[Address(RVA = "0xABD1D0", Offset = "0xABC5D0", VA = "0x10ABD1D0")]
		internal short GetNextToken()
		{
			return 0;
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001EAE")]
		[Address(RVA = "0xABD170", Offset = "0xABC570", VA = "0x10ABD170")]
		internal string GetNextString()
		{
			return null;
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EAF")]
		[Address(RVA = "0xABD370", Offset = "0xABC770", VA = "0x10ABD370")]
		internal void ThrowAwayNextString()
		{
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EB0")]
		[Address(RVA = "0xABD2C0", Offset = "0xABC6C0", VA = "0x10ABD2C0")]
		internal void TagLastToken(short tag)
		{
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x00013620 File Offset: 0x00011820
		[Token(Token = "0x6001EB1")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		internal int GetTokenCount()
		{
			return 0;
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EB2")]
		[Address(RVA = "0xABD1F0", Offset = "0xABC5F0", VA = "0x10ABD1F0")]
		internal void GoToPosition(int position)
		{
		}

		// Token: 0x0400115E RID: 4446
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400115E")]
		private int m_countTokens;

		// Token: 0x0400115F RID: 4447
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400115F")]
		private TokenizerShortBlock m_headTokens;

		// Token: 0x04001160 RID: 4448
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001160")]
		private TokenizerShortBlock m_lastTokens;

		// Token: 0x04001161 RID: 4449
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001161")]
		private TokenizerShortBlock m_currentTokens;

		// Token: 0x04001162 RID: 4450
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001162")]
		private int m_indexTokens;

		// Token: 0x04001163 RID: 4451
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001163")]
		private TokenizerStringBlock m_headStrings;

		// Token: 0x04001164 RID: 4452
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001164")]
		private TokenizerStringBlock m_currentStrings;

		// Token: 0x04001165 RID: 4453
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001165")]
		private int m_indexStrings;
	}
}
