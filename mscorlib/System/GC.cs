using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Controls the system garbage collector, a service that automatically reclaims unused memory.</summary>
	// Token: 0x020000E5 RID: 229
	[Token(Token = "0x20000E5")]
	public static class GC
	{
		// Token: 0x0600082F RID: 2095 RVA: 0x00007800 File Offset: 0x00005A00
		[Token(Token = "0x600082F")]
		[Address(RVA = "0x3E0B60", Offset = "0x3DFF60", VA = "0x103E0B60")]
		private static int GetCollectionCount(int generation)
		{
			return 0;
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000830")]
		[Address(RVA = "0x3E0C00", Offset = "0x3E0000", VA = "0x103E0C00")]
		private static void RecordPressure(long bytesAllocated)
		{
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000831")]
		[Address(RVA = "0x3E0E00", Offset = "0x3E0200", VA = "0x103E0E00")]
		internal static void register_ephemeron_array(Ephemeron[] array)
		{
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000832")]
		[Address(RVA = "0x3E0DF0", Offset = "0x3E01F0", VA = "0x103E0DF0")]
		private static object get_ephemeron_tombstone()
		{
			return null;
		}

		/// <summary>Informs the runtime of a large allocation of unmanaged memory that should be taken into account when scheduling garbage collection.</summary>
		/// <param name="bytesAllocated">The incremental amount of unmanaged memory that has been allocated.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bytesAllocated" /> is less than or equal to 0.  
		/// -or-  
		/// On a 32-bit computer, <paramref name="bytesAllocated" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000833 RID: 2099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000833")]
		[Address(RVA = "0x3E09F0", Offset = "0x3DFDF0", VA = "0x103E09F0")]
		public static void AddMemoryPressure(long bytesAllocated)
		{
		}

		/// <summary>Informs the runtime that unmanaged memory has been released and no longer needs to be taken into account when scheduling garbage collection.</summary>
		/// <param name="bytesAllocated">The amount of unmanaged memory that has been released.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bytesAllocated" /> is less than or equal to 0.  
		/// -or-  
		/// On a 32-bit computer, <paramref name="bytesAllocated" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000834 RID: 2100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000834")]
		[Address(RVA = "0x3E0C20", Offset = "0x3E0020", VA = "0x103E0C20")]
		public static void RemoveMemoryPressure(long bytesAllocated)
		{
		}

		/// <summary>Returns the number of times garbage collection has occurred for the specified generation of objects.</summary>
		/// <param name="generation">The generation of objects for which the garbage collection count is to be determined.</param>
		/// <returns>The number of times garbage collection has occurred for the specified generation since the process was started.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="generation" /> is less than 0.</exception>
		// Token: 0x06000835 RID: 2101 RVA: 0x00007818 File Offset: 0x00005A18
		[Token(Token = "0x6000835")]
		[Address(RVA = "0x3E0AD0", Offset = "0x3DFED0", VA = "0x103E0AD0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int CollectionCount(int generation)
		{
			return 0;
		}

		/// <summary>References the specified object, which makes it ineligible for garbage collection from the start of the current routine to the point where this method is called.</summary>
		/// <param name="obj">The object to reference.</param>
		// Token: 0x06000836 RID: 2102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000836")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void KeepAlive(object obj)
		{
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000837")]
		[Address(RVA = "0x3E0DB0", Offset = "0x3E01B0", VA = "0x103E0DB0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		private static void _SuppressFinalize(object o)
		{
		}

		/// <summary>Requests that the common language runtime not call the finalizer for the specified object.</summary>
		/// <param name="obj">The object whose finalizer must not be executed.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="obj" /> is <see langword="null" />.</exception>
		// Token: 0x06000838 RID: 2104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000838")]
		[Address(RVA = "0x3E0D20", Offset = "0x3E0120", VA = "0x103E0D20")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void SuppressFinalize(object obj)
		{
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000839")]
		[Address(RVA = "0x3E0DA0", Offset = "0x3E01A0", VA = "0x103E0DA0")]
		private static void _ReRegisterForFinalize(object o)
		{
		}

		/// <summary>Requests that the system call the finalizer for the specified object for which <see cref="M:System.GC.SuppressFinalize(System.Object)" /> has previously been called.</summary>
		/// <param name="obj">The object that a finalizer must be called for.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="obj" /> is <see langword="null" />.</exception>
		// Token: 0x0600083A RID: 2106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083A")]
		[Address(RVA = "0x3E0B80", Offset = "0x3DFF80", VA = "0x103E0B80")]
		public static void ReRegisterForFinalize(object obj)
		{
		}

		/// <summary>Retrieves the number of bytes currently thought to be allocated. A parameter indicates whether this method can wait a short interval before returning, to allow the system to collect garbage and finalize objects.</summary>
		/// <param name="forceFullCollection">
		///   <see langword="true" /> to indicate that this method can wait for garbage collection to occur before returning; otherwise, <see langword="false" />.</param>
		/// <returns>A number that is the best available approximation of the number of bytes currently allocated in managed memory.</returns>
		// Token: 0x0600083B RID: 2107 RVA: 0x00007830 File Offset: 0x00005A30
		[Token(Token = "0x600083B")]
		[Address(RVA = "0x3E0B70", Offset = "0x3DFF70", VA = "0x103E0B70")]
		public static long GetTotalMemory(bool forceFullCollection)
		{
			return 0L;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600083C")]
		[Address(RVA = "0x3E0DC0", Offset = "0x3E01C0", VA = "0x103E0DC0")]
		static GC()
		{
		}

		// Token: 0x0400035A RID: 858
		[Token(Token = "0x400035A")]
		internal static readonly object EPHEMERON_TOMBSTONE;
	}
}
