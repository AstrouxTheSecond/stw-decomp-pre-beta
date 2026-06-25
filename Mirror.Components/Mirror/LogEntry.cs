using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	internal struct LogEntry
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public LogEntry(string message, LogType type)
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000001")]
		public string message;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000002")]
		public LogType type;
	}
}
