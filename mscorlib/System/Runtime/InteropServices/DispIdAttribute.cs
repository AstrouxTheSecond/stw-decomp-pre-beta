using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Specifies the COM dispatch identifier (DISPID) of a method, field, or property.</summary>
	// Token: 0x02000514 RID: 1300
	[Token(Token = "0x2000514")]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x28E10", Offset = "0x28210")]
	public sealed class DispIdAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see langword="DispIdAttribute" /> class with the specified DISPID.</summary>
		/// <param name="dispId">The DISPID for the member.</param>
		// Token: 0x060026DE RID: 9950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026DE")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DispIdAttribute(int dispId)
		{
		}

		// Token: 0x0400169C RID: 5788
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400169C")]
		internal int _val;
	}
}
