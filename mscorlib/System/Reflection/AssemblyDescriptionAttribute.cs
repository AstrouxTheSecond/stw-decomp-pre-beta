using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Provides a text description for an assembly.</summary>
	// Token: 0x02000200 RID: 512
	[Token(Token = "0x2000200")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x66C0", Offset = "0x5AC0")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class AssemblyDescriptionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyDescriptionAttribute" /> class.</summary>
		/// <param name="description">The assembly description.</param>
		// Token: 0x060012B8 RID: 4792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012B8")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyDescriptionAttribute(string description)
		{
		}

		// Token: 0x040009E9 RID: 2537
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009E9")]
		private string m_description;
	}
}
