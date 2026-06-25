using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Instructs the debugger to step through the code instead of stepping into the code. This class cannot be inherited.</summary>
	// Token: 0x020005BD RID: 1469
	[Token(Token = "0x20005BD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x358C0", Offset = "0x34CC0")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method)]
	[Serializable]
	public sealed class DebuggerStepThroughAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.DebuggerStepThroughAttribute" /> class.</summary>
		// Token: 0x06002B18 RID: 11032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B18")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public DebuggerStepThroughAttribute()
		{
		}
	}
}
