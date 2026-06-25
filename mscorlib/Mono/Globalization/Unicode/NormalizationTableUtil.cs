using System;
using Cpp2IlInjected;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000027 RID: 39
	[Token(Token = "0x2000027")]
	internal class NormalizationTableUtil
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x8A38F0", Offset = "0x8A2CF0", VA = "0x108A38F0")]
		static NormalizationTableUtil()
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x8A3880", Offset = "0x8A2C80", VA = "0x108A3880")]
		public static int PropIdx(int cp)
		{
			return 0;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x8A3810", Offset = "0x8A2C10", VA = "0x108A3810")]
		public static int MapIdx(int cp)
		{
			return 0;
		}

		// Token: 0x0400007D RID: 125
		[Token(Token = "0x400007D")]
		public static readonly CodePointIndexer Prop;

		// Token: 0x0400007E RID: 126
		[Token(Token = "0x400007E")]
		public static readonly CodePointIndexer Map;

		// Token: 0x0400007F RID: 127
		[Token(Token = "0x400007F")]
		public static readonly CodePointIndexer Combining;

		// Token: 0x04000080 RID: 128
		[Token(Token = "0x4000080")]
		public static readonly CodePointIndexer Composite;

		// Token: 0x04000081 RID: 129
		[Token(Token = "0x4000081")]
		public static readonly CodePointIndexer Helper;
	}
}
