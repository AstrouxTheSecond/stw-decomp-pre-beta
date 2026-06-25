using System;
using Cpp2IlInjected;

namespace Microsoft.Win32.SafeHandles
{
	/// <summary>Represents a wrapper class for a wait handle.</summary>
	// Token: 0x02000072 RID: 114
	[Token(Token = "0x2000072")]
	public sealed class SafeWaitHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Win32.SafeHandles.SafeWaitHandle" /> class.</summary>
		/// <param name="existingHandle">An <see cref="T:System.IntPtr" /> object that represents the pre-existing handle to use.</param>
		/// <param name="ownsHandle">
		///   <see langword="true" /> to reliably release the handle during the finalization phase; <see langword="false" /> to prevent reliable release (not recommended).</param>
		// Token: 0x060002C4 RID: 708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x8A6790", Offset = "0x8A5B90", VA = "0x108A6790")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public SafeWaitHandle(IntPtr existingHandle, bool ownsHandle)
		{
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x60002C5")]
		[Address(RVA = "0x8A6A00", Offset = "0x8A5E00", VA = "0x108A6A00", Slot = "7")]
		protected override bool ReleaseHandle()
		{
			return default(bool);
		}
	}
}
