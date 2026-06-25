using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000179 RID: 377
	[Token(Token = "0x2000179")]
	internal abstract class InteriorNode : SyntaxTreeNode
	{
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000431")]
		public SyntaxTreeNode LeftChild
		{
			[Token(Token = "0x6000FA2")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000FA3")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000432")]
		public SyntaxTreeNode RightChild
		{
			[Token(Token = "0x6000FA4")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000FA5")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FA6")]
		[Address(RVA = "0x1C9700", Offset = "0x1C8B00", VA = "0x101C9700")]
		protected void ExpandTreeNoRecursive(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FA7")]
		[Address(RVA = "0x1C9840", Offset = "0x1C8C40", VA = "0x101C9840", Slot = "4")]
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FA8")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected InteriorNode()
		{
		}

		// Token: 0x04000809 RID: 2057
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000809")]
		private SyntaxTreeNode leftChild;

		// Token: 0x0400080A RID: 2058
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400080A")]
		private SyntaxTreeNode rightChild;
	}
}
