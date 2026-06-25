using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	internal class Filter : AstNode
	{
		// Token: 0x06000015 RID: 21 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public Filter(AstNode input, AstNode condition)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x1700000C")]
		public override AstNode.AstType Type
		{
			[Token(Token = "0x6000016")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x1700000D")]
		public override XPathResultType ReturnType
		{
			[Token(Token = "0x6000017")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "5")]
			get
			{
				return XPathResultType.Number;
			}
		}

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000021")]
		private AstNode input;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000022")]
		private AstNode condition;
	}
}
