using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000032 RID: 50
	[Token(Token = "0x2000032")]
	internal class ByteStack
	{
		// Token: 0x06000177 RID: 375 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x64A320", Offset = "0x649720", VA = "0x1064A320")]
		public ByteStack(int growthRate)
		{
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000178")]
		[Address(RVA = "0x64A280", Offset = "0x649680", VA = "0x1064A280")]
		public void Push(byte data)
		{
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00002EB0 File Offset: 0x000010B0
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x64A240", Offset = "0x649640", VA = "0x1064A240")]
		public byte Pop()
		{
			return 0;
		}

		// Token: 0x04000183 RID: 387
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000183")]
		private byte[] stack;

		// Token: 0x04000184 RID: 388
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000184")]
		private int growthRate;

		// Token: 0x04000185 RID: 389
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000185")]
		private int top;

		// Token: 0x04000186 RID: 390
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000186")]
		private int size;
	}
}
