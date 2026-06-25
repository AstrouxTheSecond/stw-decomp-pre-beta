using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000058")]
	public struct TMP_FontStyleStack
	{
		// Token: 0x06000513 RID: 1299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A1")]
		[Address(RVA = "0x334EF0", Offset = "0x3342F0", VA = "0x10334EF0")]
		public void Clear()
		{
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00004218 File Offset: 0x00002418
		[Token(Token = "0x60004A2")]
		[Address(RVA = "0x334E20", Offset = "0x334220", VA = "0x10334E20")]
		public byte Add(FontStyles style)
		{
			return 0;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00004230 File Offset: 0x00002430
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0x334F10", Offset = "0x334310", VA = "0x10334F10")]
		public byte Remove(FontStyles style)
		{
			return 0;
		}

		// Token: 0x040004E3 RID: 1251
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000450")]
		public byte bold;

		// Token: 0x040004E4 RID: 1252
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x4000451")]
		public byte italic;

		// Token: 0x040004E5 RID: 1253
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000452")]
		public byte underline;

		// Token: 0x040004E6 RID: 1254
		[FieldOffset(Offset = "0x3")]
		[Token(Token = "0x4000453")]
		public byte strikethrough;

		// Token: 0x040004E7 RID: 1255
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000454")]
		public byte highlight;

		// Token: 0x040004E8 RID: 1256
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x4000455")]
		public byte superscript;

		// Token: 0x040004E9 RID: 1257
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x4000456")]
		public byte subscript;

		// Token: 0x040004EA RID: 1258
		[FieldOffset(Offset = "0x7")]
		[Token(Token = "0x4000457")]
		public byte uppercase;

		// Token: 0x040004EB RID: 1259
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000458")]
		public byte lowercase;

		// Token: 0x040004EC RID: 1260
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000459")]
		public byte smallcaps;
	}
}
