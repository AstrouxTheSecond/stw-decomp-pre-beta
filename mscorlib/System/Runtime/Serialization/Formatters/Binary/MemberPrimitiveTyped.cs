using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000424 RID: 1060
	[Token(Token = "0x2000424")]
	internal sealed class MemberPrimitiveTyped
	{
		// Token: 0x060021F6 RID: 8694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F6")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal MemberPrimitiveTyped()
		{
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F7")]
		[Address(RVA = "0x65E1F0", Offset = "0x65D5F0", VA = "0x1065E1F0")]
		internal void Set(InternalPrimitiveTypeE primitiveTypeEnum, object value)
		{
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F8")]
		[Address(RVA = "0x6655E0", Offset = "0x6649E0", VA = "0x106655E0", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021F9")]
		[Address(RVA = "0x6655A0", Offset = "0x6649A0", VA = "0x106655A0", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021FA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x0400131F RID: 4895
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400131F")]
		internal InternalPrimitiveTypeE primitiveTypeEnum;

		// Token: 0x04001320 RID: 4896
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001320")]
		internal object value;
	}
}
