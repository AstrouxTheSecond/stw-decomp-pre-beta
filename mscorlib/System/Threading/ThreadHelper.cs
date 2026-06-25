using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000321 RID: 801
	[Token(Token = "0x2000321")]
	internal class ThreadHelper
	{
		// Token: 0x06001C22 RID: 7202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C22")]
		[Address(RVA = "0x9D5930", Offset = "0x9D4D30", VA = "0x109D5930")]
		static ThreadHelper()
		{
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C23")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal ThreadHelper(Delegate start)
		{
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C24")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
		internal void SetExecutionContextHelper(ExecutionContext ec)
		{
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C25")]
		[Address(RVA = "0x9D56E0", Offset = "0x9D4AE0", VA = "0x109D56E0")]
		private static void ThreadStart_Context(object state)
		{
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C26")]
		[Address(RVA = "0x9D57A0", Offset = "0x9D4BA0", VA = "0x109D57A0")]
		internal void ThreadStart(object obj)
		{
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C27")]
		[Address(RVA = "0x9D5870", Offset = "0x9D4C70", VA = "0x109D5870")]
		internal void ThreadStart()
		{
		}

		// Token: 0x04000FB0 RID: 4016
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000FB0")]
		private Delegate _start;

		// Token: 0x04000FB1 RID: 4017
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000FB1")]
		private object _startArg;

		// Token: 0x04000FB2 RID: 4018
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FB2")]
		private ExecutionContext _executionContext;

		// Token: 0x04000FB3 RID: 4019
		[Token(Token = "0x4000FB3")]
		internal static ContextCallback _ccb;
	}
}
