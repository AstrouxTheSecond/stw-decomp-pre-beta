using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Indicates whether a method in Visual Basic is marked with the <see langword="Iterator" /> modifier.</summary>
	// Token: 0x020004F1 RID: 1265
	[Token(Token = "0x20004F1")]
	[AttributeUsage(AttributeTargets.Method)]
	[Serializable]
	public sealed class IteratorStateMachineAttribute : StateMachineAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.IteratorStateMachineAttribute" /> class.</summary>
		/// <param name="stateMachineType">The type object for the underlying state machine type that's used to implement a state machine method.</param>
		// Token: 0x06002680 RID: 9856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002680")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public IteratorStateMachineAttribute(Type stateMachineType)
		{
		}
	}
}
