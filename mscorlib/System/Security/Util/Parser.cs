using System;
using Cpp2IlInjected;

namespace System.Security.Util
{
	// Token: 0x0200038A RID: 906
	[Token(Token = "0x200038A")]
	internal sealed class Parser
	{
		// Token: 0x06001E91 RID: 7825 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E91")]
		[Address(RVA = "0xAAEA20", Offset = "0xAADE20", VA = "0x10AAEA20")]
		internal SecurityElement GetTopElement()
		{
			return null;
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E92")]
		[Address(RVA = "0xAAE480", Offset = "0xAAD880", VA = "0x10AAE480")]
		private void GetRequiredSizes(TokenizerStream stream, ref int index)
		{
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x00013560 File Offset: 0x00011760
		[Token(Token = "0x6001E93")]
		[Address(RVA = "0xAAE2F0", Offset = "0xAAD6F0", VA = "0x10AAE2F0")]
		private int DetermineFormat(TokenizerStream stream)
		{
			return 0;
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E94")]
		[Address(RVA = "0xAAEA50", Offset = "0xAADE50", VA = "0x10AAEA50")]
		private void ParseContents()
		{
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E95")]
		[Address(RVA = "0xAAEF40", Offset = "0xAAE340", VA = "0x10AAEF40")]
		private Parser(Tokenizer t)
		{
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E96")]
		[Address(RVA = "0xAAEE50", Offset = "0xAAE250", VA = "0x10AAEE50")]
		internal Parser(string input)
		{
		}

		// Token: 0x04001138 RID: 4408
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001138")]
		private SecurityDocument _doc;

		// Token: 0x04001139 RID: 4409
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001139")]
		private Tokenizer _t;
	}
}
