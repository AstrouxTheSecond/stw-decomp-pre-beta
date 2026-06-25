using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000428 RID: 1064
	[Token(Token = "0x2000428")]
	internal sealed class MemberPrimitiveUnTyped
	{
		// Token: 0x0600220B RID: 8715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600220B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal MemberPrimitiveUnTyped()
		{
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600220C")]
		[Address(RVA = "0x65E1F0", Offset = "0x65D5F0", VA = "0x1065E1F0")]
		internal void Set(InternalPrimitiveTypeE typeInformation, object value)
		{
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600220D")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		internal void Set(InternalPrimitiveTypeE typeInformation)
		{
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600220E")]
		[Address(RVA = "0x665660", Offset = "0x664A60", VA = "0x10665660", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600220F")]
		[Address(RVA = "0x665630", Offset = "0x664A30", VA = "0x10665630", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002210")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x04001339 RID: 4921
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001339")]
		internal InternalPrimitiveTypeE typeInformation;

		// Token: 0x0400133A RID: 4922
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400133A")]
		internal object value;
	}
}
