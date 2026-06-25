using System;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020001A0 RID: 416
	[Token(Token = "0x20001A0")]
	internal class ArraySpec : ModifierSpec
	{
		// Token: 0x06000F95 RID: 3989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F95")]
		[Address(RVA = "0x6D72C0", Offset = "0x6D66C0", VA = "0x106D72C0")]
		internal ArraySpec(int dimensions, bool bound)
		{
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F96")]
		[Address(RVA = "0x98D100", Offset = "0x98C500", VA = "0x1098D100", Slot = "4")]
		public Type Resolve(Type type)
		{
			return null;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F97")]
		[Address(RVA = "0x98D070", Offset = "0x98C470", VA = "0x1098D070", Slot = "5")]
		public StringBuilder Append(StringBuilder sb)
		{
			return null;
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F98")]
		[Address(RVA = "0x98D170", Offset = "0x98C570", VA = "0x1098D170", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000860 RID: 2144
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000860")]
		private int dimensions;

		// Token: 0x04000861 RID: 2145
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000861")]
		private bool bound;
	}
}
