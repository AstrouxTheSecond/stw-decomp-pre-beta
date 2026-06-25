using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000AD RID: 173
	[Token(Token = "0x20000AD")]
	internal sealed class RegexReplacement
	{
		// Token: 0x06000401 RID: 1025 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000401")]
		[Address(RVA = "0xD42530", Offset = "0xD41930", VA = "0x10D42530")]
		internal RegexReplacement(string rep, RegexNode concat, Hashtable _caps)
		{
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000402")]
		[Address(RVA = "0xD41F70", Offset = "0xD41370", VA = "0x10D41F70")]
		private void ReplacementImpl(StringBuilder sb, Match match)
		{
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000403")]
		[Address(RVA = "0xD41E00", Offset = "0xD41200", VA = "0x10D41E00")]
		private void ReplacementImplRTL(List<string> al, Match match)
		{
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000088")]
		internal string Pattern
		{
			[Token(Token = "0x6000404")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000405")]
		[Address(RVA = "0xD418B0", Offset = "0xD40CB0", VA = "0x10D418B0")]
		internal string Replace(Regex regex, string input, int count, int startat)
		{
			return null;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000406")]
		[Address(RVA = "0xD420E0", Offset = "0xD414E0", VA = "0x10D420E0")]
		internal static string[] Split(Regex regex, string input, int count, int startat)
		{
			return null;
		}

		// Token: 0x040002F4 RID: 756
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002F4")]
		internal string _rep;

		// Token: 0x040002F5 RID: 757
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002F5")]
		internal List<string> _strings;

		// Token: 0x040002F6 RID: 758
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002F6")]
		internal List<int> _rules;
	}
}
