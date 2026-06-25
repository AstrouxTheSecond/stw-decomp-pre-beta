using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200017D RID: 381
	[Token(Token = "0x200017D")]
	internal sealed class PlusNode : InteriorNode
	{
		// Token: 0x06000FB3 RID: 4019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FB3")]
		[Address(RVA = "0x1D06A0", Offset = "0x1CFAA0", VA = "0x101D06A0", Slot = "5")]
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x000077E8 File Offset: 0x000059E8
		[Token(Token = "0x17000435")]
		public override bool IsNullable
		{
			[Token(Token = "0x6000FB4")]
			[Address(RVA = "0x1D0730", Offset = "0x1CFB30", VA = "0x101D0730", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FB5")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public PlusNode()
		{
		}
	}
}
