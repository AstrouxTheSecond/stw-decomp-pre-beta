using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Represents a local variable within a method or constructor.</summary>
	// Token: 0x02000263 RID: 611
	[Token(Token = "0x2000263")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xEEA0", Offset = "0xE2A0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xEEA0", Offset = "0xE2A0")]
	[StructLayout(0)]
	public sealed class LocalBuilder : LocalVariableInfo
	{
		// Token: 0x04000B54 RID: 2900
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B54")]
		private string name;

		// Token: 0x04000B55 RID: 2901
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B55")]
		internal ILGenerator ilgen;

		// Token: 0x04000B56 RID: 2902
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B56")]
		private int startOffset;

		// Token: 0x04000B57 RID: 2903
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B57")]
		private int endOffset;
	}
}
