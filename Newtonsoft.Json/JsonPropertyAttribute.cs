using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000023 RID: 35
	[Token(Token = "0x2000023")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13FD0", Offset = "0x133D0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13FD0", Offset = "0x133D0")]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
	public sealed class JsonPropertyAttribute : Attribute
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700000F")]
		public Type ItemConverterType
		{
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000010")]
		[Attribute(Name = "NullableAttribute", RVA = "0x143A0", Offset = "0x137A0")]
		public object[] ItemConverterParameters
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000011")]
		public Type NamingStrategyType
		{
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000012")]
		[Attribute(Name = "NullableAttribute", RVA = "0x144B0", Offset = "0x138B0")]
		public object[] NamingStrategyParameters
		{
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000013")]
		public string PropertyName
		{
			[Token(Token = "0x6000043")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004C")]
		internal NullValueHandling? _nullValueHandling;

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004D")]
		internal DefaultValueHandling? _defaultValueHandling;

		// Token: 0x0400004E RID: 78
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400004E")]
		internal ReferenceLoopHandling? _referenceLoopHandling;

		// Token: 0x0400004F RID: 79
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400004F")]
		internal ObjectCreationHandling? _objectCreationHandling;

		// Token: 0x04000050 RID: 80
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000050")]
		internal TypeNameHandling? _typeNameHandling;

		// Token: 0x04000051 RID: 81
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000051")]
		internal bool? _isReference;

		// Token: 0x04000052 RID: 82
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000052")]
		internal int? _order;

		// Token: 0x04000053 RID: 83
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000053")]
		internal Required? _required;

		// Token: 0x04000054 RID: 84
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000054")]
		internal bool? _itemIsReference;

		// Token: 0x04000055 RID: 85
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000055")]
		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		// Token: 0x04000056 RID: 86
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000056")]
		internal TypeNameHandling? _itemTypeNameHandling;

		// Token: 0x04000057 RID: 87
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000057")]
		[CompilerGenerated]
		private Type <ItemConverterType>k__BackingField;

		// Token: 0x04000058 RID: 88
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000058")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x14090", Offset = "0x13490")]
		private object[] <ItemConverterParameters>k__BackingField;

		// Token: 0x04000059 RID: 89
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000059")]
		[CompilerGenerated]
		private Type <NamingStrategyType>k__BackingField;

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400005A")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x14180", Offset = "0x13580")]
		private object[] <NamingStrategyParameters>k__BackingField;

		// Token: 0x0400005B RID: 91
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400005B")]
		[CompilerGenerated]
		private string <PropertyName>k__BackingField;
	}
}
