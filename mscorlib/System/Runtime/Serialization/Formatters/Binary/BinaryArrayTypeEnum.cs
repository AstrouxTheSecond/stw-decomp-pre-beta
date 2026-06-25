using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000431 RID: 1073
	[Token(Token = "0x2000431")]
	[Serializable]
	internal enum BinaryArrayTypeEnum
	{
		// Token: 0x040013AD RID: 5037
		[Token(Token = "0x40013AD")]
		Single,
		// Token: 0x040013AE RID: 5038
		[Token(Token = "0x40013AE")]
		Jagged,
		// Token: 0x040013AF RID: 5039
		[Token(Token = "0x40013AF")]
		Rectangular,
		// Token: 0x040013B0 RID: 5040
		[Token(Token = "0x40013B0")]
		SingleOffset,
		// Token: 0x040013B1 RID: 5041
		[Token(Token = "0x40013B1")]
		JaggedOffset,
		// Token: 0x040013B2 RID: 5042
		[Token(Token = "0x40013B2")]
		RectangularOffset
	}
}
