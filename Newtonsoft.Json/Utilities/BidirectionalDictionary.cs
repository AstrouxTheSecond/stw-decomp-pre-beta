using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200003B RID: 59
	[Token(Token = "0x200003B")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class BidirectionalDictionary<TFirst, TSecond>
	{
		// Token: 0x0600012A RID: 298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x86E2C0", Offset = "0x86D6C0", VA = "0x1086E2C0")]
		public BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage)
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x86E010", Offset = "0x86D410", VA = "0x1086E010")]
		public void Set(TFirst first, TSecond second)
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x86E270", Offset = "0x86D670", VA = "0x1086E270")]
		public bool TryGetBySecond(TSecond second, [Attribute(Name = "NotNullWhenAttribute", RVA = "0x1CD10", Offset = "0x1C110")] [Attribute(Name = "NullableAttribute", RVA = "0x1CD10", Offset = "0x1C110")] out TFirst first)
		{
			return default(bool);
		}

		// Token: 0x0400011B RID: 283
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011B")]
		private readonly IDictionary<TFirst, TSecond> _firstToSecond;

		// Token: 0x0400011C RID: 284
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011C")]
		private readonly IDictionary<TSecond, TFirst> _secondToFirst;

		// Token: 0x0400011D RID: 285
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011D")]
		private readonly string _duplicateFirstErrorMessage;

		// Token: 0x0400011E RID: 286
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011E")]
		private readonly string _duplicateSecondErrorMessage;
	}
}
