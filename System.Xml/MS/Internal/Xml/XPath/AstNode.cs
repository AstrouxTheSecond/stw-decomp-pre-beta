using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	internal abstract class AstNode
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5
		[Token(Token = "0x17000001")]
		public abstract AstNode.AstType Type { [Token(Token = "0x6000005")] [Address(Slot = "4")] get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6
		[Token(Token = "0x17000002")]
		public abstract XPathResultType ReturnType { [Token(Token = "0x6000006")] [Address(Slot = "5")] get; }

		// Token: 0x06000007 RID: 7 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected AstNode()
		{
		}

		// Token: 0x02000006 RID: 6
		[Token(Token = "0x2000006")]
		public enum AstType
		{
			// Token: 0x04000002 RID: 2
			[Token(Token = "0x4000002")]
			Axis,
			// Token: 0x04000003 RID: 3
			[Token(Token = "0x4000003")]
			Operator,
			// Token: 0x04000004 RID: 4
			[Token(Token = "0x4000004")]
			Filter,
			// Token: 0x04000005 RID: 5
			[Token(Token = "0x4000005")]
			ConstantOperand,
			// Token: 0x04000006 RID: 6
			[Token(Token = "0x4000006")]
			Function,
			// Token: 0x04000007 RID: 7
			[Token(Token = "0x4000007")]
			Group,
			// Token: 0x04000008 RID: 8
			[Token(Token = "0x4000008")]
			Root,
			// Token: 0x04000009 RID: 9
			[Token(Token = "0x4000009")]
			Variable,
			// Token: 0x0400000A RID: 10
			[Token(Token = "0x400000A")]
			Error
		}
	}
}
