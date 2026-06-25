using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200042D RID: 1069
	[Token(Token = "0x200042D")]
	internal sealed class ObjectProgress
	{
		// Token: 0x06002225 RID: 8741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002225")]
		[Address(RVA = "0x6664C0", Offset = "0x6658C0", VA = "0x106664C0")]
		internal ObjectProgress()
		{
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002226")]
		[Address(RVA = "0x6662B0", Offset = "0x6656B0", VA = "0x106662B0")]
		internal void Init()
		{
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002227")]
		[Address(RVA = "0x666190", Offset = "0x665590", VA = "0x10666190")]
		internal void ArrayCountIncrement(int value)
		{
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x000146D0 File Offset: 0x000128D0
		[Token(Token = "0x6002228")]
		[Address(RVA = "0x6661A0", Offset = "0x6655A0", VA = "0x106661A0")]
		internal bool GetNext(out BinaryTypeEnum outBinaryTypeEnum, out object outTypeInformation)
		{
			return default(bool);
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002229")]
		[Address(RVA = "0x666490", Offset = "0x665890", VA = "0x10666490")]
		static ObjectProgress()
		{
		}

		// Token: 0x04001348 RID: 4936
		[Token(Token = "0x4001348")]
		internal static int opRecordIdCount;

		// Token: 0x04001349 RID: 4937
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001349")]
		internal bool isInitial;

		// Token: 0x0400134A RID: 4938
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400134A")]
		internal int count;

		// Token: 0x0400134B RID: 4939
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400134B")]
		internal BinaryTypeEnum expectedType;

		// Token: 0x0400134C RID: 4940
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400134C")]
		internal object expectedTypeInformation;

		// Token: 0x0400134D RID: 4941
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400134D")]
		internal string name;

		// Token: 0x0400134E RID: 4942
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400134E")]
		internal InternalObjectTypeE objectTypeEnum;

		// Token: 0x0400134F RID: 4943
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400134F")]
		internal InternalMemberTypeE memberTypeEnum;

		// Token: 0x04001350 RID: 4944
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001350")]
		internal InternalMemberValueE memberValueEnum;

		// Token: 0x04001351 RID: 4945
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001351")]
		internal Type dtType;

		// Token: 0x04001352 RID: 4946
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001352")]
		internal int numItems;

		// Token: 0x04001353 RID: 4947
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001353")]
		internal BinaryTypeEnum binaryTypeEnum;

		// Token: 0x04001354 RID: 4948
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001354")]
		internal object typeInformation;

		// Token: 0x04001355 RID: 4949
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001355")]
		internal int nullCount;

		// Token: 0x04001356 RID: 4950
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001356")]
		internal int memberLength;

		// Token: 0x04001357 RID: 4951
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001357")]
		internal BinaryTypeEnum[] binaryTypeEnumA;

		// Token: 0x04001358 RID: 4952
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4001358")]
		internal object[] typeInformationA;

		// Token: 0x04001359 RID: 4953
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001359")]
		internal string[] memberNames;

		// Token: 0x0400135A RID: 4954
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400135A")]
		internal Type[] memberTypes;

		// Token: 0x0400135B RID: 4955
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400135B")]
		internal ParseRecord pr;
	}
}
