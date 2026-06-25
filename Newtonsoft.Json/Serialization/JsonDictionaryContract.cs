using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200009C RID: 156
	[Token(Token = "0x200009C")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	public class JsonDictionaryContract : JsonContainerContract
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000093")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3C5D0", Offset = "0x3B9D0")]
		public Func<string, string> DictionaryKeyResolver
		{
			[Token(Token = "0x6000330")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000331")]
			[Address(RVA = "0x441C10", Offset = "0x441010", VA = "0x10441C10")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x3C270", Offset = "0x3B670")]
			set
			{
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000094")]
		public Type DictionaryKeyType
		{
			[Token(Token = "0x6000332")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000095")]
		public Type DictionaryValueType
		{
			[Token(Token = "0x6000333")]
			[Address(RVA = "0x1AAE60", Offset = "0x1AA260", VA = "0x101AAE60")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000096")]
		internal JsonContract KeyContract
		{
			[Token(Token = "0x6000334")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000335")]
			[Address(RVA = "0x1C85C0", Offset = "0x1C79C0", VA = "0x101C85C0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000097 RID: 151
		// (set) Token: 0x06000336 RID: 822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000097")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3C7C0", Offset = "0x3BBC0")]
		public ObjectConstructor<object> OverrideCreator
		{
			[Token(Token = "0x6000336")]
			[Address(RVA = "0x1AB150", Offset = "0x1AA550", VA = "0x101AB150")]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x3C430", Offset = "0x3B830")]
			set
			{
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00002FD0 File Offset: 0x000011D0
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000098")]
		public bool HasParameterizedCreator
		{
			[Token(Token = "0x6000337")]
			[Address(RVA = "0x2C1DB0", Offset = "0x2C11B0", VA = "0x102C1DB0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000338")]
			[Address(RVA = "0x2C1F50", Offset = "0x2C1350", VA = "0x102C1F50")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00002FE8 File Offset: 0x000011E8
		[Token(Token = "0x17000099")]
		internal bool HasParameterizedCreatorInternal
		{
			[Token(Token = "0x6000339")]
			[Address(RVA = "0x441BA0", Offset = "0x440FA0", VA = "0x10441BA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x4410A0", Offset = "0x4404A0", VA = "0x104410A0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public JsonDictionaryContract(Type underlyingType)
		{
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x440E10", Offset = "0x440210", VA = "0x10440E10")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		internal IWrappedDictionary CreateWrapper(object dictionary)
		{
			return null;
		}

		// Token: 0x04000212 RID: 530
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000212")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x3BC10", Offset = "0x3B010")]
		private Func<string, string> <DictionaryKeyResolver>k__BackingField;

		// Token: 0x04000213 RID: 531
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000213")]
		[CompilerGenerated]
		private readonly Type <DictionaryKeyType>k__BackingField;

		// Token: 0x04000214 RID: 532
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000214")]
		[CompilerGenerated]
		private readonly Type <DictionaryValueType>k__BackingField;

		// Token: 0x04000215 RID: 533
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000215")]
		[CompilerGenerated]
		private JsonContract <KeyContract>k__BackingField;

		// Token: 0x04000216 RID: 534
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000216")]
		private readonly Type _genericCollectionDefinitionType;

		// Token: 0x04000217 RID: 535
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000217")]
		private Type _genericWrapperType;

		// Token: 0x04000218 RID: 536
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000218")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3BF10", Offset = "0x3B310")]
		private ObjectConstructor<object> _genericWrapperCreator;

		// Token: 0x04000219 RID: 537
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000219")]
		[CompilerGenerated]
		private readonly bool <ShouldCreateWrapper>k__BackingField;

		// Token: 0x0400021A RID: 538
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x400021A")]
		private readonly ConstructorInfo _parameterizedConstructor;

		// Token: 0x0400021B RID: 539
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400021B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3BFD0", Offset = "0x3B3D0")]
		private ObjectConstructor<object> _overrideCreator;

		// Token: 0x0400021C RID: 540
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x400021C")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3C0A0", Offset = "0x3B4A0")]
		private ObjectConstructor<object> _parameterizedCreator;

		// Token: 0x0400021D RID: 541
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400021D")]
		[CompilerGenerated]
		private bool <HasParameterizedCreator>k__BackingField;
	}
}
