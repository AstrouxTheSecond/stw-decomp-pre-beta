using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200042C RID: 1068
	[Token(Token = "0x200042C")]
	internal sealed class ObjectMap
	{
		// Token: 0x06002220 RID: 8736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002220")]
		[Address(RVA = "0x665EB0", Offset = "0x6652B0", VA = "0x10665EB0")]
		internal ObjectMap(string objectName, Type objectType, string[] memberNames, ObjectReader objectReader, int objectId, BinaryAssemblyInfo assemblyInfo)
		{
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002221")]
		[Address(RVA = "0x665B50", Offset = "0x664F50", VA = "0x10665B50")]
		internal ObjectMap(string objectName, string[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, object[] typeInformationA, int[] memberAssemIds, ObjectReader objectReader, int objectId, BinaryAssemblyInfo assemblyInfo, SizedArray assemIdToAssemblyTable)
		{
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002222")]
		[Address(RVA = "0x665A40", Offset = "0x664E40", VA = "0x10665A40")]
		internal ReadObjectInfo CreateObjectInfo(ref SerializationInfo si, ref object[] memberData)
		{
			return null;
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002223")]
		[Address(RVA = "0x665A90", Offset = "0x664E90", VA = "0x10665A90")]
		internal static ObjectMap Create(string name, Type objectType, string[] memberNames, ObjectReader objectReader, int objectId, BinaryAssemblyInfo assemblyInfo)
		{
			return null;
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002224")]
		[Address(RVA = "0x665AF0", Offset = "0x664EF0", VA = "0x10665AF0")]
		internal static ObjectMap Create(string name, string[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, object[] typeInformationA, int[] memberAssemIds, ObjectReader objectReader, int objectId, BinaryAssemblyInfo assemblyInfo, SizedArray assemIdToAssemblyTable)
		{
			return null;
		}

		// Token: 0x0400133D RID: 4925
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400133D")]
		internal string objectName;

		// Token: 0x0400133E RID: 4926
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400133E")]
		internal Type objectType;

		// Token: 0x0400133F RID: 4927
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400133F")]
		internal BinaryTypeEnum[] binaryTypeEnumA;

		// Token: 0x04001340 RID: 4928
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001340")]
		internal object[] typeInformationA;

		// Token: 0x04001341 RID: 4929
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001341")]
		internal Type[] memberTypes;

		// Token: 0x04001342 RID: 4930
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001342")]
		internal string[] memberNames;

		// Token: 0x04001343 RID: 4931
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001343")]
		internal ReadObjectInfo objectInfo;

		// Token: 0x04001344 RID: 4932
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001344")]
		internal bool isInitObjectInfo;

		// Token: 0x04001345 RID: 4933
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001345")]
		internal ObjectReader objectReader;

		// Token: 0x04001346 RID: 4934
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001346")]
		internal int objectId;

		// Token: 0x04001347 RID: 4935
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001347")]
		internal BinaryAssemblyInfo assemblyInfo;
	}
}
