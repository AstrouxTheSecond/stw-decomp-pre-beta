using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Determines if and how a member is displayed in the debugger variable windows. This class cannot be inherited.</summary>
	// Token: 0x020005C3 RID: 1475
	[Token(Token = "0x20005C3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x36E90", Offset = "0x36290")]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class DebuggerBrowsableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.DebuggerBrowsableAttribute" /> class.</summary>
		/// <param name="state">One of the <see cref="T:System.Diagnostics.DebuggerBrowsableState" /> values that specifies how to display the member.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="state" /> is not one of the <see cref="T:System.Diagnostics.DebuggerBrowsableState" /> values.</exception>
		// Token: 0x06002B1C RID: 11036 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B1C")]
		[Address(RVA = "0x423210", Offset = "0x422610", VA = "0x10423210")]
		public DebuggerBrowsableAttribute(DebuggerBrowsableState state)
		{
		}

		// Token: 0x0400183A RID: 6202
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400183A")]
		private DebuggerBrowsableState state;
	}
}
