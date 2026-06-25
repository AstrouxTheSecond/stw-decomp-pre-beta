using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000377 RID: 887
	[Token(Token = "0x2000377")]
	internal static class TaskToApm
	{
		// Token: 0x06001E39 RID: 7737 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E39")]
		[Address(RVA = "0x9D5300", Offset = "0x9D4700", VA = "0x109D5300")]
		public static IAsyncResult Begin(Task task, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E3A")]
		[Address(RVA = "0x9D5450", Offset = "0x9D4850", VA = "0x109D5450")]
		public static void End(IAsyncResult asyncResult)
		{
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E3B")]
		[Address(RVA = "0xBE24A0", Offset = "0xBE18A0", VA = "0x10BE24A0")]
		public static TResult End<TResult>(IAsyncResult asyncResult)
		{
			return null;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E3C")]
		[Address(RVA = "0x9D5500", Offset = "0x9D4900", VA = "0x109D5500")]
		private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult)
		{
		}

		// Token: 0x02000378 RID: 888
		[Token(Token = "0x2000378")]
		private sealed class TaskWrapperAsyncResult : IAsyncResult
		{
			// Token: 0x06001E3D RID: 7741 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E3D")]
			[Address(RVA = "0x358650", Offset = "0x357A50", VA = "0x10358650")]
			internal TaskWrapperAsyncResult(Task task, object state, bool completedSynchronously)
			{
			}

			// Token: 0x17000419 RID: 1049
			// (get) Token: 0x06001E3E RID: 7742 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000419")]
			object IAsyncResult.AsyncState
			{
				[Token(Token = "0x6001E3E")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700041A RID: 1050
			// (get) Token: 0x06001E3F RID: 7743 RVA: 0x00013410 File Offset: 0x00011610
			[Token(Token = "0x1700041A")]
			bool IAsyncResult.CompletedSynchronously
			{
				[Token(Token = "0x6001E3F")]
				[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x1700041B RID: 1051
			// (get) Token: 0x06001E40 RID: 7744 RVA: 0x00013428 File Offset: 0x00011628
			[Token(Token = "0x1700041B")]
			bool IAsyncResult.IsCompleted
			{
				[Token(Token = "0x6001E40")]
				[Address(RVA = "0x9D5640", Offset = "0x9D4A40", VA = "0x109D5640", Slot = "4")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x1700041C RID: 1052
			// (get) Token: 0x06001E41 RID: 7745 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700041C")]
			WaitHandle IAsyncResult.AsyncWaitHandle
			{
				[Token(Token = "0x6001E41")]
				[Address(RVA = "0x9D55A0", Offset = "0x9D49A0", VA = "0x109D55A0", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x04001106 RID: 4358
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001106")]
			internal readonly Task Task;

			// Token: 0x04001107 RID: 4359
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001107")]
			private readonly object m_state;

			// Token: 0x04001108 RID: 4360
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001108")]
			private readonly bool m_completedSynchronously;
		}

		// Token: 0x02000379 RID: 889
		[Token(Token = "0x2000379")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			// Token: 0x06001E42 RID: 7746 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E42")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass3_0()
			{
			}

			// Token: 0x06001E43 RID: 7747 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E43")]
			[Address(RVA = "0x9E8BE0", Offset = "0x9E7FE0", VA = "0x109E8BE0")]
			internal void <InvokeCallbackWhenTaskCompletes>b__0()
			{
			}

			// Token: 0x04001109 RID: 4361
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001109")]
			public AsyncCallback callback;

			// Token: 0x0400110A RID: 4362
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400110A")]
			public IAsyncResult asyncResult;
		}
	}
}
