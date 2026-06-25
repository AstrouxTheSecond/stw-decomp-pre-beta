using System;
using System.Reflection;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000088")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public class DefaultSerializationBinder : SerializationBinder, ISerializationBinder
	{
		// Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x43BB50", Offset = "0x43AF50", VA = "0x1043BB50")]
		public DefaultSerializationBinder()
		{
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x43B6A0", Offset = "0x43AAA0", VA = "0x1043B6A0")]
		private Type GetTypeFromTypeNameKey([Attribute(Name = "NullableAttribute", RVA = "0x30860", Offset = "0x2FC60")] StructMultiKey<string, string> typeNameKey)
		{
			return null;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x43B480", Offset = "0x43A880", VA = "0x1043B480")]
		private Type GetGenericTypeFromTypeName(string typeName, Assembly assembly)
		{
			return null;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0x43B650", Offset = "0x43AA50", VA = "0x1043B650")]
		private Type GetTypeByName([Attribute(Name = "NullableAttribute", RVA = "0x309B0", Offset = "0x2FDB0")] StructMultiKey<string, string> typeNameKey)
		{
			return null;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x43B3E0", Offset = "0x43A7E0", VA = "0x1043B3E0", Slot = "5")]
		public override Type BindToType([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] string assemblyName, string typeName)
		{
			return null;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x43B380", Offset = "0x43A780", VA = "0x1043B380", Slot = "4")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void BindToName([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] Type serializedType, out string assemblyName, out string typeName)
		{
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0x43BAA0", Offset = "0x43AEA0", VA = "0x1043BAA0")]
		static DefaultSerializationBinder()
		{
		}

		// Token: 0x040001D5 RID: 469
		[Token(Token = "0x40001D5")]
		internal static readonly DefaultSerializationBinder Instance;

		// Token: 0x040001D6 RID: 470
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D6")]
		[Attribute(Name = "NullableAttribute", RVA = "0x306F0", Offset = "0x2FAF0")]
		private readonly ThreadSafeStore<StructMultiKey<string, string>, Type> _typeCache;
	}
}
