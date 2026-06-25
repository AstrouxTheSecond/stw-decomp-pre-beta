using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines additional version information for an assembly manifest.</summary>
	// Token: 0x02000204 RID: 516
	[Token(Token = "0x2000204")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6680", Offset = "0x5A80")]
	public sealed class AssemblyInformationalVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyInformationalVersionAttribute" /> class.</summary>
		/// <param name="informationalVersion">The assembly version information.</param>
		// Token: 0x060012BC RID: 4796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012BC")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyInformationalVersionAttribute(string informationalVersion)
		{
		}

		// Token: 0x040009ED RID: 2541
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009ED")]
		private string m_informationalVersion;
	}
}
