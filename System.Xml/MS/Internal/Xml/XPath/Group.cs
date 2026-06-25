using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	internal class Group : AstNode
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public Group(AstNode groupNode)
		{
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x17000010")]
		public override AstNode.AstType Type
		{
			[Token(Token = "0x600001F")]
			[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "4")]
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x17000011")]
		public override XPathResultType ReturnType
		{
			[Token(Token = "0x6000020")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "5")]
			get
			{
				return XPathResultType.Number;
			}
		}

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000045")]
		private AstNode groupNode;
	}
}
