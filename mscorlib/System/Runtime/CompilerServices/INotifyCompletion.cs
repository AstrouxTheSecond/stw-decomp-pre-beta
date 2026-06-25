using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Represents an operation that schedules continuations when it completes.</summary>
	// Token: 0x020004EF RID: 1263
	[Token(Token = "0x20004EF")]
	public interface INotifyCompletion
	{
		/// <summary>Schedules the continuation action that's invoked when the instance completes.</summary>
		/// <param name="continuation">The action to invoke when the operation completes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuation" /> argument is null (Nothing in Visual Basic).</exception>
		// Token: 0x0600267E RID: 9854
		[Token(Token = "0x600267E")]
		[Address(Slot = "0")]
		void OnCompleted(Action continuation);
	}
}
