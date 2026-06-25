using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000178 RID: 376
	[Token(Token = "0x2000178")]
	internal class NamespaceListNode : SyntaxTreeNode
	{
		// Token: 0x06000F9D RID: 3997 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F9D")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public NamespaceListNode(NamespaceList namespaceList, object particle)
		{
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F9E")]
		[Address(RVA = "0x1CA760", Offset = "0x1C9B60", VA = "0x101CA760", Slot = "8")]
		public virtual ICollection GetResolvedSymbols(SymbolsDictionary symbols)
		{
			return null;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F9F")]
		[Address(RVA = "0x1CA4D0", Offset = "0x1C98D0", VA = "0x101CA4D0", Slot = "4")]
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FA0")]
		[Address(RVA = "0x1CA480", Offset = "0x1C9880", VA = "0x101CA480", Slot = "5")]
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x000077A0 File Offset: 0x000059A0
		[Token(Token = "0x17000430")]
		public override bool IsNullable
		{
			[Token(Token = "0x6000FA1")]
			[Address(RVA = "0x1CA7C0", Offset = "0x1C9BC0", VA = "0x101CA7C0", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000807 RID: 2055
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000807")]
		protected NamespaceList namespaceList;

		// Token: 0x04000808 RID: 2056
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000808")]
		protected object particle;
	}
}
