using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200041F RID: 1055
	[Token(Token = "0x200041F")]
	internal sealed class BinaryMethodCall
	{
		// Token: 0x060021E4 RID: 8676 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E4")]
		[Address(RVA = "0x65F740", Offset = "0x65EB40", VA = "0x1065F740")]
		internal void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void Dump()
		{
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E6")]
		[Address(RVA = "0x65F9B0", Offset = "0x65EDB0", VA = "0x1065F9B0")]
		public BinaryMethodCall()
		{
		}

		// Token: 0x0400130B RID: 4875
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400130B")]
		private string methodName;

		// Token: 0x0400130C RID: 4876
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400130C")]
		private string typeName;

		// Token: 0x0400130D RID: 4877
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400130D")]
		private object[] args;

		// Token: 0x0400130E RID: 4878
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400130E")]
		private object callContext;

		// Token: 0x0400130F RID: 4879
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400130F")]
		private Type[] argTypes;

		// Token: 0x04001310 RID: 4880
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001310")]
		private bool bArgsPrimitive;

		// Token: 0x04001311 RID: 4881
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001311")]
		private MessageEnum messageEnum;
	}
}
