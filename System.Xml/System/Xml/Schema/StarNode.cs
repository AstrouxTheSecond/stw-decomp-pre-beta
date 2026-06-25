using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200017F RID: 383
	[Token(Token = "0x200017F")]
	internal sealed class StarNode : InteriorNode
	{
		// Token: 0x06000FB9 RID: 4025 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FB9")]
		[Address(RVA = "0x1D06A0", Offset = "0x1CFAA0", VA = "0x101D06A0", Slot = "5")]
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x00007818 File Offset: 0x00005A18
		[Token(Token = "0x17000437")]
		public override bool IsNullable
		{
			[Token(Token = "0x6000FBA")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FBB")]
		[Address(RVA = "0x3A5700", Offset = "0x3A4B00", VA = "0x103A5700")]
		public StarNode()
		{
		}
	}
}
