using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000094 RID: 148
	[Token(Token = "0x2000094")]
	internal sealed class CachedCodeEntry
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E6")]
		[Address(RVA = "0x935790", Offset = "0x934B90", VA = "0x10935790")]
		internal CachedCodeEntry(string key, Hashtable capnames, string[] capslist, RegexCode code, Hashtable caps, int capsize, ExclusiveReference runner, SharedReference repl)
		{
		}

		// Token: 0x04000255 RID: 597
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000255")]
		internal string _key;

		// Token: 0x04000256 RID: 598
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000256")]
		internal RegexCode _code;

		// Token: 0x04000257 RID: 599
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000257")]
		internal Hashtable _caps;

		// Token: 0x04000258 RID: 600
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000258")]
		internal Hashtable _capnames;

		// Token: 0x04000259 RID: 601
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000259")]
		internal string[] _capslist;

		// Token: 0x0400025A RID: 602
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400025A")]
		internal int _capsize;

		// Token: 0x0400025B RID: 603
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400025B")]
		internal RegexRunnerFactory _factory;

		// Token: 0x0400025C RID: 604
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400025C")]
		internal ExclusiveReference _runnerref;

		// Token: 0x0400025D RID: 605
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400025D")]
		internal SharedReference _replref;
	}
}
