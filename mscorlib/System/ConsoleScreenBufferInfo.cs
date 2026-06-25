using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020001AE RID: 430
	[Token(Token = "0x20001AE")]
	internal struct ConsoleScreenBufferInfo
	{
		// Token: 0x04000899 RID: 2201
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000899")]
		public Coord Size;

		// Token: 0x0400089A RID: 2202
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400089A")]
		public Coord CursorPosition;

		// Token: 0x0400089B RID: 2203
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400089B")]
		public short Attribute;

		// Token: 0x0400089C RID: 2204
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x400089C")]
		public SmallRect Window;

		// Token: 0x0400089D RID: 2205
		[FieldOffset(Offset = "0x12")]
		[Token(Token = "0x400089D")]
		public Coord MaxWindowSize;
	}
}
