using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200043A RID: 1082
	[Token(Token = "0x200043A")]
	[Flags]
	[Serializable]
	internal enum MessageEnum
	{
		// Token: 0x040013F3 RID: 5107
		[Token(Token = "0x40013F3")]
		NoArgs = 1,
		// Token: 0x040013F4 RID: 5108
		[Token(Token = "0x40013F4")]
		ArgsInline = 2,
		// Token: 0x040013F5 RID: 5109
		[Token(Token = "0x40013F5")]
		ArgsIsArray = 4,
		// Token: 0x040013F6 RID: 5110
		[Token(Token = "0x40013F6")]
		ArgsInArray = 8,
		// Token: 0x040013F7 RID: 5111
		[Token(Token = "0x40013F7")]
		NoContext = 16,
		// Token: 0x040013F8 RID: 5112
		[Token(Token = "0x40013F8")]
		ContextInline = 32,
		// Token: 0x040013F9 RID: 5113
		[Token(Token = "0x40013F9")]
		ContextInArray = 64,
		// Token: 0x040013FA RID: 5114
		[Token(Token = "0x40013FA")]
		MethodSignatureInArray = 128,
		// Token: 0x040013FB RID: 5115
		[Token(Token = "0x40013FB")]
		PropertyInArray = 256,
		// Token: 0x040013FC RID: 5116
		[Token(Token = "0x40013FC")]
		NoReturnValue = 512,
		// Token: 0x040013FD RID: 5117
		[Token(Token = "0x40013FD")]
		ReturnValueVoid = 1024,
		// Token: 0x040013FE RID: 5118
		[Token(Token = "0x40013FE")]
		ReturnValueInline = 2048,
		// Token: 0x040013FF RID: 5119
		[Token(Token = "0x40013FF")]
		ReturnValueInArray = 4096,
		// Token: 0x04001400 RID: 5120
		[Token(Token = "0x4001400")]
		ExceptionInArray = 8192,
		// Token: 0x04001401 RID: 5121
		[Token(Token = "0x4001401")]
		GenericMethod = 32768
	}
}
