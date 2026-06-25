using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides an explicit layout that is visible from unmanaged code and that will have the same layout as the Win32 OVERLAPPED structure with additional reserved fields at the end.</summary>
	// Token: 0x0200033D RID: 829
	[Token(Token = "0x200033D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public struct NativeOverlapped
	{
		/// <summary>Specifies a system-dependent status. Reserved for operating system use.</summary>
		// Token: 0x04001002 RID: 4098
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001002")]
		public IntPtr InternalLow;

		/// <summary>Specifies the length of the data transferred. Reserved for operating system use.</summary>
		// Token: 0x04001003 RID: 4099
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001003")]
		public IntPtr InternalHigh;

		/// <summary>Specifies a file position at which to start the transfer.</summary>
		// Token: 0x04001004 RID: 4100
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001004")]
		public int OffsetLow;

		/// <summary>Specifies the high word of the byte offset at which to start the transfer.</summary>
		// Token: 0x04001005 RID: 4101
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001005")]
		public int OffsetHigh;

		/// <summary>Specifies the handle to an event set to the signaled state when the operation is complete. The calling process must set this member either to zero or to a valid event handle before calling any overlapped functions.</summary>
		// Token: 0x04001006 RID: 4102
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001006")]
		public IntPtr EventHandle;
	}
}
