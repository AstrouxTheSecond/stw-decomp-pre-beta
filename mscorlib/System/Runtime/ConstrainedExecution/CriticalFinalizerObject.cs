using System;
using Cpp2IlInjected;

namespace System.Runtime.ConstrainedExecution
{
	/// <summary>Ensures that all finalization code in derived classes is marked as critical.</summary>
	// Token: 0x020004DE RID: 1246
	[Token(Token = "0x20004DE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class CriticalFinalizerObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.ConstrainedExecution.CriticalFinalizerObject" /> class.</summary>
		// Token: 0x0600264C RID: 9804 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600264C")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		protected CriticalFinalizerObject()
		{
		}

		/// <summary>Releases all the resources used by the <see cref="T:System.Runtime.ConstrainedExecution.CriticalFinalizerObject" /> class.</summary>
		// Token: 0x0600264D RID: 9805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600264D")]
		[Address(RVA = "0x690750", Offset = "0x68FB50", VA = "0x10690750", Slot = "1")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		protected override void Finalize()
		{
		}
	}
}
