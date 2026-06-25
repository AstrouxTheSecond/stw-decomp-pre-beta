using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines a company name custom attribute for an assembly manifest.</summary>
	// Token: 0x020001FF RID: 511
	[Token(Token = "0x20001FF")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x66C0", Offset = "0x5AC0")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class AssemblyCompanyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyCompanyAttribute" /> class.</summary>
		/// <param name="company">The company name information.</param>
		// Token: 0x060012B7 RID: 4791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012B7")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyCompanyAttribute(string company)
		{
		}

		// Token: 0x040009E8 RID: 2536
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009E8")]
		private string m_company;
	}
}
