using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200017E RID: 382
	[Token(Token = "0x200017E")]
	internal sealed class QmarkNode : InteriorNode
	{
		// Token: 0x06000FB6 RID: 4022 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FB6")]
		[Address(RVA = "0x1DC2E0", Offset = "0x1DB6E0", VA = "0x101DC2E0", Slot = "5")]
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x00007800 File Offset: 0x00005A00
		[Token(Token = "0x17000436")]
		public override bool IsNullable
		{
			[Token(Token = "0x6000FB7")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FB8")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public QmarkNode()
		{
		}
	}
}
