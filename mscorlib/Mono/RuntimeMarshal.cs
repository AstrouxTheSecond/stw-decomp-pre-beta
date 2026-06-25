using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	internal static class RuntimeMarshal
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x8A6560", Offset = "0x8A5960", VA = "0x108A6560")]
		internal static string PtrToUtf8String(IntPtr ptr)
		{
			return null;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x8A6530", Offset = "0x8A5930", VA = "0x108A6530")]
		internal static SafeStringMarshal MarshalString(string str)
		{
			return default(SafeStringMarshal);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x8A64A0", Offset = "0x8A58A0", VA = "0x108A64A0")]
		private static int DecodeBlobSize(IntPtr in_ptr, out IntPtr out_ptr)
		{
			return 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x8A63D0", Offset = "0x8A57D0", VA = "0x108A63D0")]
		internal static byte[] DecodeBlobArray(IntPtr ptr)
		{
			return null;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x8A63A0", Offset = "0x8A57A0", VA = "0x108A63A0")]
		internal static int AsciHexDigitValue(int c)
		{
			return 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x8A6510", Offset = "0x8A5910", VA = "0x108A6510")]
		internal static void FreeAssemblyName(ref MonoAssemblyName name, bool freeStruct)
		{
		}
	}
}
