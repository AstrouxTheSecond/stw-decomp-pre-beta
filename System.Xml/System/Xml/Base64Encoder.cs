using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x200001F")]
	internal abstract class Base64Encoder
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x646070", Offset = "0x645470", VA = "0x10646070")]
		internal Base64Encoder()
		{
		}

		// Token: 0x0600009E RID: 158
		[Token(Token = "0x600009E")]
		[Address(Slot = "4")]
		internal abstract void WriteChars(char[] chars, int index, int count);

		// Token: 0x0600009F RID: 159 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x645D30", Offset = "0x645130", VA = "0x10645D30")]
		internal void Encode(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x645FE0", Offset = "0x6453E0", VA = "0x10645FE0")]
		internal void Flush()
		{
		}

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000B8")]
		private byte[] leftOverBytes;

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000B9")]
		private int leftOverBytesCount;

		// Token: 0x040000BA RID: 186
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000BA")]
		private char[] charsLine;
	}
}
