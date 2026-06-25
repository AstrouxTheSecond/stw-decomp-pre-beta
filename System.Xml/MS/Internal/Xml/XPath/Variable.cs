using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000011")]
	internal class Variable : AstNode
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public Variable(string name, string prefix)
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x17000018")]
		public override AstNode.AstType Type
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0x1F03C0", Offset = "0x1EF7C0", VA = "0x101F03C0", Slot = "4")]
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x17000019")]
		public override XPathResultType ReturnType
		{
			[Token(Token = "0x600002E")]
			[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "5")]
			get
			{
				return XPathResultType.Number;
			}
		}

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005C")]
		private string localname;

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400005D")]
		private string prefix;
	}
}
