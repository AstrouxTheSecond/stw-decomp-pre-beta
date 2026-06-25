using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines a trademark custom attribute for an assembly manifest.</summary>
	// Token: 0x020001FD RID: 509
	[Token(Token = "0x20001FD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x66C0", Offset = "0x5AC0")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class AssemblyTrademarkAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyTrademarkAttribute" /> class.</summary>
		/// <param name="trademark">The trademark information.</param>
		// Token: 0x060012B5 RID: 4789 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012B5")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyTrademarkAttribute(string trademark)
		{
		}

		// Token: 0x040009E6 RID: 2534
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009E6")]
		private string m_trademark;
	}
}
