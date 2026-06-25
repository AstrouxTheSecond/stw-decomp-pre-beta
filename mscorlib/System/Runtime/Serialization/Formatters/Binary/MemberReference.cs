using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000429 RID: 1065
	[Token(Token = "0x2000429")]
	internal sealed class MemberReference
	{
		// Token: 0x06002211 RID: 8721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002211")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal MemberReference()
		{
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002212")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		internal void Set(int idRef)
		{
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002213")]
		[Address(RVA = "0x665690", Offset = "0x664A90", VA = "0x10665690", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002214")]
		[Address(RVA = "0x65EFC0", Offset = "0x65E3C0", VA = "0x1065EFC0", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002215")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x0400133B RID: 4923
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400133B")]
		internal int idRef;
	}
}
