using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Provides support for creating and scheduling <see cref="T:System.Threading.Tasks.Task`1" /> objects.</summary>
	/// <typeparam name="TResult">The return value of the <see cref="T:System.Threading.Tasks.Task`1" /> objects that the methods of this class create.</typeparam>
	// Token: 0x02000350 RID: 848
	[Token(Token = "0x2000350")]
	public class TaskFactory<TResult>
	{
		/// <summary>Initializes a <see cref="T:System.Threading.Tasks.TaskFactory`1" /> instance with the default configuration.</summary>
		// Token: 0x06001D36 RID: 7478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D36")]
		[Address(RVA = "0xB4A0E0", Offset = "0xB494E0", VA = "0x10B4A0E0")]
		public TaskFactory()
		{
		}

		/// <summary>Initializes a <see cref="T:System.Threading.Tasks.TaskFactory`1" /> instance with the specified configuration.</summary>
		/// <param name="cancellationToken">The default cancellation token that will be assigned to tasks created by this <see cref="T:System.Threading.Tasks.TaskFactory" /> unless another cancellation token is explicitly specified when calling the factory methods.</param>
		/// <param name="creationOptions">The default options to use when creating tasks with this <see cref="T:System.Threading.Tasks.TaskFactory`1" />.</param>
		/// <param name="continuationOptions">The default options to use when creating continuation tasks with this <see cref="T:System.Threading.Tasks.TaskFactory`1" />.</param>
		/// <param name="scheduler">The default scheduler to use to schedule any tasks created with this <see cref="T:System.Threading.Tasks.TaskFactory`1" />. A null value indicates that <see cref="P:System.Threading.Tasks.TaskScheduler.Current" /> should be used.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="creationOptions" /> or <paramref name="continuationOptions" /> specifies an invalid value.</exception>
		// Token: 0x06001D37 RID: 7479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D37")]
		[Address(RVA = "0xB4A110", Offset = "0xB49510", VA = "0x10B4A110")]
		public TaskFactory(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
		{
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D38")]
		[Address(RVA = "0xB45D00", Offset = "0xB45100", VA = "0x10B45D00")]
		private static void FromAsyncCoreLogic(IAsyncResult iar, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, Task<TResult> promise, bool requiresSynchronization)
		{
		}

		/// <summary>Creates a task that represents a pair of begin and end methods that conform to the Asynchronous Programming Model pattern.</summary>
		/// <param name="beginMethod">The delegate that begins the asynchronous operation.</param>
		/// <param name="endMethod">The delegate that ends the asynchronous operation.</param>
		/// <param name="state">An object containing data to be used by the <paramref name="beginMethod" /> delegate.</param>
		/// <returns>The created task that represents the asynchronous operation.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="beginMethod" /> argument is <see langword="null" />.  
		///  -or-  
		///  The <paramref name="endMethod" /> argument is <see langword="null" />.</exception>
		// Token: 0x06001D39 RID: 7481 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D39")]
		[Address(RVA = "0xB4A0B0", Offset = "0xB494B0", VA = "0x10B4A0B0")]
		public Task<TResult> FromAsync(Func<AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endMethod, object state)
		{
			return null;
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D3A")]
		[Address(RVA = "0xB48D70", Offset = "0xB48170", VA = "0x10B48D70")]
		internal static Task<TResult> FromAsyncImpl(Func<AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, object state, TaskCreationOptions creationOptions)
		{
			return null;
		}

		/// <summary>Creates a task that represents a pair of begin and end methods that conform to the Asynchronous Programming Model pattern.</summary>
		/// <param name="beginMethod">The delegate that begins the asynchronous operation.</param>
		/// <param name="endMethod">The delegate that ends the asynchronous operation.</param>
		/// <param name="arg1">The first argument passed to the <paramref name="beginMethod" /> delegate.</param>
		/// <param name="arg2">The second argument passed to the <paramref name="beginMethod" /> delegate.</param>
		/// <param name="arg3">The third argument passed to the <paramref name="beginMethod" /> delegate.</param>
		/// <param name="state">An object containing data to be used by the <paramref name="beginMethod" /> delegate.</param>
		/// <typeparam name="TArg1">The type of the second argument passed to <paramref name="beginMethod" /> delegate.</typeparam>
		/// <typeparam name="TArg2">The type of the third argument passed to <paramref name="beginMethod" /> delegate.</typeparam>
		/// <typeparam name="TArg3">The type of the first argument passed to the <paramref name="beginMethod" /> delegate.</typeparam>
		/// <returns>The created task that represents the asynchronous operation.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="beginMethod" /> argument is <see langword="null" />.  
		///  -or-  
		///  The <paramref name="endMethod" /> argument is <see langword="null" />.</exception>
		// Token: 0x06001D3B RID: 7483 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D3B")]
		[Address(RVA = "0x5AADC0", Offset = "0x5AA1C0", VA = "0x105AADC0")]
		public Task<TResult> FromAsync<TArg1, TArg2, TArg3>(Func<TArg1, TArg2, TArg3, AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endMethod, TArg1 arg1, TArg2 arg2, TArg3 arg3, object state)
		{
			return null;
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D3C")]
		[Address(RVA = "0x5A9EE0", Offset = "0x5A92E0", VA = "0x105A9EE0")]
		internal static Task<TResult> FromAsyncImpl<TArg1, TArg2, TArg3>(Func<TArg1, TArg2, TArg3, AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, TArg1 arg1, TArg2 arg2, TArg3 arg3, object state, TaskCreationOptions creationOptions)
		{
			return null;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D3D")]
		[Address(RVA = "0x5AA9E0", Offset = "0x5A9DE0", VA = "0x105AA9E0")]
		internal static Task<TResult> FromAsyncTrim<TInstance, TArgs>(TInstance thisRef, TArgs args, Func<TInstance, TArgs, AsyncCallback, object, IAsyncResult> beginMethod, Func<TInstance, IAsyncResult, TResult> endMethod) where TInstance : class
		{
			return null;
		}

		// Token: 0x04001064 RID: 4196
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001064")]
		private CancellationToken m_defaultCancellationToken;

		// Token: 0x04001065 RID: 4197
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001065")]
		private TaskScheduler m_defaultScheduler;

		// Token: 0x04001066 RID: 4198
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001066")]
		private TaskCreationOptions m_defaultCreationOptions;

		// Token: 0x04001067 RID: 4199
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001067")]
		private TaskContinuationOptions m_defaultContinuationOptions;

		// Token: 0x02000351 RID: 849
		[Token(Token = "0x2000351")]
		private sealed class FromAsyncTrimPromise<TInstance> : Task<TResult> where TInstance : class
		{
			// Token: 0x06001D3E RID: 7486 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D3E")]
			[Address(RVA = "0xB41BC0", Offset = "0xB40FC0", VA = "0x10B41BC0")]
			internal FromAsyncTrimPromise(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod)
			{
			}

			// Token: 0x06001D3F RID: 7487 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D3F")]
			[Address(RVA = "0xB413A0", Offset = "0xB407A0", VA = "0x10B413A0")]
			internal static void CompleteFromAsyncResult(IAsyncResult asyncResult)
			{
			}

			// Token: 0x06001D40 RID: 7488 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D40")]
			[Address(RVA = "0xB416C0", Offset = "0xB40AC0", VA = "0x10B416C0")]
			internal void Complete(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod, IAsyncResult asyncResult, bool requiresSynchronization)
			{
			}

			// Token: 0x06001D41 RID: 7489 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6001D41")]
			[Address(RVA = "0xB419E0", Offset = "0xB40DE0", VA = "0x10B419E0")]
			static FromAsyncTrimPromise()
			{
			}

			// Token: 0x04001068 RID: 4200
			[Token(Token = "0x4001068")]
			internal static readonly AsyncCallback s_completeFromAsyncResult;

			// Token: 0x04001069 RID: 4201
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001069")]
			private TInstance m_thisRef;

			// Token: 0x0400106A RID: 4202
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400106A")]
			private Func<TInstance, IAsyncResult, TResult> m_endMethod;
		}

		// Token: 0x02000352 RID: 850
		[Token(Token = "0x2000352")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass35_0
		{
			// Token: 0x06001D42 RID: 7490 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D42")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass35_0()
			{
			}

			// Token: 0x06001D43 RID: 7491 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D43")]
			[Address(RVA = "0xB4CA40", Offset = "0xB4BE40", VA = "0x10B4CA40")]
			internal void <FromAsyncImpl>b__0(IAsyncResult iar)
			{
			}

			// Token: 0x0400106B RID: 4203
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400106B")]
			public Func<IAsyncResult, TResult> endFunction;

			// Token: 0x0400106C RID: 4204
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400106C")]
			public Action<IAsyncResult> endAction;

			// Token: 0x0400106D RID: 4205
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400106D")]
			public Task<TResult> promise;
		}

		// Token: 0x02000353 RID: 851
		[Token(Token = "0x2000353")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass35_1
		{
			// Token: 0x06001D44 RID: 7492 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D44")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass35_1()
			{
			}

			// Token: 0x06001D45 RID: 7493 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D45")]
			[Address(RVA = "0xB4CA70", Offset = "0xB4BE70", VA = "0x10B4CA70")]
			internal void <FromAsyncImpl>b__1(IAsyncResult iar)
			{
			}

			// Token: 0x0400106E RID: 4206
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400106E")]
			public AtomicBoolean invoked;

			// Token: 0x0400106F RID: 4207
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400106F")]
			public TaskFactory<TResult>.<>c__DisplayClass35_0 CS$<>8__locals1;
		}

		// Token: 0x02000354 RID: 852
		[Token(Token = "0x2000354")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_0<TArg1, TArg2, TArg3>
		{
			// Token: 0x06001D46 RID: 7494 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D46")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass44_0()
			{
			}

			// Token: 0x06001D47 RID: 7495 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D47")]
			[Address(RVA = "0xB4CA40", Offset = "0xB4BE40", VA = "0x10B4CA40")]
			internal void <FromAsyncImpl>b__0(IAsyncResult iar)
			{
			}

			// Token: 0x04001070 RID: 4208
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001070")]
			public Func<IAsyncResult, TResult> endFunction;

			// Token: 0x04001071 RID: 4209
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001071")]
			public Action<IAsyncResult> endAction;

			// Token: 0x04001072 RID: 4210
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001072")]
			public Task<TResult> promise;
		}

		// Token: 0x02000355 RID: 853
		[Token(Token = "0x2000355")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_1<TArg1, TArg2, TArg3>
		{
			// Token: 0x06001D48 RID: 7496 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D48")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass44_1()
			{
			}

			// Token: 0x06001D49 RID: 7497 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D49")]
			[Address(RVA = "0xB4CA70", Offset = "0xB4BE70", VA = "0x10B4CA70")]
			internal void <FromAsyncImpl>b__1(IAsyncResult iar)
			{
			}

			// Token: 0x04001073 RID: 4211
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001073")]
			public AtomicBoolean invoked;

			// Token: 0x04001074 RID: 4212
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001074")]
			public TaskFactory<TResult>.<>c__DisplayClass44_0<TArg1, TArg2, TArg3> CS$<>8__locals1;
		}
	}
}
