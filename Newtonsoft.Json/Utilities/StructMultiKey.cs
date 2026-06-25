using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000076 RID: 118
	[Token(Token = "0x2000076")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x1CE30", Offset = "0x1C230")]
	[Attribute(Name = "NullableAttribute", RVA = "0x1CE30", Offset = "0x1C230")]
	internal readonly struct StructMultiKey<T1, T2> : IEquatable<StructMultiKey<T1, T2>>
	{
		// Token: 0x06000267 RID: 615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000267")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public StructMultiKey(T1 v1, T2 v2)
		{
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x6000268")]
		[Address(RVA = "0xE74CE0", Offset = "0xE740E0", VA = "0x10E74CE0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00002B20 File Offset: 0x00000D20
		[Token(Token = "0x6000269")]
		[Address(RVA = "0xE74BF0", Offset = "0xE73FF0", VA = "0x10E74BF0", Slot = "0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00002B38 File Offset: 0x00000D38
		[Token(Token = "0x600026A")]
		[Address(RVA = "0x54B9B0", Offset = "0x54ADB0", VA = "0x1054B9B0", Slot = "4")]
		public bool Equals([Attribute(Name = "NullableAttribute", RVA = "0x29430", Offset = "0x28830")] StructMultiKey<T1, T2> other)
		{
			return default(bool);
		}

		// Token: 0x040001AF RID: 431
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001AF")]
		public readonly T1 Value1;

		// Token: 0x040001B0 RID: 432
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B0")]
		public readonly T2 Value2;
	}
}
