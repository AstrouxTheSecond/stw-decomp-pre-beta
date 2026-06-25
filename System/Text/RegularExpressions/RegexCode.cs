using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200009D RID: 157
	[Token(Token = "0x200009D")]
	internal sealed class RegexCode
	{
		// Token: 0x06000326 RID: 806 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000326")]
		[Address(RVA = "0x93EE20", Offset = "0x93E220", VA = "0x1093EE20")]
		internal RegexCode(int[] codes, List<string> stringlist, int trackcount, Hashtable caps, int capsize, RegexBoyerMoore bmPrefix, RegexPrefix fcPrefix, int anchors, bool rightToLeft)
		{
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000033C0 File Offset: 0x000015C0
		[Token(Token = "0x6000327")]
		[Address(RVA = "0x93EDC0", Offset = "0x93E1C0", VA = "0x1093EDC0")]
		internal static bool OpcodeBacktracks(int Op)
		{
			return default(bool);
		}

		// Token: 0x04000288 RID: 648
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000288")]
		internal int[] _codes;

		// Token: 0x04000289 RID: 649
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000289")]
		internal string[] _strings;

		// Token: 0x0400028A RID: 650
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400028A")]
		internal int _trackcount;

		// Token: 0x0400028B RID: 651
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400028B")]
		internal Hashtable _caps;

		// Token: 0x0400028C RID: 652
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400028C")]
		internal int _capsize;

		// Token: 0x0400028D RID: 653
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400028D")]
		internal RegexPrefix _fcPrefix;

		// Token: 0x0400028E RID: 654
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400028E")]
		internal RegexBoyerMoore _bmPrefix;

		// Token: 0x0400028F RID: 655
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400028F")]
		internal int _anchors;

		// Token: 0x04000290 RID: 656
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000290")]
		internal bool _rightToLeft;
	}
}
