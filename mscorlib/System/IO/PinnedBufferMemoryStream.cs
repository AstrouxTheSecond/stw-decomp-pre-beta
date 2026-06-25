using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x02000285 RID: 645
	[Token(Token = "0x2000285")]
	internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream
	{
		// Token: 0x06001697 RID: 5783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001697")]
		[Address(RVA = "0x7F4AF0", Offset = "0x7F3EF0", VA = "0x107F4AF0")]
		internal PinnedBufferMemoryStream(byte[] array)
		{
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001698")]
		[Address(RVA = "0x609A30", Offset = "0x608E30", VA = "0x10609A30", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001699")]
		[Address(RVA = "0x7F4AC0", Offset = "0x7F3EC0", VA = "0x107F4AC0", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x04000BCA RID: 3018
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000BCA")]
		private byte[] _array;

		// Token: 0x04000BCB RID: 3019
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000BCB")]
		private GCHandle _pinningHandle;
	}
}
