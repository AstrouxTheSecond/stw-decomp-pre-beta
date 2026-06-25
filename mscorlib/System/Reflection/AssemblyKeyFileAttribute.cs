using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies the name of a file containing the key pair used to generate a strong name.</summary>
	// Token: 0x02000206 RID: 518
	[Token(Token = "0x2000206")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6680", Offset = "0x5A80")]
	public sealed class AssemblyKeyFileAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see langword="AssemblyKeyFileAttribute" /> class with the name of the file containing the key pair to generate a strong name for the assembly being attributed.</summary>
		/// <param name="keyFile">The name of the file containing the key pair.</param>
		// Token: 0x060012BE RID: 4798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012BE")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public AssemblyKeyFileAttribute(string keyFile)
		{
		}

		// Token: 0x040009EF RID: 2543
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009EF")]
		private string m_keyFile;
	}
}
