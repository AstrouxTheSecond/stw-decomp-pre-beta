using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines a key/value metadata pair for the decorated assembly.</summary>
	// Token: 0x02000208 RID: 520
	[Token(Token = "0x2000208")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class AssemblyMetadataAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.AssemblyMetadataAttribute" /> class by using the specified metadata key and value.</summary>
		/// <param name="key">The metadata key.</param>
		/// <param name="value">The metadata value.</param>
		// Token: 0x060012C0 RID: 4800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012C0")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public AssemblyMetadataAttribute(string key, string value)
		{
		}

		// Token: 0x040009F1 RID: 2545
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009F1")]
		private string m_key;

		// Token: 0x040009F2 RID: 2546
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009F2")]
		private string m_value;
	}
}
