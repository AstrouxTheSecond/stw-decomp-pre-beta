using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x0200011A RID: 282
	[Token(Token = "0x200011A")]
	internal class TypeTranslator
	{
		// Token: 0x06000CBC RID: 3260 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CBC")]
		[Address(RVA = "0x50FAF0", Offset = "0x50EEF0", VA = "0x1050FAF0")]
		static TypeTranslator()
		{
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBD")]
		[Address(RVA = "0x50EF90", Offset = "0x50E390", VA = "0x1050EF90")]
		public static TypeData GetTypeData(Type type)
		{
			return null;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBE")]
		[Address(RVA = "0x50EFF0", Offset = "0x50E3F0", VA = "0x1050EFF0")]
		public static TypeData GetTypeData(Type runtimeType, string xmlDataType, bool underlyingEnumType = false)
		{
			return null;
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBF")]
		[Address(RVA = "0x50EF40", Offset = "0x50E340", VA = "0x1050EF40")]
		public static TypeData GetPrimitiveTypeData(string typeName)
		{
			return null;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC0")]
		[Address(RVA = "0x50ED70", Offset = "0x50E170", VA = "0x1050ED70")]
		public static TypeData GetPrimitiveTypeData(string typeName, bool nullable)
		{
			return null;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC1")]
		[Address(RVA = "0x50EBF0", Offset = "0x50DFF0", VA = "0x1050EBF0")]
		public static TypeData FindPrimitiveTypeData(string typeName)
		{
			return null;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC2")]
		[Address(RVA = "0x50ECA0", Offset = "0x50E0A0", VA = "0x1050ECA0")]
		public static string GetArrayName(string elemName)
		{
			return null;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CC3")]
		[Address(RVA = "0x50FA10", Offset = "0x50EE10", VA = "0x1050FA10")]
		public static void ParseArrayType(string arrayType, out string type, out string ns, out string dimensions)
		{
		}

		// Token: 0x040006B4 RID: 1716
		[Token(Token = "0x40006B4")]
		private static Hashtable nameCache;

		// Token: 0x040006B5 RID: 1717
		[Token(Token = "0x40006B5")]
		private static Hashtable primitiveTypes;

		// Token: 0x040006B6 RID: 1718
		[Token(Token = "0x40006B6")]
		private static Hashtable primitiveArrayTypes;

		// Token: 0x040006B7 RID: 1719
		[Token(Token = "0x40006B7")]
		private static Hashtable nullableTypes;
	}
}
