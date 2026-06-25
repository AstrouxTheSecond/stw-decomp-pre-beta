using System;
using Cpp2IlInjected;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000021 RID: 33
	[Token(Token = "0x2000021")]
	public static class NativeArrayUnsafeUtility
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x6000028")]
		[Address(RVA = "0xBE1720", Offset = "0xBE0B20", VA = "0x10BE1720")]
		public unsafe static NativeArray<T> ConvertExistingDataToNativeArray<T>(void* dataPointer, int length, Allocator allocator) where T : struct
		{
			return default(NativeArray<T>);
		}
	}
}
