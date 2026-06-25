using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines a copyright custom attribute for an assembly manifest.</summary>
	// Token: 0x020001FC RID: 508
	[Token(Token = "0x20001FC")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6680", Offset = "0x5A80")]
	public sealed class AssemblyCopyrightAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyCopyrightAttribute" /> class.</summary>
		/// <param name="copyright">The copyright information.</param>
		// Token: 0x060012B4 RID: 4788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012B4")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyCopyrightAttribute(string copyright)
		{
		}

		// Token: 0x040009E5 RID: 2533
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009E5")]
		private string m_copyright;
	}
}
