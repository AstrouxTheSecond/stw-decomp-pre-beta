using System;
using Cpp2IlInjected;
using Microsoft.Win32.SafeHandles;

namespace System.Runtime.InteropServices
{
	/// <summary>Provides a controlled memory buffer that can be used for reading and writing. Attempts to access memory outside the controlled buffer (underruns and overruns) raise exceptions.</summary>
	// Token: 0x02000534 RID: 1332
	[Token(Token = "0x2000534")]
	public abstract class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid
	{
		/// <summary>Obtains a pointer from a <see cref="T:System.Runtime.InteropServices.SafeBuffer" /> object for a block of memory.</summary>
		/// <param name="pointer">A byte pointer, passed by reference, to receive the pointer from within the <see cref="T:System.Runtime.InteropServices.SafeBuffer" /> object. You must set this pointer to <see langword="null" /> before you call this method.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="Overload:System.Runtime.InteropServices.SafeBuffer.Initialize" /> method has not been called.</exception>
		// Token: 0x0600274A RID: 10058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600274A")]
		[Address(RVA = "0x69FAD0", Offset = "0x69EED0", VA = "0x1069FAD0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x2C940", Offset = "0x2BD40")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2C940", Offset = "0x2BD40")]
		public unsafe void AcquirePointer(ref byte* pointer)
		{
		}

		/// <summary>Releases a pointer that was obtained by the <see cref="M:System.Runtime.InteropServices.SafeBuffer.AcquirePointer(System.Byte*@)" /> method.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="Overload:System.Runtime.InteropServices.SafeBuffer.Initialize" /> method has not been called.</exception>
		// Token: 0x0600274B RID: 10059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600274B")]
		[Address(RVA = "0x69FB50", Offset = "0x69EF50", VA = "0x1069FB50")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public void ReleasePointer()
		{
		}

		// Token: 0x0400173A RID: 5946
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400173A")]
		private bool inited;
	}
}
