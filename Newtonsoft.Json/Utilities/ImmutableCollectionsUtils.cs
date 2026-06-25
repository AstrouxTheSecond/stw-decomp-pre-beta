using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000058 RID: 88
	[Token(Token = "0x2000058")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal static class ImmutableCollectionsUtils
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x43E7F0", Offset = "0x43DBF0", VA = "0x1043E7F0")]
		internal static bool TryBuildImmutableForArrayContract(Type underlyingType, Type collectionItemType, [Attribute(Name = "NotNullWhenAttribute", RVA = "0x1CD10", Offset = "0x1C110")] [Attribute(Name = "NullableAttribute", RVA = "0x1CD10", Offset = "0x1C110")] out Type createdType, [Attribute(Name = "NullableAttribute", RVA = "0x24400", Offset = "0x23800")] [Attribute(Name = "NotNullWhenAttribute", RVA = "0x24400", Offset = "0x23800")] out ObjectConstructor<object> parameterizedCreator)
		{
			return default(bool);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x43EB90", Offset = "0x43DF90", VA = "0x1043EB90")]
		internal static bool TryBuildImmutableForDictionaryContract(Type underlyingType, Type keyItemType, Type valueItemType, [Attribute(Name = "NullableAttribute", RVA = "0x20A30", Offset = "0x1FE30")] [Attribute(Name = "NotNullWhenAttribute", RVA = "0x20A30", Offset = "0x1FE30")] out Type createdType, [Attribute(Name = "NotNullWhenAttribute", RVA = "0x24530", Offset = "0x23930")] [Attribute(Name = "NullableAttribute", RVA = "0x24530", Offset = "0x23930")] out ObjectConstructor<object> parameterizedCreator)
		{
			return default(bool);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x43EFA0", Offset = "0x43E3A0", VA = "0x1043EFA0")]
		static ImmutableCollectionsUtils()
		{
		}

		// Token: 0x04000185 RID: 389
		[Token(Token = "0x4000185")]
		private static readonly IList<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo> ArrayContractImmutableCollectionDefinitions;

		// Token: 0x04000186 RID: 390
		[Token(Token = "0x4000186")]
		private static readonly IList<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo> DictionaryContractImmutableCollectionDefinitions;

		// Token: 0x02000059 RID: 89
		[Token(Token = "0x2000059")]
		[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
		internal class ImmutableCollectionTypeInfo
		{
			// Token: 0x060001CC RID: 460 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001CC")]
			[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
			public ImmutableCollectionTypeInfo(string contractTypeName, string createdTypeName, string builderTypeName)
			{
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x060001CD RID: 461 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060001CE RID: 462 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000066")]
			public string ContractTypeName
			{
				[Token(Token = "0x60001CD")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x60001CE")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				[CompilerGenerated]
				set
				{
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x060001CF RID: 463 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060001D0 RID: 464 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000067")]
			public string CreatedTypeName
			{
				[Token(Token = "0x60001CF")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x60001D0")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				[CompilerGenerated]
				set
				{
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x060001D1 RID: 465 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060001D2 RID: 466 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000068")]
			public string BuilderTypeName
			{
				[Token(Token = "0x60001D1")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x60001D2")]
				[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
				[CompilerGenerated]
				set
				{
				}
			}

			// Token: 0x04000187 RID: 391
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000187")]
			[CompilerGenerated]
			private string <ContractTypeName>k__BackingField;

			// Token: 0x04000188 RID: 392
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000188")]
			[CompilerGenerated]
			private string <CreatedTypeName>k__BackingField;

			// Token: 0x04000189 RID: 393
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000189")]
			[CompilerGenerated]
			private string <BuilderTypeName>k__BackingField;
		}

		// Token: 0x0200005A RID: 90
		[Token(Token = "0x200005A")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60001D3")]
			[Address(RVA = "0x10052A0", Offset = "0x10046A0", VA = "0x110052A0")]
			static <>c()
			{
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001D4")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x00002760 File Offset: 0x00000960
			[Token(Token = "0x60001D5")]
			[Address(RVA = "0x1004AF0", Offset = "0x1003EF0", VA = "0x11004AF0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <TryBuildImmutableForArrayContract>b__24_1(MethodInfo m)
			{
				return default(bool);
			}

			// Token: 0x060001D6 RID: 470 RVA: 0x00002778 File Offset: 0x00000978
			[Token(Token = "0x60001D6")]
			[Address(RVA = "0x1004B70", Offset = "0x1003F70", VA = "0x11004B70")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <TryBuildImmutableForDictionaryContract>b__25_1(MethodInfo m)
			{
				return default(bool);
			}

			// Token: 0x0400018A RID: 394
			[Token(Token = "0x400018A")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static readonly ImmutableCollectionsUtils.<>c <>9;

			// Token: 0x0400018B RID: 395
			[Token(Token = "0x400018B")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<MethodInfo, bool> <>9__24_1;

			// Token: 0x0400018C RID: 396
			[Token(Token = "0x400018C")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<MethodInfo, bool> <>9__25_1;
		}

		// Token: 0x0200005B RID: 91
		[Token(Token = "0x200005B")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass24_0
		{
			// Token: 0x060001D7 RID: 471 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001D7")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass24_0()
			{
			}

			// Token: 0x060001D8 RID: 472 RVA: 0x00002790 File Offset: 0x00000990
			[Token(Token = "0x60001D8")]
			[Address(RVA = "0x1004E80", Offset = "0x1004280", VA = "0x11004E80")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <TryBuildImmutableForArrayContract>b__0(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo d)
			{
				return default(bool);
			}

			// Token: 0x0400018D RID: 397
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400018D")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public string name;
		}

		// Token: 0x0200005C RID: 92
		[Token(Token = "0x200005C")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass25_0
		{
			// Token: 0x060001D9 RID: 473 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001D9")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass25_0()
			{
			}

			// Token: 0x060001DA RID: 474 RVA: 0x000027A8 File Offset: 0x000009A8
			[Token(Token = "0x60001DA")]
			[Address(RVA = "0x1004E80", Offset = "0x1004280", VA = "0x11004E80")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <TryBuildImmutableForDictionaryContract>b__0(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo d)
			{
				return default(bool);
			}

			// Token: 0x0400018E RID: 398
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400018E")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public string name;
		}
	}
}
