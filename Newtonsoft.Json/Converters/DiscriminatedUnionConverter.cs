using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000B8 RID: 184
	[Token(Token = "0x20000B8")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class DiscriminatedUnionConverter : JsonConverter
	{
		// Token: 0x06000453 RID: 1107 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000453")]
		[Address(RVA = "0x2A0380", Offset = "0x29F780", VA = "0x102A0380")]
		private static Type CreateUnionTypeLookup(Type t)
		{
			return null;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000454")]
		[Address(RVA = "0x2A0570", Offset = "0x29F970", VA = "0x102A0570")]
		private static DiscriminatedUnionConverter.Union CreateUnion(Type t)
		{
			return null;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000455")]
		[Address(RVA = "0x2A0B00", Offset = "0x29FF00", VA = "0x102A0B00", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00003558 File Offset: 0x00001758
		[Token(Token = "0x6000456")]
		[Address(RVA = "0x2A0160", Offset = "0x29F560", VA = "0x102A0160", Slot = "5")]
		public override bool CanConvert(Type objectType)
		{
			return default(bool);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000457")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DiscriminatedUnionConverter()
		{
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000458")]
		[Address(RVA = "0x2A0F60", Offset = "0x2A0360", VA = "0x102A0F60")]
		static DiscriminatedUnionConverter()
		{
		}

		// Token: 0x0400028B RID: 651
		[Token(Token = "0x400028B")]
		private static readonly ThreadSafeStore<Type, DiscriminatedUnionConverter.Union> UnionCache;

		// Token: 0x0400028C RID: 652
		[Token(Token = "0x400028C")]
		private static readonly ThreadSafeStore<Type, Type> UnionTypeLookupCache;

		// Token: 0x020000B9 RID: 185
		[Token(Token = "0x20000B9")]
		[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
		internal class Union
		{
			// Token: 0x06000459 RID: 1113 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000459")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public Union(FSharpFunction tagReader, List<DiscriminatedUnionConverter.UnionCase> cases)
			{
			}

			// Token: 0x0400028D RID: 653
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400028D")]
			public readonly FSharpFunction TagReader;

			// Token: 0x0400028E RID: 654
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400028E")]
			public readonly List<DiscriminatedUnionConverter.UnionCase> Cases;
		}

		// Token: 0x020000BA RID: 186
		[Token(Token = "0x20000BA")]
		[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
		internal class UnionCase
		{
			// Token: 0x0600045A RID: 1114 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600045A")]
			[Address(RVA = "0x2AB9B0", Offset = "0x2AADB0", VA = "0x102AB9B0")]
			public UnionCase(int tag, string name, PropertyInfo[] fields, FSharpFunction fieldReader, FSharpFunction constructor)
			{
			}

			// Token: 0x0400028F RID: 655
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400028F")]
			public readonly int Tag;

			// Token: 0x04000290 RID: 656
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000290")]
			public readonly string Name;

			// Token: 0x04000291 RID: 657
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000291")]
			public readonly PropertyInfo[] Fields;

			// Token: 0x04000292 RID: 658
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000292")]
			public readonly FSharpFunction FieldReader;

			// Token: 0x04000293 RID: 659
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000293")]
			public readonly FSharpFunction Constructor;
		}

		// Token: 0x020000BB RID: 187
		[Token(Token = "0x20000BB")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			// Token: 0x0600045B RID: 1115 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600045B")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass8_0()
			{
			}

			// Token: 0x0600045C RID: 1116 RVA: 0x00003570 File Offset: 0x00001770
			[Token(Token = "0x600045C")]
			[Address(RVA = "0x2AB990", Offset = "0x2AAD90", VA = "0x102AB990")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <WriteJson>b__0(DiscriminatedUnionConverter.UnionCase c)
			{
				return default(bool);
			}

			// Token: 0x04000294 RID: 660
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000294")]
			public int tag;
		}
	}
}
