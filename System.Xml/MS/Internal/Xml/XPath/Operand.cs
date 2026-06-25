using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	internal class Operand : AstNode
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x658D40", Offset = "0x658140", VA = "0x10658D40")]
		public Operand(string val)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x658D70", Offset = "0x658170", VA = "0x10658D70")]
		public Operand(double val)
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x17000012")]
		public override AstNode.AstType Type
		{
			[Token(Token = "0x6000023")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "4")]
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x17000013")]
		public override XPathResultType ReturnType
		{
			[Token(Token = "0x6000024")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			get
			{
				return XPathResultType.Number;
			}
		}

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000046")]
		private XPathResultType type;

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000047")]
		private object val;
	}
}
