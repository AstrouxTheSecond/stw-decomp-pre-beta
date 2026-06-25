using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections
{
	// Token: 0x0200055B RID: 1371
	[Token(Token = "0x200055B")]
	[FriendAccessAllowed]
	internal static class HashHelpers
	{
		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005FB")]
		internal static ConditionalWeakTable<object, SerializationInfo> SerializationInfoTable
		{
			[Token(Token = "0x6002854")]
			[Address(RVA = "0x731A70", Offset = "0x730E70", VA = "0x10731A70")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x00015C60 File Offset: 0x00013E60
		[Token(Token = "0x6002855")]
		[Address(RVA = "0x731980", Offset = "0x730D80", VA = "0x10731980")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static bool IsPrime(int candidate)
		{
			return default(bool);
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x00015C78 File Offset: 0x00013E78
		[Token(Token = "0x6002856")]
		[Address(RVA = "0x731830", Offset = "0x730C30", VA = "0x10731830")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int GetPrime(int min)
		{
			return 0;
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x00015C90 File Offset: 0x00013E90
		[Token(Token = "0x6002857")]
		[Address(RVA = "0x7317C0", Offset = "0x730BC0", VA = "0x107317C0")]
		public static int ExpandPrime(int oldSize)
		{
			return 0;
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002858")]
		[Address(RVA = "0x731A20", Offset = "0x730E20", VA = "0x10731A20")]
		static HashHelpers()
		{
		}

		// Token: 0x0400177D RID: 6013
		[Token(Token = "0x400177D")]
		public static readonly int[] primes;

		// Token: 0x0400177E RID: 6014
		[Token(Token = "0x400177E")]
		private static ConditionalWeakTable<object, SerializationInfo> s_SerializationInfoTable;
	}
}
