using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000430 RID: 1072
	[Token(Token = "0x2000430")]
	[Serializable]
	internal enum BinaryTypeEnum
	{
		// Token: 0x040013A4 RID: 5028
		[Token(Token = "0x40013A4")]
		Primitive,
		// Token: 0x040013A5 RID: 5029
		[Token(Token = "0x40013A5")]
		String,
		// Token: 0x040013A6 RID: 5030
		[Token(Token = "0x40013A6")]
		Object,
		// Token: 0x040013A7 RID: 5031
		[Token(Token = "0x40013A7")]
		ObjectUrt,
		// Token: 0x040013A8 RID: 5032
		[Token(Token = "0x40013A8")]
		ObjectUser,
		// Token: 0x040013A9 RID: 5033
		[Token(Token = "0x40013A9")]
		ObjectArray,
		// Token: 0x040013AA RID: 5034
		[Token(Token = "0x40013AA")]
		StringArray,
		// Token: 0x040013AB RID: 5035
		[Token(Token = "0x40013AB")]
		PrimitiveArray
	}
}
