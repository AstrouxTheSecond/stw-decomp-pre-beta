using System;
using Cpp2IlInjected;

namespace Microsoft.Win32.SafeHandles
{
	/// <summary>Represents a wrapper class for a file handle.</summary>
	// Token: 0x0200006F RID: 111
	[Token(Token = "0x200006F")]
	public sealed class SafeFileHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Win32.SafeHandles.SafeFileHandle" /> class.</summary>
		/// <param name="preexistingHandle">An <see cref="T:System.IntPtr" /> object that represents the pre-existing handle to use.</param>
		/// <param name="ownsHandle">
		///   <see langword="true" /> to reliably release the handle during the finalization phase; <see langword="false" /> to prevent reliable release (not recommended).</param>
		// Token: 0x060002BE RID: 702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0x8A6790", Offset = "0x8A5B90", VA = "0x108A6790")]
		public SafeFileHandle(IntPtr preexistingHandle, bool ownsHandle)
		{
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x60002BF")]
		[Address(RVA = "0x8A6720", Offset = "0x8A5B20", VA = "0x108A6720", Slot = "7")]
		protected override bool ReleaseHandle()
		{
			return default(bool);
		}
	}
}
