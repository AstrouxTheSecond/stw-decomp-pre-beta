using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000015")]
	[Serializable]
	public class ReadHelperException : Exception
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600006C")]
		[Address(RVA = "0xFECAE0", Offset = "0xFEBEE0", VA = "0x10FECAE0")]
		public ReadHelperException(string message)
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600006D")]
		[Address(RVA = "0xFECB30", Offset = "0xFEBF30", VA = "0x10FECB30")]
		protected ReadHelperException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
