using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Contains methods for performing volatile memory operations.</summary>
	// Token: 0x02000345 RID: 837
	[Token(Token = "0x2000345")]
	public static class Volatile
	{
		/// <summary>Reads the value of the specified field. On systems that require it, inserts a memory barrier that prevents the processor from reordering memory operations as follows: If a read or write appears after this method in the code, the processor cannot move it before this method.</summary>
		/// <param name="location">The field to read.</param>
		/// <returns>The value that was read. This value is the latest written by any processor in the computer, regardless of the number of processors or the state of processor cache.</returns>
		// Token: 0x06001D05 RID: 7429 RVA: 0x00012E40 File Offset: 0x00011040
		[Token(Token = "0x6001D05")]
		[Address(RVA = "0x9E8CC0", Offset = "0x9E80C0", VA = "0x109E8CC0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static bool Read(ref bool location)
		{
			return default(bool);
		}

		/// <summary>Reads the value of the specified field. On systems that require it, inserts a memory barrier that prevents the processor from reordering memory operations as follows: If a read or write appears after this method in the code, the processor cannot move it before this method.</summary>
		/// <param name="location">The field to read.</param>
		/// <returns>The value that was read. This value is the latest written by any processor in the computer, regardless of the number of processors or the state of processor cache.</returns>
		// Token: 0x06001D06 RID: 7430 RVA: 0x00012E58 File Offset: 0x00011058
		[Token(Token = "0x6001D06")]
		[Address(RVA = "0x9E8CE0", Offset = "0x9E80E0", VA = "0x109E8CE0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Read(ref int location)
		{
			return 0;
		}

		/// <summary>Reads the object reference from the specified field. On systems that require it, inserts a memory barrier that prevents the processor from reordering memory operations as follows: If a read or write appears after this method in the code, the processor cannot move it before this method.</summary>
		/// <param name="location">The field to read.</param>
		/// <typeparam name="T">The type of field to read. This must be a reference type, not a value type.</typeparam>
		/// <returns>The reference to <paramref name="T" /> that was read. This reference is the latest written by any processor in the computer, regardless of the number of processors or the state of processor cache.</returns>
		// Token: 0x06001D07 RID: 7431 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D07")]
		[Address(RVA = "0x9E8CE0", Offset = "0x9E80E0", VA = "0x109E8CE0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static T Read<T>(ref T location) where T : class
		{
			return null;
		}

		/// <summary>Writes the specified value to the specified field. On systems that require it, inserts a memory barrier that prevents the processor from reordering memory operations as follows: If a read or write appears before this method in the code, the processor cannot move it after this method.</summary>
		/// <param name="location">The field where the value is written.</param>
		/// <param name="value">The value to write. The value is written immediately so that it is visible to all processors in the computer.</param>
		// Token: 0x06001D08 RID: 7432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D08")]
		[Address(RVA = "0x2798C0", Offset = "0x278CC0", VA = "0x102798C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void Write(ref int location, int value)
		{
		}

		/// <summary>Writes the specified object reference to the specified field. On systems that require it, inserts a memory barrier that prevents the processor from reordering memory operations as follows: If a read or write appears before this method in the code, the processor cannot move it after this method.</summary>
		/// <param name="location">The field where the object reference is written.</param>
		/// <param name="value">The object reference to write. The reference is written immediately so that it is visible to all processors in the computer.</param>
		/// <typeparam name="T">The type of field to write. This must be a reference type, not a value type.</typeparam>
		// Token: 0x06001D09 RID: 7433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D09")]
		[Address(RVA = "0x2798C0", Offset = "0x278CC0", VA = "0x102798C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void Write<T>(ref T location, T value) where T : class
		{
		}
	}
}
