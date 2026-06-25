using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000092 RID: 146
	[Token(Token = "0x2000092")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	public class JsonArrayContract : JsonContainerContract
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700007A")]
		public Type CollectionItemType
		{
			[Token(Token = "0x60002EE")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Token(Token = "0x1700007B")]
		public bool IsMultidimensionalArray
		{
			[Token(Token = "0x60002EF")]
			[Address(RVA = "0x440300", Offset = "0x43F700", VA = "0x10440300")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00002F10 File Offset: 0x00001110
		[Token(Token = "0x1700007C")]
		internal bool IsArray
		{
			[Token(Token = "0x60002F0")]
			[Address(RVA = "0x2DE110", Offset = "0x2DD510", VA = "0x102DE110")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700007D RID: 125
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007D")]
		private bool CanDeserialize
		{
			[Token(Token = "0x60002F1")]
			[Address(RVA = "0x440310", Offset = "0x43F710", VA = "0x10440310")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700007E RID: 126
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007E")]
		[Attribute(Name = "NullableAttribute", RVA = "0x34E20", Offset = "0x34220")]
		public ObjectConstructor<object> OverrideCreator
		{
			[Token(Token = "0x60002F2")]
			[Address(RVA = "0x440320", Offset = "0x43F720", VA = "0x10440320")]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x34890", Offset = "0x33C90")]
			set
			{
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00002F28 File Offset: 0x00001128
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007F")]
		public bool HasParameterizedCreator
		{
			[Token(Token = "0x60002F3")]
			[Address(RVA = "0x1AAB50", Offset = "0x1A9F50", VA = "0x101AAB50")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60002F4")]
			[Address(RVA = "0x1AB060", Offset = "0x1AA460", VA = "0x101AB060")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00002F40 File Offset: 0x00001140
		[Token(Token = "0x17000080")]
		internal bool HasParameterizedCreatorInternal
		{
			[Token(Token = "0x60002F5")]
			[Address(RVA = "0x440290", Offset = "0x43F690", VA = "0x10440290")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0x43F470", Offset = "0x43E870", VA = "0x1043F470")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public JsonArrayContract(Type underlyingType)
		{
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x43F2C0", Offset = "0x43E6C0", VA = "0x1043F2C0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		private void StoreFSharpListCreatorIfNecessary(Type underlyingType)
		{
		}

		// Token: 0x040001E1 RID: 481
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40001E1")]
		[CompilerGenerated]
		private readonly Type <CollectionItemType>k__BackingField;

		// Token: 0x040001E2 RID: 482
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40001E2")]
		[CompilerGenerated]
		private readonly bool <IsMultidimensionalArray>k__BackingField;

		// Token: 0x040001E3 RID: 483
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40001E3")]
		private readonly Type _genericCollectionDefinitionType;

		// Token: 0x040001E4 RID: 484
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40001E4")]
		[CompilerGenerated]
		private readonly bool <IsArray>k__BackingField;

		// Token: 0x040001E5 RID: 485
		[FieldOffset(Offset = "0x79")]
		[Token(Token = "0x40001E5")]
		[CompilerGenerated]
		private readonly bool <ShouldCreateWrapper>k__BackingField;

		// Token: 0x040001E6 RID: 486
		[FieldOffset(Offset = "0x7A")]
		[Token(Token = "0x40001E6")]
		[CompilerGenerated]
		private bool <CanDeserialize>k__BackingField;

		// Token: 0x040001E7 RID: 487
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40001E7")]
		private readonly ConstructorInfo _parameterizedConstructor;

		// Token: 0x040001E8 RID: 488
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40001E8")]
		[Attribute(Name = "NullableAttribute", RVA = "0x34320", Offset = "0x33720")]
		private ObjectConstructor<object> _parameterizedCreator;

		// Token: 0x040001E9 RID: 489
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40001E9")]
		[Attribute(Name = "NullableAttribute", RVA = "0x34490", Offset = "0x33890")]
		private ObjectConstructor<object> _overrideCreator;

		// Token: 0x040001EA RID: 490
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40001EA")]
		[CompilerGenerated]
		private bool <HasParameterizedCreator>k__BackingField;
	}
}
