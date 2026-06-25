using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000426 RID: 1062
	[Token(Token = "0x2000426")]
	internal sealed class BinaryObjectWithMapTyped
	{
		// Token: 0x06002201 RID: 8705 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002201")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryObjectWithMapTyped()
		{
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002202")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal BinaryObjectWithMapTyped(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002203")]
		[Address(RVA = "0x660030", Offset = "0x65F430", VA = "0x10660030")]
		internal void Set(int objectId, string name, int numMembers, string[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, object[] typeInformationA, int[] memberAssemIds, int assemId)
		{
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002204")]
		[Address(RVA = "0x660080", Offset = "0x65F480", VA = "0x10660080", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002205")]
		[Address(RVA = "0x65FDC0", Offset = "0x65F1C0", VA = "0x1065FDC0", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x04001327 RID: 4903
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001327")]
		internal BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x04001328 RID: 4904
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001328")]
		internal int objectId;

		// Token: 0x04001329 RID: 4905
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001329")]
		internal string name;

		// Token: 0x0400132A RID: 4906
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400132A")]
		internal int numMembers;

		// Token: 0x0400132B RID: 4907
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400132B")]
		internal string[] memberNames;

		// Token: 0x0400132C RID: 4908
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400132C")]
		internal BinaryTypeEnum[] binaryTypeEnumA;

		// Token: 0x0400132D RID: 4909
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400132D")]
		internal object[] typeInformationA;

		// Token: 0x0400132E RID: 4910
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400132E")]
		internal int[] memberAssemIds;

		// Token: 0x0400132F RID: 4911
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400132F")]
		internal int assemId;
	}
}
