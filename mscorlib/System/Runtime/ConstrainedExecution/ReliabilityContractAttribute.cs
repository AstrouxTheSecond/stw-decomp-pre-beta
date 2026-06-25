using System;
using Cpp2IlInjected;

namespace System.Runtime.ConstrainedExecution
{
	/// <summary>Defines a contract for reliability between the author of some code, and the developers who have a dependency on that code.</summary>
	// Token: 0x020004E1 RID: 1249
	[Token(Token = "0x20004E1")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Interface)]
	public sealed class ReliabilityContractAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.ConstrainedExecution.ReliabilityContractAttribute" /> class with the specified <see cref="T:System.Runtime.ConstrainedExecution.Consistency" /> guarantee and <see cref="T:System.Runtime.ConstrainedExecution.Cer" /> value.</summary>
		/// <param name="consistencyGuarantee">One of the <see cref="T:System.Runtime.ConstrainedExecution.Consistency" /> values.</param>
		/// <param name="cer">One of the <see cref="T:System.Runtime.ConstrainedExecution.Cer" /> values.</param>
		// Token: 0x0600264E RID: 9806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600264E")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer)
		{
		}

		// Token: 0x0400165B RID: 5723
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400165B")]
		private Consistency _consistency;

		// Token: 0x0400165C RID: 5724
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400165C")]
		private Cer _cer;
	}
}
