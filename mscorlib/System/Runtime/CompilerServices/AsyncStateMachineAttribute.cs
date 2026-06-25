using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Indicates whether a method is marked with either the Async or async modifier.</summary>
	// Token: 0x020004ED RID: 1261
	[Token(Token = "0x20004ED")]
	[AttributeUsage(AttributeTargets.Method)]
	[Serializable]
	public sealed class AsyncStateMachineAttribute : StateMachineAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.AsyncStateMachineAttribute" /> class.</summary>
		/// <param name="stateMachineType">The type object for the underlying state machine type that's used to implement a state machine method.</param>
		// Token: 0x0600267B RID: 9851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600267B")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AsyncStateMachineAttribute(Type stateMachineType)
		{
		}
	}
}
