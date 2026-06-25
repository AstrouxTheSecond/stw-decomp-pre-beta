using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies the build configuration, such as retail or debug, for an assembly.</summary>
	// Token: 0x02000202 RID: 514
	[Token(Token = "0x2000202")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x66C0", Offset = "0x5AC0")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class AssemblyConfigurationAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyConfigurationAttribute" /> class.</summary>
		/// <param name="configuration">The assembly configuration.</param>
		// Token: 0x060012BA RID: 4794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012BA")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyConfigurationAttribute(string configuration)
		{
		}

		// Token: 0x040009EB RID: 2539
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009EB")]
		private string m_configuration;
	}
}
