using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace Microsoft.Win32.SafeHandles
{
	/// <summary>Provides a base class for Win32 safe handle implementations in which the value of either 0 or -1 indicates an invalid handle.</summary>
	// Token: 0x02000073 RID: 115
	[Token(Token = "0x2000073")]
	public abstract class SafeHandleZeroOrMinusOneIsInvalid : SafeHandle
	{
		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid" /> class, specifying whether the handle is to be reliably released.</summary>
		/// <param name="ownsHandle">
		///   <see langword="true" /> to reliably release the handle during the finalization phase; <see langword="false" /> to prevent reliable release (not recommended).</param>
		// Token: 0x060002C6 RID: 710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x8A6870", Offset = "0x8A5C70", VA = "0x108A6870")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		protected SafeHandleZeroOrMinusOneIsInvalid(bool ownsHandle)
		{
		}

		/// <summary>Gets a value that indicates whether the handle is invalid.</summary>
		/// <returns>
		///   <see langword="true" /> if the handle is not valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x000032D0 File Offset: 0x000014D0
		[Token(Token = "0x1700005D")]
		public override bool IsInvalid
		{
			[Token(Token = "0x60002C7")]
			[Address(RVA = "0x8A68B0", Offset = "0x8A5CB0", VA = "0x108A68B0", Slot = "5")]
			get
			{
				return default(bool);
			}
		}
	}
}
