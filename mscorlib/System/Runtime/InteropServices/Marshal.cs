using System;
using System.Security;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Provides a collection of methods for allocating unmanaged memory, copying unmanaged memory blocks, and converting managed to unmanaged types, as well as other miscellaneous methods used when interacting with unmanaged code.</summary>
	// Token: 0x02000532 RID: 1330
	[Token(Token = "0x2000532")]
	public static class Marshal
	{
		/// <summary>Allocates a block of memory of specified size from the COM task memory allocator.</summary>
		/// <param name="cb">The size of the block of memory to be allocated.</param>
		/// <returns>An integer representing the address of the block of memory allocated. This memory must be released with <see cref="M:System.Runtime.InteropServices.Marshal.FreeCoTaskMem(System.IntPtr)" />.</returns>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to satisfy the request.</exception>
		// Token: 0x06002727 RID: 10023 RVA: 0x00015558 File Offset: 0x00013758
		[Token(Token = "0x6002727")]
		[Address(RVA = "0x694EE0", Offset = "0x6942E0", VA = "0x10694EE0")]
		public static IntPtr AllocCoTaskMem(int cb)
		{
			return 0;
		}

		/// <summary>Allocates memory from the unmanaged memory of the process by using the pointer to the specified number of bytes.</summary>
		/// <param name="cb">The required number of bytes in memory.</param>
		/// <returns>A pointer to the newly allocated memory. This memory must be released using the <see cref="M:System.Runtime.InteropServices.Marshal.FreeHGlobal(System.IntPtr)" /> method.</returns>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to satisfy the request.</exception>
		// Token: 0x06002728 RID: 10024 RVA: 0x00015570 File Offset: 0x00013770
		[Token(Token = "0x6002728")]
		[Address(RVA = "0x694EF0", Offset = "0x6942F0", VA = "0x10694EF0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public static IntPtr AllocHGlobal(IntPtr cb)
		{
			return 0;
		}

		/// <summary>Allocates memory from the unmanaged memory of the process by using the specified number of bytes.</summary>
		/// <param name="cb">The required number of bytes in memory.</param>
		/// <returns>A pointer to the newly allocated memory. This memory must be released using the <see cref="M:System.Runtime.InteropServices.Marshal.FreeHGlobal(System.IntPtr)" /> method.</returns>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to satisfy the request.</exception>
		// Token: 0x06002729 RID: 10025 RVA: 0x00015588 File Offset: 0x00013788
		[Token(Token = "0x6002729")]
		[Address(RVA = "0x694F00", Offset = "0x694300", VA = "0x10694F00")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public static IntPtr AllocHGlobal(int cb)
		{
			return 0;
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600272A")]
		[Address(RVA = "0x695950", Offset = "0x694D50", VA = "0x10695950")]
		internal static void copy_to_unmanaged(Array source, int startIndex, IntPtr destination, int length)
		{
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600272B")]
		[Address(RVA = "0x695930", Offset = "0x694D30", VA = "0x10695930")]
		internal static void copy_from_unmanaged(IntPtr source, int startIndex, Array destination, int length)
		{
		}

		/// <summary>Copies data from a one-dimensional, managed 8-bit unsigned integer array to an unmanaged memory pointer.</summary>
		/// <param name="source">The one-dimensional array to copy from.</param>
		/// <param name="startIndex">The zero-based index in the source array where copying should start.</param>
		/// <param name="destination">The memory pointer to copy to.</param>
		/// <param name="length">The number of array elements to copy.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> and <paramref name="length" /> are not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="source" />, <paramref name="startIndex" />, <paramref name="destination" />, or <paramref name="length" /> is <see langword="null" />.</exception>
		// Token: 0x0600272C RID: 10028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600272C")]
		[Address(RVA = "0x695020", Offset = "0x694420", VA = "0x10695020")]
		public static void Copy(byte[] source, int startIndex, IntPtr destination, int length)
		{
		}

		/// <summary>Copies data from an unmanaged memory pointer to a managed 8-bit unsigned integer array.</summary>
		/// <param name="source">The memory pointer to copy from.</param>
		/// <param name="destination">The array to copy to.</param>
		/// <param name="startIndex">The zero-based index in the destination array where copying should start.</param>
		/// <param name="length">The number of array elements to copy.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="source" />, <paramref name="destination" />, <paramref name="startIndex" />, or <paramref name="length" /> is <see langword="null" />.</exception>
		// Token: 0x0600272D RID: 10029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600272D")]
		[Address(RVA = "0x6950E0", Offset = "0x6944E0", VA = "0x106950E0")]
		public static void Copy(IntPtr source, byte[] destination, int startIndex, int length)
		{
		}

		/// <summary>Copies data from an unmanaged memory pointer to a managed character array.</summary>
		/// <param name="source">The memory pointer to copy from.</param>
		/// <param name="destination">The array to copy to.</param>
		/// <param name="startIndex">The zero-based index in the destination array where copying should start.</param>
		/// <param name="length">The number of array elements to copy.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="source" />, <paramref name="destination" />, <paramref name="startIndex" />, or <paramref name="length" /> is <see langword="null" />.</exception>
		// Token: 0x0600272E RID: 10030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600272E")]
		[Address(RVA = "0x695080", Offset = "0x694480", VA = "0x10695080")]
		public static void Copy(IntPtr source, char[] destination, int startIndex, int length)
		{
		}

		/// <summary>Frees a <see langword="BSTR" /> using the COM SysFreeString function.</summary>
		/// <param name="ptr">The address of the BSTR to be freed.</param>
		// Token: 0x0600272F RID: 10031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600272F")]
		[Address(RVA = "0x695140", Offset = "0x694540", VA = "0x10695140")]
		public static void FreeBSTR(IntPtr ptr)
		{
		}

		/// <summary>Frees memory previously allocated from the unmanaged memory of the process.</summary>
		/// <param name="hglobal">The handle returned by the original matching call to <see cref="M:System.Runtime.InteropServices.Marshal.AllocHGlobal(System.IntPtr)" />.</param>
		// Token: 0x06002730 RID: 10032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002730")]
		[Address(RVA = "0x695150", Offset = "0x694550", VA = "0x10695150")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void FreeHGlobal(IntPtr hglobal)
		{
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002731")]
		[Address(RVA = "0x694F60", Offset = "0x694360", VA = "0x10694F60")]
		private static void ClearUnicode(IntPtr ptr)
		{
		}

		/// <summary>Frees an unmanaged string pointer that was allocated using the <see cref="M:System.Runtime.InteropServices.Marshal.SecureStringToGlobalAllocUnicode(System.Security.SecureString)" /> method.</summary>
		/// <param name="s">The address of the unmanaged string to free.</param>
		// Token: 0x06002732 RID: 10034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002732")]
		[Address(RVA = "0x6957D0", Offset = "0x694BD0", VA = "0x106957D0")]
		public static void ZeroFreeGlobalAllocUnicode(IntPtr s)
		{
		}

		/// <summary>Converts the specified exception to an HRESULT.</summary>
		/// <param name="e">The exception to convert to an HRESULT.</param>
		/// <returns>The HRESULT mapped to the supplied exception.</returns>
		// Token: 0x06002733 RID: 10035 RVA: 0x000155A0 File Offset: 0x000137A0
		[Token(Token = "0x6002733")]
		[Address(RVA = "0x695170", Offset = "0x694570", VA = "0x10695170")]
		public static int GetHRForException(Exception e)
		{
			return 0;
		}

		/// <summary>Returns the error code returned by the last unmanaged function that was called using platform invoke that has the <see cref="F:System.Runtime.InteropServices.DllImportAttribute.SetLastError" /> flag set.</summary>
		/// <returns>The last error code set by a call to the Win32 SetLastError function.</returns>
		// Token: 0x06002734 RID: 10036 RVA: 0x000155B8 File Offset: 0x000137B8
		[Token(Token = "0x6002734")]
		[Address(RVA = "0x695190", Offset = "0x694590", VA = "0x10695190")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int GetLastWin32Error()
		{
			return 0;
		}

		/// <summary>Copies all characters up to the first null character from an unmanaged ANSI string to a managed <see cref="T:System.String" />, and widens each ANSI character to Unicode.</summary>
		/// <param name="ptr">The address of the first character of the unmanaged string.</param>
		/// <returns>A managed string that holds a copy of the unmanaged ANSI string. If <paramref name="ptr" /> is <see langword="null" />, the method returns a null string.</returns>
		// Token: 0x06002735 RID: 10037 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002735")]
		[Address(RVA = "0x6951A0", Offset = "0x6945A0", VA = "0x106951A0")]
		public static string PtrToStringAnsi(IntPtr ptr)
		{
			return null;
		}

		/// <summary>Allocates a managed <see cref="T:System.String" /> and copies all characters up to the first null character from an unmanaged Unicode string into it.</summary>
		/// <param name="ptr">The address of the first character of the unmanaged string.</param>
		/// <returns>A managed string that holds a copy of the unmanaged string if the value of the <paramref name="ptr" /> parameter is not <see langword="null" />; otherwise, this method returns <see langword="null" />.</returns>
		// Token: 0x06002736 RID: 10038 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002736")]
		[Address(RVA = "0x6951B0", Offset = "0x6945B0", VA = "0x106951B0")]
		public static string PtrToStringUni(IntPtr ptr)
		{
			return null;
		}

		/// <summary>Marshals data from an unmanaged block of memory to a newly allocated managed object of the specified type.</summary>
		/// <param name="ptr">A pointer to an unmanaged block of memory.</param>
		/// <param name="structureType">The type of object to be created. This object must represent a formatted class or a structure.</param>
		/// <returns>A managed object containing the data pointed to by the <paramref name="ptr" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="structureType" /> parameter layout is not sequential or explicit.  
		///  -or-  
		///  The <paramref name="structureType" /> parameter is a generic type definition.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="structureType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.MissingMethodException">The class specified by <paramref name="structureType" /> does not have an accessible default constructor.</exception>
		// Token: 0x06002737 RID: 10039 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002737")]
		[Address(RVA = "0x6951C0", Offset = "0x6945C0", VA = "0x106951C0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object PtrToStructure(IntPtr ptr, Type structureType)
		{
			return null;
		}

		/// <summary>[Supported in the .NET Framework 4.5.1 and later versions]  
		///  Marshals data from an unmanaged block of memory to a newly allocated managed object of the type specified by a generic type parameter.</summary>
		/// <param name="ptr">A pointer to an unmanaged block of memory.</param>
		/// <typeparam name="T">The type of the object to which the data is to be copied. This must be a formatted class or a structure.</typeparam>
		/// <returns>A managed object that contains the data that the <paramref name="ptr" /> parameter points to.</returns>
		/// <exception cref="T:System.ArgumentException">The layout of <typeparamref name="T" /> is not sequential or explicit.</exception>
		/// <exception cref="T:System.MissingMethodException">The class specified by <typeparamref name="T" /> does not have an accessible default constructor.</exception>
		// Token: 0x06002738 RID: 10040 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002738")]
		[Address(RVA = "0xBE1460", Offset = "0xBE0860", VA = "0x10BE1460")]
		public static T PtrToStructure<T>(IntPtr ptr)
		{
			return null;
		}

		/// <summary>Reads a 16-bit signed integer at a given offset from unmanaged memory.</summary>
		/// <param name="ptr">The base address in unmanaged memory from which to read.</param>
		/// <param name="ofs">An additional byte offset, which is added to the <paramref name="ptr" /> parameter before reading.</param>
		/// <returns>The 16-bit signed integer read from unmanaged memory at the given offset.</returns>
		/// <exception cref="T:System.AccessViolationException">Base address (<paramref name="ptr" />) plus offset byte (<paramref name="ofs" />) produces a null or invalid address.</exception>
		// Token: 0x06002739 RID: 10041 RVA: 0x000155D0 File Offset: 0x000137D0
		[Token(Token = "0x6002739")]
		[Address(RVA = "0x6951E0", Offset = "0x6945E0", VA = "0x106951E0")]
		public static short ReadInt16(IntPtr ptr, int ofs)
		{
			return 0;
		}

		/// <summary>Reads a 32-bit signed integer from unmanaged memory.</summary>
		/// <param name="ptr">The address in unmanaged memory from which to read.</param>
		/// <returns>The 32-bit signed integer read from unmanaged memory.</returns>
		/// <exception cref="T:System.AccessViolationException">
		///   <paramref name="ptr" /> is not a recognized format.  
		/// -or-  
		/// <paramref name="ptr" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="ptr" /> is invalid.</exception>
		// Token: 0x0600273A RID: 10042 RVA: 0x000155E8 File Offset: 0x000137E8
		[Token(Token = "0x600273A")]
		[Address(RVA = "0x695220", Offset = "0x694620", VA = "0x10695220")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int ReadInt32(IntPtr ptr)
		{
			return 0;
		}

		/// <summary>Reads a 64-bit signed integer from unmanaged memory.</summary>
		/// <param name="ptr">The address in unmanaged memory from which to read.</param>
		/// <returns>The 64-bit signed integer read from unmanaged memory.</returns>
		/// <exception cref="T:System.AccessViolationException">
		///   <paramref name="ptr" /> is not a recognized format.  
		/// -or-  
		/// <paramref name="ptr" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="ptr" /> is invalid.</exception>
		// Token: 0x0600273B RID: 10043 RVA: 0x00015600 File Offset: 0x00013800
		[Token(Token = "0x600273B")]
		[Address(RVA = "0x695260", Offset = "0x694660", VA = "0x10695260")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static long ReadInt64(IntPtr ptr)
		{
			return 0L;
		}

		/// <summary>Reads a processor native-sized integer from unmanaged memory.</summary>
		/// <param name="ptr">The address in unmanaged memory from which to read.</param>
		/// <returns>The integer read from unmanaged memory. A 32 bit integer is returned on 32 bit machines and a 64 bit integer is returned on 64 bit machines.</returns>
		/// <exception cref="T:System.AccessViolationException">
		///   <paramref name="ptr" /> is not a recognized format.  
		/// -or-  
		/// <paramref name="ptr" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="ptr" /> is invalid.</exception>
		// Token: 0x0600273C RID: 10044 RVA: 0x00015618 File Offset: 0x00013818
		[Token(Token = "0x600273C")]
		[Address(RVA = "0x6952B0", Offset = "0x6946B0", VA = "0x106952B0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static IntPtr ReadIntPtr(IntPtr ptr)
		{
			return 0;
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x00015630 File Offset: 0x00013830
		[Token(Token = "0x600273D")]
		[Address(RVA = "0x6953D0", Offset = "0x6947D0", VA = "0x106953D0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		private static int ReleaseInternal(IntPtr pUnk)
		{
			return 0;
		}

		/// <summary>Decrements the reference count on the specified interface.</summary>
		/// <param name="pUnk">The interface to release.</param>
		/// <returns>The new value of the reference count on the interface specified by the <paramref name="pUnk" /> parameter.</returns>
		// Token: 0x0600273E RID: 10046 RVA: 0x00015648 File Offset: 0x00013848
		[Token(Token = "0x600273E")]
		[Address(RVA = "0x6953E0", Offset = "0x6947E0", VA = "0x106953E0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Release(IntPtr pUnk)
		{
			return 0;
		}

		/// <summary>Copies the contents of a managed <see cref="T:System.Security.SecureString" /> object to a block of memory allocated from the unmanaged COM task allocator.</summary>
		/// <param name="s">The managed object to copy.</param>
		/// <returns>The address, in unmanaged memory, where the <paramref name="s" /> parameter was copied to, or 0 if a null object was supplied.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="s" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The current computer is not running Windows 2000 Service Pack 3 or later.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory available.</exception>
		// Token: 0x0600273F RID: 10047 RVA: 0x00015660 File Offset: 0x00013860
		[Token(Token = "0x600273F")]
		[Address(RVA = "0x695470", Offset = "0x694870", VA = "0x10695470")]
		public static IntPtr SecureStringToCoTaskMemUnicode(SecureString s)
		{
			return 0;
		}

		/// <summary>Copies the contents of a managed <see cref="T:System.Security.SecureString" /> object into unmanaged memory.</summary>
		/// <param name="s">The managed object to copy.</param>
		/// <returns>The address, in unmanaged memory, where <paramref name="s" /> was copied, or 0 if <paramref name="s" /> is a <see cref="T:System.Security.SecureString" /> object whose length is 0.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="s" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The current computer is not running Windows 2000 Service Pack 3 or later.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory available.</exception>
		// Token: 0x06002740 RID: 10048 RVA: 0x00015678 File Offset: 0x00013878
		[Token(Token = "0x6002740")]
		[Address(RVA = "0x6956D0", Offset = "0x694AD0", VA = "0x106956D0")]
		public static IntPtr SecureStringToGlobalAllocUnicode(SecureString s)
		{
			return 0;
		}

		/// <summary>Marshals data from a managed object to an unmanaged block of memory.</summary>
		/// <param name="structure">A managed object that holds the data to be marshaled. This object must be a structure or an instance of a formatted class.</param>
		/// <param name="ptr">A pointer to an unmanaged block of memory, which must be allocated before this method is called.</param>
		/// <param name="fDeleteOld">
		///   <see langword="true" /> to call the <see cref="M:System.Runtime.InteropServices.Marshal.DestroyStructure(System.IntPtr,System.Type)" /> method on the <paramref name="ptr" /> parameter before this method copies the data. The block must contain valid data. Note that passing <see langword="false" /> when the memory block already contains data can lead to a memory leak.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="structure" /> is a reference type that is not a formatted class.  
		/// -or-  
		/// <paramref name="structure" /> is an instance of a generic type (in the .NET Framework 4.5 and earlier versions only).</exception>
		// Token: 0x06002741 RID: 10049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002741")]
		[Address(RVA = "0x695750", Offset = "0x694B50", VA = "0x10695750")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2C620", Offset = "0x2BA20")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x2C620", Offset = "0x2BA20")]
		public static void StructureToPtr(object structure, IntPtr ptr, bool fDeleteOld)
		{
		}

		/// <summary>[Supported in the .NET Framework 4.5.1 and later versions]  
		///  Marshals data from a managed object of a specified type to an unmanaged block of memory.</summary>
		/// <param name="structure">A managed object that holds the data to be marshaled. The object must be a structure or an instance of a formatted class.</param>
		/// <param name="ptr">A pointer to an unmanaged block of memory, which must be allocated before this method is called.</param>
		/// <param name="fDeleteOld">
		///   <see langword="true" /> to call the <see cref="M:System.Runtime.InteropServices.Marshal.DestroyStructure``1(System.IntPtr)" /> method on the <paramref name="ptr" /> parameter before this method copies the data. The block must contain valid data. Note that passing <see langword="false" /> when the memory block already contains data can lead to a memory leak.</param>
		/// <typeparam name="T">The type of the managed object.</typeparam>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="structure" /> is a reference type that is not a formatted class.</exception>
		// Token: 0x06002742 RID: 10050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002742")]
		[Address(RVA = "0x271110", Offset = "0x270510", VA = "0x10271110")]
		public static void StructureToPtr<T>(T structure, IntPtr ptr, bool fDeleteOld)
		{
		}

		/// <summary>Gets the address of the element at the specified index inside the specified array.</summary>
		/// <param name="arr">The array that contains the desired element.</param>
		/// <param name="index">The index in the <paramref name="arr" /> parameter of the desired element.</param>
		/// <returns>The address of <paramref name="index" /> inside <paramref name="arr" />.</returns>
		// Token: 0x06002743 RID: 10051 RVA: 0x00015690 File Offset: 0x00013890
		[Token(Token = "0x6002743")]
		[Address(RVA = "0x695770", Offset = "0x694B70", VA = "0x10695770")]
		public static IntPtr UnsafeAddrOfPinnedArrayElement(Array arr, int index)
		{
			return 0;
		}

		/// <summary>[Supported in the .NET Framework 4.5.1 and later versions]  
		///  Gets the address of the element at the specified index in an array of a specified type.</summary>
		/// <param name="arr">The array that contains the desired element.</param>
		/// <param name="index">The index of the desired element in the <paramref name="arr" /> array.</param>
		/// <typeparam name="T">The type of the array.</typeparam>
		/// <returns>The address of <paramref name="index" /> in <paramref name="arr" />.</returns>
		// Token: 0x06002744 RID: 10052 RVA: 0x000156A8 File Offset: 0x000138A8
		[Token(Token = "0x6002744")]
		[Address(RVA = "0x5A22C0", Offset = "0x5A16C0", VA = "0x105A22C0")]
		public static IntPtr UnsafeAddrOfPinnedArrayElement<T>(T[] arr, int index)
		{
			return 0;
		}

		/// <summary>Writes a 16-bit signed integer value into unmanaged memory at a specified offset.</summary>
		/// <param name="ptr">The base address in unmanaged memory to write to.</param>
		/// <param name="ofs">An additional byte offset, which is added to the <paramref name="ptr" /> parameter before writing.</param>
		/// <param name="val">The value to write.</param>
		/// <exception cref="T:System.AccessViolationException">Base address (<paramref name="ptr" />) plus offset byte (<paramref name="ofs" />) produces a null or invalid address.</exception>
		// Token: 0x06002745 RID: 10053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002745")]
		[Address(RVA = "0x695790", Offset = "0x694B90", VA = "0x10695790")]
		public static void WriteInt16(IntPtr ptr, int ofs, short val)
		{
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x000156C0 File Offset: 0x000138C0
		[Token(Token = "0x6002746")]
		[Address(RVA = "0x695160", Offset = "0x694560", VA = "0x10695160")]
		private static IntPtr GetFunctionPointerForDelegateInternal(Delegate d)
		{
			return 0;
		}

		/// <summary>[Supported in the .NET Framework 4.5.1 and later versions]  
		///  Converts a delegate of a specified type to a function pointer that is callable from unmanaged code.</summary>
		/// <param name="d">The delegate to be passed to unmanaged code.</param>
		/// <typeparam name="TDelegate">The type of delegate to convert.</typeparam>
		/// <returns>A value that can be passed to unmanaged code, which, in turn, can use it to call the underlying managed delegate.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="d" /> parameter is a generic type definition.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="d" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002747 RID: 10055 RVA: 0x000156D8 File Offset: 0x000138D8
		[Token(Token = "0x6002747")]
		[Address(RVA = "0x5A2220", Offset = "0x5A1620", VA = "0x105A2220")]
		public static IntPtr GetFunctionPointerForDelegate<TDelegate>(TDelegate d)
		{
			return 0;
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002748")]
		[Address(RVA = "0x6958E0", Offset = "0x694CE0", VA = "0x106958E0")]
		static Marshal()
		{
		}

		/// <summary>Represents the maximum size of a double byte character set (DBCS) size, in bytes, for the current operating system. This field is read-only.</summary>
		// Token: 0x0400172E RID: 5934
		[Token(Token = "0x400172E")]
		public static readonly int SystemMaxDBCSCharSize;

		/// <summary>Represents the default character size on the system; the default is 2 for Unicode systems and 1 for ANSI systems. This field is read-only.</summary>
		// Token: 0x0400172F RID: 5935
		[Token(Token = "0x400172F")]
		public static readonly int SystemDefaultCharSize;
	}
}
