using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020001AB RID: 427
	[Token(Token = "0x20001AB")]
	internal struct InputRecord
	{
		// Token: 0x0400088A RID: 2186
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400088A")]
		public short EventType;

		// Token: 0x0400088B RID: 2187
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x400088B")]
		public bool KeyDown;

		// Token: 0x0400088C RID: 2188
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400088C")]
		public short RepeatCount;

		// Token: 0x0400088D RID: 2189
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x400088D")]
		public short VirtualKeyCode;

		// Token: 0x0400088E RID: 2190
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400088E")]
		public short VirtualScanCode;

		// Token: 0x0400088F RID: 2191
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x400088F")]
		public char Character;

		// Token: 0x04000890 RID: 2192
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000890")]
		public int ControlKeyState;

		// Token: 0x04000891 RID: 2193
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000891")]
		private int pad1;

		// Token: 0x04000892 RID: 2194
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000892")]
		private bool pad2;
	}
}
