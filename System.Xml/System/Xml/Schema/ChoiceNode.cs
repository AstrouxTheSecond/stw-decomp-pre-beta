using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200017C RID: 380
	[Token(Token = "0x200017C")]
	internal sealed class ChoiceNode : InteriorNode
	{
		// Token: 0x06000FAE RID: 4014 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FAE")]
		[Address(RVA = "0x3BE8C0", Offset = "0x3BDCC0", VA = "0x103BE8C0")]
		private static void ConstructChildPos(SyntaxTreeNode child, BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FAF")]
		[Address(RVA = "0x3BE9F0", Offset = "0x3BDDF0", VA = "0x103BE9F0", Slot = "5")]
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x000077D0 File Offset: 0x000059D0
		[Token(Token = "0x17000434")]
		public override bool IsNullable
		{
			[Token(Token = "0x6000FB0")]
			[Address(RVA = "0x3BEE00", Offset = "0x3BE200", VA = "0x103BEE00", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FB1")]
		[Address(RVA = "0x3A56F0", Offset = "0x3A4AF0", VA = "0x103A56F0", Slot = "4")]
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FB2")]
		[Address(RVA = "0x3A5700", Offset = "0x3A4B00", VA = "0x103A5700")]
		public ChoiceNode()
		{
		}
	}
}
