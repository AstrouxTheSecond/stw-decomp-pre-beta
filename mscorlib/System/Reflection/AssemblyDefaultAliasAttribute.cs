using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines a friendly default alias for an assembly manifest.</summary>
	// Token: 0x02000203 RID: 515
	[Token(Token = "0x2000203")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x66C0", Offset = "0x5AC0")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class AssemblyDefaultAliasAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyDefaultAliasAttribute" /> class.</summary>
		/// <param name="defaultAlias">The assembly default alias information.</param>
		// Token: 0x060012BB RID: 4795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012BB")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyDefaultAliasAttribute(string defaultAlias)
		{
		}

		// Token: 0x040009EC RID: 2540
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009EC")]
		private string m_defaultAlias;
	}
}
