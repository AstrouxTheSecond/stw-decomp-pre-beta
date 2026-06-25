using System;
using Cpp2IlInjected;

namespace UnityEngine.Assertions
{
	// Token: 0x02000227 RID: 551
	[Token(Token = "0x2000227")]
	public class AssertionException : Exception
	{
		// Token: 0x06000955 RID: 2389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000955")]
		[Address(RVA = "0xA8B390", Offset = "0xA8A790", VA = "0x10A8B390")]
		public AssertionException(string message, string userMessage)
		{
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001C8")]
		public override string Message
		{
			[Token(Token = "0x6000956")]
			[Address(RVA = "0xA8B3F0", Offset = "0xA8A7F0", VA = "0x10A8B3F0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000707 RID: 1799
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000707")]
		private string m_UserMessage;
	}
}
