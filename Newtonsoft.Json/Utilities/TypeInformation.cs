using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000040 RID: 64
	[Token(Token = "0x2000040")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal class TypeInformation
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000048")]
		public Type Type
		{
			[Token(Token = "0x6000137")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x17000049")]
		public PrimitiveTypeCode TypeCode
		{
			[Token(Token = "0x6000138")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return PrimitiveTypeCode.Empty;
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public TypeInformation(Type type, PrimitiveTypeCode typeCode)
		{
		}

		// Token: 0x0400014B RID: 331
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400014B")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;

		// Token: 0x0400014C RID: 332
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400014C")]
		[CompilerGenerated]
		private readonly PrimitiveTypeCode <TypeCode>k__BackingField;
	}
}
