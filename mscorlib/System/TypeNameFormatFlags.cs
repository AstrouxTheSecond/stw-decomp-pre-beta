using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000126 RID: 294
	[Token(Token = "0x2000126")]
	internal enum TypeNameFormatFlags
	{
		// Token: 0x0400046C RID: 1132
		[Token(Token = "0x400046C")]
		FormatBasic,
		// Token: 0x0400046D RID: 1133
		[Token(Token = "0x400046D")]
		FormatNamespace,
		// Token: 0x0400046E RID: 1134
		[Token(Token = "0x400046E")]
		FormatFullInst,
		// Token: 0x0400046F RID: 1135
		[Token(Token = "0x400046F")]
		FormatAssembly = 4,
		// Token: 0x04000470 RID: 1136
		[Token(Token = "0x4000470")]
		FormatSignature = 8,
		// Token: 0x04000471 RID: 1137
		[Token(Token = "0x4000471")]
		FormatNoVersion = 16,
		// Token: 0x04000472 RID: 1138
		[Token(Token = "0x4000472")]
		FormatAngleBrackets = 64,
		// Token: 0x04000473 RID: 1139
		[Token(Token = "0x4000473")]
		FormatStubInfo = 128,
		// Token: 0x04000474 RID: 1140
		[Token(Token = "0x4000474")]
		FormatGenericParam = 256,
		// Token: 0x04000475 RID: 1141
		[Token(Token = "0x4000475")]
		FormatSerialization = 259
	}
}
