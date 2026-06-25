using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000151 RID: 337
	[Token(Token = "0x2000151")]
	internal struct UnSafeCharBuffer
	{
		// Token: 0x06000D7F RID: 3455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D7F")]
		[Address(RVA = "0xFF88C0", Offset = "0xFF7CC0", VA = "0x10FF88C0")]
		public unsafe UnSafeCharBuffer(char* buffer, int bufferSize)
		{
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D80")]
		[Address(RVA = "0xFF8820", Offset = "0xFF7C20", VA = "0x10FF8820")]
		public void AppendString(string stringToAppend)
		{
		}

		// Token: 0x0400055F RID: 1375
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400055F")]
		private unsafe char* m_buffer;

		// Token: 0x04000560 RID: 1376
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000560")]
		private int m_totalSize;

		// Token: 0x04000561 RID: 1377
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000561")]
		private int m_length;
	}
}
