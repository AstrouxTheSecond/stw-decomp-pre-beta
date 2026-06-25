using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Provides data for the event that is raised when a faulted <see cref="T:System.Threading.Tasks.Task" />'s exception goes unobserved.</summary>
	// Token: 0x02000375 RID: 885
	[Token(Token = "0x2000375")]
	public class UnobservedTaskExceptionEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Tasks.UnobservedTaskExceptionEventArgs" /> class with the unobserved exception.</summary>
		/// <param name="exception">The Exception that has gone unobserved.</param>
		// Token: 0x06001E35 RID: 7733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E35")]
		[Address(RVA = "0x9E8C60", Offset = "0x9E8060", VA = "0x109E8C60")]
		public UnobservedTaskExceptionEventArgs(AggregateException exception)
		{
		}

		// Token: 0x04001104 RID: 4356
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001104")]
		private AggregateException m_exception;

		// Token: 0x04001105 RID: 4357
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001105")]
		internal bool m_observed;
	}
}
