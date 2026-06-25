using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000330 RID: 816
	[Token(Token = "0x2000330")]
	internal sealed class QueueUserWorkItemCallback : IThreadPoolWorkItem
	{
		// Token: 0x06001C8B RID: 7307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C8B")]
		[Address(RVA = "0x889240", Offset = "0x888640", VA = "0x10889240")]
		static QueueUserWorkItemCallback()
		{
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C8C")]
		[Address(RVA = "0x889290", Offset = "0x888690", VA = "0x10889290")]
		internal QueueUserWorkItemCallback(WaitCallback waitCallback, object stateObj, bool compressStack, ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C8D")]
		[Address(RVA = "0x8890F0", Offset = "0x8884F0", VA = "0x108890F0", Slot = "4")]
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C8E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C8F")]
		[Address(RVA = "0x8891E0", Offset = "0x8885E0", VA = "0x108891E0")]
		private static void WaitCallback_Context(object state)
		{
		}

		// Token: 0x04000FDF RID: 4063
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000FDF")]
		private WaitCallback callback;

		// Token: 0x04000FE0 RID: 4064
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000FE0")]
		private ExecutionContext context;

		// Token: 0x04000FE1 RID: 4065
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FE1")]
		private object state;

		// Token: 0x04000FE2 RID: 4066
		[Token(Token = "0x4000FE2")]
		internal static ContextCallback ccb;
	}
}
