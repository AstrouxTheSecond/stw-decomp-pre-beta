using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Notifies one or more waiting threads that an event has occurred. This class cannot be inherited.</summary>
	// Token: 0x02000314 RID: 788
	[Token(Token = "0x2000314")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class ManualResetEvent : EventWaitHandle
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ManualResetEvent" /> class with a Boolean value indicating whether to set the initial state to signaled.</summary>
		/// <param name="initialState">
		///   <see langword="true" /> to set the initial state signaled; <see langword="false" /> to set the initial state to nonsignaled.</param>
		// Token: 0x06001BE6 RID: 7142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BE6")]
		[Address(RVA = "0x8881A0", Offset = "0x8875A0", VA = "0x108881A0")]
		public ManualResetEvent(bool initialState)
		{
		}
	}
}
