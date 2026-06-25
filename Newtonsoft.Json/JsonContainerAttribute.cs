using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	[Attribute(Name = "NullableAttribute", RVA = "0x10A70", Offset = "0xFE70")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x10A70", Offset = "0xFE70")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
	public abstract class JsonContainerAttribute : Attribute
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000003")]
		public Type ItemConverterType
		{
			[Token(Token = "0x6000013")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000004")]
		[Attribute(Name = "NullableAttribute", RVA = "0x10EC0", Offset = "0x102C0")]
		public object[] ItemConverterParameters
		{
			[Token(Token = "0x6000014")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000005")]
		public Type NamingStrategyType
		{
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000006")]
		[Attribute(Name = "NullableAttribute", RVA = "0x10F40", Offset = "0x10340")]
		public object[] NamingStrategyParameters
		{
			[Token(Token = "0x6000016")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000007")]
		internal NamingStrategy NamingStrategyInstance
		{
			[Token(Token = "0x6000017")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000018")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000029")]
		[CompilerGenerated]
		private Type <ItemConverterType>k__BackingField;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400002A")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x10B90", Offset = "0xFF90")]
		private object[] <ItemConverterParameters>k__BackingField;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002B")]
		[CompilerGenerated]
		private NamingStrategy <NamingStrategyInstance>k__BackingField;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400002C")]
		internal bool? _isReference;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x16")]
		[Token(Token = "0x400002D")]
		internal bool? _itemIsReference;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002E")]
		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400002F")]
		internal TypeNameHandling? _itemTypeNameHandling;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000030")]
		private Type _namingStrategyType;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000031")]
		[Attribute(Name = "NullableAttribute", RVA = "0x10D00", Offset = "0x10100")]
		private object[] _namingStrategyParameters;
	}
}
