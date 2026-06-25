using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000A6 RID: 166
	[Token(Token = "0x20000A6")]
	internal class MatchSparse : Match
	{
		// Token: 0x0600038D RID: 909 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x9368D0", Offset = "0x935CD0", VA = "0x109368D0")]
		internal MatchSparse(Regex regex, Hashtable caps, int capcount, string text, int begpos, int len, int startpos)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000084")]
		public override GroupCollection Groups
		{
			[Token(Token = "0x600038E")]
			[Address(RVA = "0x936940", Offset = "0x935D40", VA = "0x10936940", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x040002BC RID: 700
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40002BC")]
		internal new Hashtable _caps;
	}
}
