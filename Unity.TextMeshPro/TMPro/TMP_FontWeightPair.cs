using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200002B RID: 43
	[Token(Token = "0x200001E")]
	[Serializable]
	public struct TMP_FontWeightPair
	{
		// Token: 0x04000116 RID: 278
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000EB")]
		public TMP_FontAsset regularTypeface;

		// Token: 0x04000117 RID: 279
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000EC")]
		public TMP_FontAsset italicTypeface;
	}
}
