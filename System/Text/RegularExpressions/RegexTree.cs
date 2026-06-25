using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000B0 RID: 176
	[Token(Token = "0x20000B0")]
	internal sealed class RegexTree
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000421")]
		[Address(RVA = "0xD43760", Offset = "0xD42B60", VA = "0x10D43760")]
		internal RegexTree(RegexNode root, Hashtable caps, int[] capnumlist, int captop, Hashtable capnames, string[] capslist, RegexOptions opts)
		{
		}

		// Token: 0x04000309 RID: 777
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000309")]
		internal RegexNode _root;

		// Token: 0x0400030A RID: 778
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400030A")]
		internal Hashtable _caps;

		// Token: 0x0400030B RID: 779
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400030B")]
		internal int[] _capnumlist;

		// Token: 0x0400030C RID: 780
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400030C")]
		internal Hashtable _capnames;

		// Token: 0x0400030D RID: 781
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400030D")]
		internal string[] _capslist;

		// Token: 0x0400030E RID: 782
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400030E")]
		internal RegexOptions _options;

		// Token: 0x0400030F RID: 783
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400030F")]
		internal int _captop;
	}
}
