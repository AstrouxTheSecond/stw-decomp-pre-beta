using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000C7 RID: 199
	[Token(Token = "0x20000C7")]
	[RequiredByNativeCode]
	[Serializable]
	public class UnityException : Exception
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057D")]
		[Address(RVA = "0xCAA060", Offset = "0xCA9460", VA = "0x10CAA060")]
		public UnityException()
		{
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057E")]
		[Address(RVA = "0xCAA0C0", Offset = "0xCA94C0", VA = "0x10CAA0C0")]
		public UnityException(string message)
		{
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057F")]
		[Address(RVA = "0xCAA000", Offset = "0xCA9400", VA = "0x10CAA000")]
		protected UnityException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
