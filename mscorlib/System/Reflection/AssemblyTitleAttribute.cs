using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies a description for an assembly.</summary>
	// Token: 0x02000201 RID: 513
	[Token(Token = "0x2000201")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6680", Offset = "0x5A80")]
	public sealed class AssemblyTitleAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyTitleAttribute" /> class.</summary>
		/// <param name="title">The assembly title.</param>
		// Token: 0x060012B9 RID: 4793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012B9")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyTitleAttribute(string title)
		{
		}

		// Token: 0x040009EA RID: 2538
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009EA")]
		private string m_title;
	}
}
