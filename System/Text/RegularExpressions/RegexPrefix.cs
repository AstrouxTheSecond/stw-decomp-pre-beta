using System;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000A0 RID: 160
	[Token(Token = "0x20000A0")]
	internal sealed class RegexPrefix
	{
		// Token: 0x0600033D RID: 829 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033D")]
		[Address(RVA = "0x6D72C0", Offset = "0x6D66C0", VA = "0x106D72C0")]
		internal RegexPrefix(string prefix, bool ci)
		{
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000079")]
		internal string Prefix
		{
			[Token(Token = "0x600033E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600033F RID: 831 RVA: 0x00003480 File Offset: 0x00001680
		[Token(Token = "0x1700007A")]
		internal bool CaseInsensitive
		{
			[Token(Token = "0x600033F")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007B")]
		internal static RegexPrefix Empty
		{
			[Token(Token = "0x6000340")]
			[Address(RVA = "0xD41860", Offset = "0xD40C60", VA = "0x10D41860")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000341")]
		[Address(RVA = "0xD41800", Offset = "0xD40C00", VA = "0x10D41800")]
		static RegexPrefix()
		{
		}

		// Token: 0x0400029B RID: 667
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400029B")]
		internal string _prefix;

		// Token: 0x0400029C RID: 668
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400029C")]
		internal bool _caseInsensitive;

		// Token: 0x0400029D RID: 669
		[Token(Token = "0x400029D")]
		internal static RegexPrefix _empty;
	}
}
