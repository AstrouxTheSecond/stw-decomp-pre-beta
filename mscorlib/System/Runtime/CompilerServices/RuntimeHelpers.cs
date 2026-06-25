using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Provides a set of static methods and properties that provide support for compilers. This class cannot be inherited.</summary>
	// Token: 0x02000511 RID: 1297
	[Token(Token = "0x2000511")]
	public static class RuntimeHelpers
	{
		// Token: 0x060026CF RID: 9935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026CF")]
		[Address(RVA = "0x69E200", Offset = "0x69D600", VA = "0x1069E200")]
		private static void InitializeArray(Array array, IntPtr fldHandle)
		{
		}

		/// <summary>Provides a fast way to initialize an array from data that is stored in a module.</summary>
		/// <param name="array">The array to be initialized.</param>
		/// <param name="fldHandle">A field handle that specifies the location of the data used to initialize the array.</param>
		// Token: 0x060026D0 RID: 9936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026D0")]
		[Address(RVA = "0x69E190", Offset = "0x69D590", VA = "0x1069E190")]
		public static void InitializeArray(Array array, RuntimeFieldHandle fldHandle)
		{
		}

		/// <summary>Gets the offset, in bytes, to the data in the given string.</summary>
		/// <returns>The byte offset, from the start of the <see cref="T:System.String" /> object to the first character in the string.</returns>
		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060026D1 RID: 9937 RVA: 0x00015330 File Offset: 0x00013530
		[Token(Token = "0x170005B2")]
		public static int OffsetToStringData
		{
			[Token(Token = "0x60026D1")]
			[Address(RVA = "0x69E230", Offset = "0x69D630", VA = "0x1069E230")]
			get
			{
				return 0;
			}
		}

		/// <summary>Serves as a hash function for a particular object, and is suitable for use in algorithms and data structures that use hash codes, such as a hash table.</summary>
		/// <param name="o">An object to retrieve the hash code for.</param>
		/// <returns>A hash code for the object identified by the <paramref name="o" /> parameter.</returns>
		// Token: 0x060026D2 RID: 9938 RVA: 0x00015348 File Offset: 0x00013548
		[Token(Token = "0x60026D2")]
		[Address(RVA = "0x252950", Offset = "0x251D50", VA = "0x10252950")]
		public static int GetHashCode(object o)
		{
			return 0;
		}

		/// <summary>Boxes a value type.</summary>
		/// <param name="obj">The value type to be boxed.</param>
		/// <returns>A boxed copy of <paramref name="obj" /> if it is a value class; otherwise, <paramref name="obj" /> itself.</returns>
		// Token: 0x060026D3 RID: 9939 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026D3")]
		[Address(RVA = "0x69E180", Offset = "0x69D580", VA = "0x1069E180")]
		public static object GetObjectValue(object obj)
		{
			return null;
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x00015360 File Offset: 0x00013560
		[Token(Token = "0x60026D4")]
		[Address(RVA = "0x69E220", Offset = "0x69D620", VA = "0x1069E220")]
		private static bool SufficientExecutionStack()
		{
			return default(bool);
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x00015378 File Offset: 0x00013578
		[Token(Token = "0x60026D5")]
		[Address(RVA = "0x69E220", Offset = "0x69D620", VA = "0x1069E220")]
		public static bool TryEnsureSufficientExecutionStack()
		{
			return default(bool);
		}

		/// <summary>Designates a body of code as a constrained execution region (CER).</summary>
		// Token: 0x060026D6 RID: 9942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026D6")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[MonoTODO]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x28C90", Offset = "0x28090")]
		[Attribute(Name = "MonoTODOAttribute", RVA = "0x28C90", Offset = "0x28090")]
		public static void PrepareConstrainedRegions()
		{
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x00015390 File Offset: 0x00013590
		[Token(Token = "0x60026D7")]
		[Address(RVA = "0x48A1F0", Offset = "0x4895F0", VA = "0x1048A1F0")]
		public static bool IsReferenceOrContainsReferences<T>()
		{
			return default(bool);
		}
	}
}
