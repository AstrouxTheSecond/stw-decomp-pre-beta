using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200002F RID: 47
	[Token(Token = "0x200002F")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42D90", Offset = "0x42190")]
	internal class BootConfigData
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000071")]
		[Address(RVA = "0xA8C510", Offset = "0xA8B910", VA = "0x10A8C510")]
		[RequiredByNativeCode]
		private static BootConfigData WrapBootConfigData(IntPtr nativeHandle)
		{
			return null;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000072")]
		[Address(RVA = "0xA8C5C0", Offset = "0xA8B9C0", VA = "0x10A8C5C0")]
		private BootConfigData(IntPtr nativeHandle)
		{
		}

		// Token: 0x0400006A RID: 106
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006A")]
		private IntPtr m_Ptr;
	}
}
