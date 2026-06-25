using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000A8 RID: 168
	[Token(Token = "0x20000A8")]
	[Serializable]
	internal class MatchEnumerator : IEnumerator
	{
		// Token: 0x06000397 RID: 919 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal MatchEnumerator(MatchCollection matchcoll)
		{
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000036F0 File Offset: 0x000018F0
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x936800", Offset = "0x935C00", VA = "0x10936800", Slot = "4")]
		public bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000087")]
		public object Current
		{
			[Token(Token = "0x6000399")]
			[Address(RVA = "0x936860", Offset = "0x935C60", VA = "0x10936860", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600039A")]
		[Address(RVA = "0x936840", Offset = "0x935C40", VA = "0x10936840", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x040002C6 RID: 710
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002C6")]
		internal MatchCollection _matchcoll;

		// Token: 0x040002C7 RID: 711
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002C7")]
		internal Match _match;

		// Token: 0x040002C8 RID: 712
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002C8")]
		internal int _curindex;

		// Token: 0x040002C9 RID: 713
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002C9")]
		internal bool _done;
	}
}
