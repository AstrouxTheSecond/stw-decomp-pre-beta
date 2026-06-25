using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x020002F8 RID: 760
	[Token(Token = "0x20002F8")]
	internal class CancellationCallbackInfo
	{
		// Token: 0x06001B49 RID: 6985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B49")]
		[Address(RVA = "0x2AB9B0", Offset = "0x2AADB0", VA = "0x102AB9B0")]
		internal CancellationCallbackInfo(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource)
		{
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B4A")]
		[Address(RVA = "0x881ED0", Offset = "0x8812D0", VA = "0x10881ED0")]
		internal void ExecuteCallback()
		{
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B4B")]
		[Address(RVA = "0x8820A0", Offset = "0x8814A0", VA = "0x108820A0")]
		private static void ExecutionContextCallback(object obj)
		{
		}

		// Token: 0x04000F4B RID: 3915
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F4B")]
		internal readonly Action<object> Callback;

		// Token: 0x04000F4C RID: 3916
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F4C")]
		internal readonly object StateForCallback;

		// Token: 0x04000F4D RID: 3917
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F4D")]
		internal readonly SynchronizationContext TargetSyncContext;

		// Token: 0x04000F4E RID: 3918
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000F4E")]
		internal readonly ExecutionContext TargetExecutionContext;

		// Token: 0x04000F4F RID: 3919
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000F4F")]
		internal readonly CancellationTokenSource CancellationTokenSource;

		// Token: 0x04000F50 RID: 3920
		[Token(Token = "0x4000F50")]
		private static ContextCallback s_executionContextCallback;
	}
}
