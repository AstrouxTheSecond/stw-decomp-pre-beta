using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000420 RID: 1056
	[Token(Token = "0x2000420")]
	internal sealed class BinaryMethodReturn
	{
		// Token: 0x060021E7 RID: 8679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E7")]
		[Address(RVA = "0x65FCE0", Offset = "0x65F0E0", VA = "0x1065FCE0")]
		static BinaryMethodReturn()
		{
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E8")]
		[Address(RVA = "0x65FD60", Offset = "0x65F160", VA = "0x1065FD60")]
		internal BinaryMethodReturn()
		{
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021E9")]
		[Address(RVA = "0x65F9D0", Offset = "0x65EDD0", VA = "0x1065F9D0", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021EA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x04001312 RID: 4882
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001312")]
		private object returnValue;

		// Token: 0x04001313 RID: 4883
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001313")]
		private object[] args;

		// Token: 0x04001314 RID: 4884
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001314")]
		private object callContext;

		// Token: 0x04001315 RID: 4885
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001315")]
		private Type[] argTypes;

		// Token: 0x04001316 RID: 4886
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001316")]
		private bool bArgsPrimitive;

		// Token: 0x04001317 RID: 4887
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001317")]
		private MessageEnum messageEnum;

		// Token: 0x04001318 RID: 4888
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001318")]
		private Type returnType;

		// Token: 0x04001319 RID: 4889
		[Token(Token = "0x4001319")]
		private static object instanceOfVoid;
	}
}
