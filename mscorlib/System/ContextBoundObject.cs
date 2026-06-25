using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Defines the base class for all context-bound classes.</summary>
	// Token: 0x020000C6 RID: 198
	[Token(Token = "0x20000C6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class ContextBoundObject : MarshalByRefObject
	{
		/// <summary>Instantiates an instance of the <see cref="T:System.ContextBoundObject" /> class.</summary>
		// Token: 0x060005A4 RID: 1444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A4")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected ContextBoundObject()
		{
		}
	}
}
