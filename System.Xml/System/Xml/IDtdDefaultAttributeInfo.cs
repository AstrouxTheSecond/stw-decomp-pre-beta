using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000041 RID: 65
	[Token(Token = "0x2000041")]
	internal interface IDtdDefaultAttributeInfo : IDtdAttributeInfo
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001DE RID: 478
		[Token(Token = "0x1700006E")]
		string DefaultValueExpanded { [Token(Token = "0x60001DE")] [Address(Slot = "0")] get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001DF RID: 479
		[Token(Token = "0x1700006F")]
		object DefaultValueTyped { [Token(Token = "0x60001DF")] [Address(Slot = "1")] get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001E0 RID: 480
		[Token(Token = "0x17000070")]
		int ValueLineNumber { [Token(Token = "0x60001E0")] [Address(Slot = "2")] get; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001E1 RID: 481
		[Token(Token = "0x17000071")]
		int ValueLinePosition { [Token(Token = "0x60001E1")] [Address(Slot = "3")] get; }
	}
}
