using System;
using System.Collections;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000113 RID: 275
	[Token(Token = "0x2000113")]
	internal class ReflectionHelper
	{
		// Token: 0x06000C92 RID: 3218 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C92")]
		[Address(RVA = "0x50B760", Offset = "0x50AB60", VA = "0x1050B760")]
		public void RegisterSchemaType(XmlTypeMapping map, string xmlType, string ns)
		{
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C93")]
		[Address(RVA = "0x50B5D0", Offset = "0x50A9D0", VA = "0x1050B5D0")]
		public XmlTypeMapping GetRegisteredSchemaType(string xmlType, string ns)
		{
			return null;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C94")]
		[Address(RVA = "0x50B680", Offset = "0x50AA80", VA = "0x1050B680")]
		public void RegisterClrType(XmlTypeMapping map, Type type, string ns)
		{
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C95")]
		[Address(RVA = "0x50B4D0", Offset = "0x50A8D0", VA = "0x1050B4D0")]
		public XmlTypeMapping GetRegisteredClrType(Type type, string ns)
		{
			return null;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C96")]
		[Address(RVA = "0x50B260", Offset = "0x50A660", VA = "0x1050B260")]
		public static void CheckSerializableType(Type type, bool allowPrivateConstructors)
		{
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C97")]
		[Address(RVA = "0x50B830", Offset = "0x50AC30", VA = "0x1050B830")]
		public ReflectionHelper()
		{
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C98")]
		[Address(RVA = "0x50B7F0", Offset = "0x50ABF0", VA = "0x1050B7F0")]
		static ReflectionHelper()
		{
		}

		// Token: 0x04000692 RID: 1682
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000692")]
		private Hashtable _clrTypes;

		// Token: 0x04000693 RID: 1683
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000693")]
		private Hashtable _schemaTypes;

		// Token: 0x04000694 RID: 1684
		[Token(Token = "0x4000694")]
		private static readonly ParameterModifier[] empty_modifiers;
	}
}
