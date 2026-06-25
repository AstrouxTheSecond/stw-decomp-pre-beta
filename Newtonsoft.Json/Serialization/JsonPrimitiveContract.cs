using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A1 RID: 161
	[Token(Token = "0x20000A1")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class JsonPrimitiveContract : JsonContract
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00003060 File Offset: 0x00001260
		// (set) Token: 0x0600035A RID: 858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A9")]
		internal PrimitiveTypeCode TypeCode
		{
			[Token(Token = "0x6000359")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			[CompilerGenerated]
			get
			{
				return PrimitiveTypeCode.Empty;
			}
			[Token(Token = "0x600035A")]
			[Address(RVA = "0x1DD4C0", Offset = "0x1DC8C0", VA = "0x101DD4C0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600035B")]
		[Address(RVA = "0x4424B0", Offset = "0x4418B0", VA = "0x104424B0")]
		public JsonPrimitiveContract(Type underlyingType)
		{
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600035C")]
		[Address(RVA = "0x4422D0", Offset = "0x4416D0", VA = "0x104422D0")]
		static JsonPrimitiveContract()
		{
		}

		// Token: 0x04000230 RID: 560
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000230")]
		[CompilerGenerated]
		private PrimitiveTypeCode <TypeCode>k__BackingField;

		// Token: 0x04000231 RID: 561
		[Token(Token = "0x4000231")]
		private static readonly Dictionary<Type, ReadType> ReadTypeMap;
	}
}
