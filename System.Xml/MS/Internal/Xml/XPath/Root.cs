using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	internal class Root : AstNode
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public Root()
		{
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x17000016")]
		public override AstNode.AstType Type
		{
			[Token(Token = "0x600002A")]
			[Address(RVA = "0x5B4590", Offset = "0x5B3990", VA = "0x105B4590", Slot = "4")]
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x17000017")]
		public override XPathResultType ReturnType
		{
			[Token(Token = "0x600002B")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "5")]
			get
			{
				return XPathResultType.Number;
			}
		}
	}
}
