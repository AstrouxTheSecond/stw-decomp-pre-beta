using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000418 RID: 1048
	[Token(Token = "0x2000418")]
	internal static class BinaryConverter
	{
		// Token: 0x060021C6 RID: 8646 RVA: 0x00014670 File Offset: 0x00012870
		[Token(Token = "0x60021C6")]
		[Address(RVA = "0x65E250", Offset = "0x65D650", VA = "0x1065E250")]
		internal static BinaryTypeEnum GetBinaryTypeInfo(Type type, WriteObjectInfo objectInfo, string typeName, ObjectWriter objectWriter, out object typeInformation, out int assemId)
		{
			return BinaryTypeEnum.Primitive;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x00014688 File Offset: 0x00012888
		[Token(Token = "0x60021C7")]
		[Address(RVA = "0x65E510", Offset = "0x65D910", VA = "0x1065E510")]
		internal static BinaryTypeEnum GetParserBinaryTypeInfo(Type type, out object typeInformation)
		{
			return BinaryTypeEnum.Primitive;
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021C8")]
		[Address(RVA = "0x65EDD0", Offset = "0x65E1D0", VA = "0x1065EDD0")]
		internal static void WriteTypeInfo(BinaryTypeEnum binaryTypeEnum, object typeInformation, int assemId, __BinaryWriter sout)
		{
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60021C9")]
		[Address(RVA = "0x65E710", Offset = "0x65DB10", VA = "0x1065E710")]
		internal static object ReadTypeInfo(BinaryTypeEnum binaryTypeEnum, __BinaryParser input, out int assemId)
		{
			return null;
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021CA")]
		[Address(RVA = "0x65E880", Offset = "0x65DC80", VA = "0x1065E880")]
		internal static void TypeFromInfo(BinaryTypeEnum binaryTypeEnum, object typeInformation, ObjectReader objectReader, BinaryAssemblyInfo assemblyInfo, out InternalPrimitiveTypeE primitiveTypeEnum, out string typeString, out Type type, out bool isVariant)
		{
		}
	}
}
