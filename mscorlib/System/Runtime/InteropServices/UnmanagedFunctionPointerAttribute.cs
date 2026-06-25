using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Controls the marshaling behavior of a delegate signature passed as an unmanaged function pointer to or from unmanaged code. This class cannot be inherited.</summary>
	// Token: 0x02000513 RID: 1299
	[Token(Token = "0x2000513")]
	[AttributeUsage(AttributeTargets.Delegate)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x28D90", Offset = "0x28190")]
	public sealed class UnmanagedFunctionPointerAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.UnmanagedFunctionPointerAttribute" /> class with the specified calling convention.</summary>
		/// <param name="callingConvention">The specified calling convention.</param>
		// Token: 0x060026DD RID: 9949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026DD")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public UnmanagedFunctionPointerAttribute(CallingConvention callingConvention)
		{
		}

		// Token: 0x04001697 RID: 5783
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001697")]
		private CallingConvention m_callingConvention;

		/// <summary>Indicates how to marshal string parameters to the method, and controls name mangling.</summary>
		// Token: 0x04001698 RID: 5784
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001698")]
		public CharSet CharSet;

		/// <summary>Enables or disables best-fit mapping behavior when converting Unicode characters to ANSI characters.</summary>
		// Token: 0x04001699 RID: 5785
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001699")]
		public bool BestFitMapping;

		/// <summary>Enables or disables the throwing of an exception on an unmappable Unicode character that is converted to an ANSI "?" character.</summary>
		// Token: 0x0400169A RID: 5786
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x400169A")]
		public bool ThrowOnUnmappableChar;

		/// <summary>Indicates whether the callee calls the <see langword="SetLastError" /> Win32 API function before returning from the attributed method.</summary>
		// Token: 0x0400169B RID: 5787
		[FieldOffset(Offset = "0x12")]
		[Token(Token = "0x400169B")]
		public bool SetLastError;
	}
}
