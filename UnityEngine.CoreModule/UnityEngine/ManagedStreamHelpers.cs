using System;
using System.IO;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000BC RID: 188
	[Token(Token = "0x20000BC")]
	internal static class ManagedStreamHelpers
	{
		// Token: 0x06000548 RID: 1352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000548")]
		[Address(RVA = "0xA964E0", Offset = "0xA958E0", VA = "0x10A964E0")]
		internal static void ValidateLoadFromStream(Stream stream)
		{
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000549")]
		[Address(RVA = "0xA96380", Offset = "0xA95780", VA = "0x10A96380")]
		[RequiredByNativeCode]
		internal static void ManagedStreamRead(byte[] buffer, int offset, int count, Stream stream, IntPtr returnValueAddress)
		{
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600054A")]
		[Address(RVA = "0xA96430", Offset = "0xA95830", VA = "0x10A96430")]
		[RequiredByNativeCode]
		internal static void ManagedStreamSeek(long offset, uint origin, Stream stream, IntPtr returnValueAddress)
		{
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600054B")]
		[Address(RVA = "0xA962D0", Offset = "0xA956D0", VA = "0x10A962D0")]
		[RequiredByNativeCode]
		internal static void ManagedStreamLength(Stream stream, IntPtr returnValueAddress)
		{
		}
	}
}
