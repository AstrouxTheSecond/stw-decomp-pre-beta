using System;
using Cpp2IlInjected;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x02000070 RID: 112
	[Token(Token = "0x2000070")]
	internal sealed class SafeFindHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060002C0 RID: 704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C0")]
		[Address(RVA = "0x8A6830", Offset = "0x8A5C30", VA = "0x108A6830")]
		internal SafeFindHandle(IntPtr preexistingHandle)
		{
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x60002C1")]
		[Address(RVA = "0x8A67D0", Offset = "0x8A5BD0", VA = "0x108A67D0", Slot = "7")]
		protected override bool ReleaseHandle()
		{
			return default(bool);
		}
	}
}
