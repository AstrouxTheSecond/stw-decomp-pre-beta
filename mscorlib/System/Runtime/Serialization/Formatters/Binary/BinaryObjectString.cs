using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000421 RID: 1057
	[Token(Token = "0x2000421")]
	internal sealed class BinaryObjectString
	{
		// Token: 0x060021EB RID: 8683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021EB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryObjectString()
		{
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021EC")]
		[Address(RVA = "0x65E1F0", Offset = "0x65D5F0", VA = "0x1065E1F0")]
		internal void Set(int objectId, string value)
		{
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021ED")]
		[Address(RVA = "0x65FD80", Offset = "0x65F180", VA = "0x1065FD80", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021EE")]
		[Address(RVA = "0x65E1B0", Offset = "0x65D5B0", VA = "0x1065E1B0", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021EF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x0400131A RID: 4890
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400131A")]
		internal int objectId;

		// Token: 0x0400131B RID: 4891
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400131B")]
		internal string value;
	}
}
