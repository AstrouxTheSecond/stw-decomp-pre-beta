using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020004E8 RID: 1256
	[Token(Token = "0x20004E8")]
	internal struct AsyncMethodBuilderCore
	{
		// Token: 0x06002669 RID: 9833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002669")]
		[Address(RVA = "0x68CA20", Offset = "0x68BE20", VA = "0x1068CA20")]
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600266A")]
		[Address(RVA = "0x68C660", Offset = "0x68BA60", VA = "0x1068C660")]
		internal Action GetCompletionAction(Task taskForTracing, ref AsyncMethodBuilderCore.MoveNextRunner runnerToInitialize)
		{
			return null;
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600266B")]
		[Address(RVA = "0x68C7C0", Offset = "0x68BBC0", VA = "0x1068C7C0")]
		private Action OutputAsyncCausalityEvents(Task innerTask, Action continuation)
		{
			return null;
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600266C")]
		[Address(RVA = "0x68C900", Offset = "0x68BD00", VA = "0x1068C900")]
		internal void PostBoxInitialization(IAsyncStateMachine stateMachine, AsyncMethodBuilderCore.MoveNextRunner runner, Task builtTask)
		{
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600266D")]
		[Address(RVA = "0x68CAC0", Offset = "0x68BEC0", VA = "0x1068CAC0")]
		internal static void ThrowAsync(Exception exception, SynchronizationContext targetContext)
		{
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600266E")]
		[Address(RVA = "0x68C590", Offset = "0x68B990", VA = "0x1068C590")]
		internal static Action CreateContinuationWrapper(Action continuation, Action invokeAction, [Optional] Task innerTask)
		{
			return null;
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600266F")]
		[Address(RVA = "0x68CD70", Offset = "0x68C170", VA = "0x1068CD70")]
		internal static Task TryGetContinuationTask(Action action)
		{
			return null;
		}

		// Token: 0x04001666 RID: 5734
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001666")]
		internal IAsyncStateMachine m_stateMachine;

		// Token: 0x04001667 RID: 5735
		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001667")]
		internal Action m_defaultContextAction;

		// Token: 0x020004E9 RID: 1257
		[Token(Token = "0x20004E9")]
		internal sealed class MoveNextRunner
		{
			// Token: 0x06002670 RID: 9840 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002670")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			internal MoveNextRunner(ExecutionContext context, IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x06002671 RID: 9841 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002671")]
			[Address(RVA = "0x695AF0", Offset = "0x694EF0", VA = "0x10695AF0")]
			internal void Run()
			{
			}

			// Token: 0x06002672 RID: 9842 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002672")]
			[Address(RVA = "0x695A70", Offset = "0x694E70", VA = "0x10695A70")]
			private static void InvokeMoveNext(object stateMachine)
			{
			}

			// Token: 0x04001668 RID: 5736
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001668")]
			private readonly ExecutionContext m_context;

			// Token: 0x04001669 RID: 5737
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001669")]
			internal IAsyncStateMachine m_stateMachine;

			// Token: 0x0400166A RID: 5738
			[Token(Token = "0x400166A")]
			private static ContextCallback s_invokeMoveNext;
		}

		// Token: 0x020004EA RID: 1258
		[Token(Token = "0x20004EA")]
		private class ContinuationWrapper
		{
			// Token: 0x06002673 RID: 9843 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002673")]
			[Address(RVA = "0x6906C0", Offset = "0x68FAC0", VA = "0x106906C0")]
			internal ContinuationWrapper(Action continuation, Action invokeAction, Task innerTask)
			{
			}

			// Token: 0x06002674 RID: 9844 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002674")]
			[Address(RVA = "0x690690", Offset = "0x68FA90", VA = "0x10690690")]
			internal void Invoke()
			{
			}

			// Token: 0x0400166B RID: 5739
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400166B")]
			internal readonly Action m_continuation;

			// Token: 0x0400166C RID: 5740
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400166C")]
			private readonly Action m_invokeAction;

			// Token: 0x0400166D RID: 5741
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400166D")]
			internal readonly Task m_innerTask;
		}

		// Token: 0x020004EB RID: 1259
		[Token(Token = "0x20004EB")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			// Token: 0x06002675 RID: 9845 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002675")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass4_0()
			{
			}

			// Token: 0x06002676 RID: 9846 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002676")]
			[Address(RVA = "0x6A12E0", Offset = "0x6A06E0", VA = "0x106A12E0")]
			internal void <OutputAsyncCausalityEvents>b__0()
			{
			}

			// Token: 0x0400166E RID: 5742
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400166E")]
			public Task innerTask;

			// Token: 0x0400166F RID: 5743
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400166F")]
			public Action continuation;
		}

		// Token: 0x020004EC RID: 1260
		[Token(Token = "0x20004EC")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06002677 RID: 9847 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6002677")]
			[Address(RVA = "0x6A1330", Offset = "0x6A0730", VA = "0x106A1330")]
			static <>c()
			{
			}

			// Token: 0x06002678 RID: 9848 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002678")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06002679 RID: 9849 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002679")]
			[Address(RVA = "0x6A1220", Offset = "0x6A0620", VA = "0x106A1220")]
			internal void <ThrowAsync>b__6_0(object state)
			{
			}

			// Token: 0x0600267A RID: 9850 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600267A")]
			[Address(RVA = "0x6A1280", Offset = "0x6A0680", VA = "0x106A1280")]
			internal void <ThrowAsync>b__6_1(object state)
			{
			}

			// Token: 0x04001670 RID: 5744
			[Token(Token = "0x4001670")]
			public static readonly AsyncMethodBuilderCore.<>c <>9;

			// Token: 0x04001671 RID: 5745
			[Token(Token = "0x4001671")]
			public static SendOrPostCallback <>9__6_0;

			// Token: 0x04001672 RID: 5746
			[Token(Token = "0x4001672")]
			public static WaitCallback <>9__6_1;
		}
	}
}
