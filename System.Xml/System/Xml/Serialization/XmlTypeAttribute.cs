using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Controls the XML schema that is generated when the attribute target is serialized by the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</summary>
	// Token: 0x0200014C RID: 332
	[Token(Token = "0x200014C")]
	public class XmlTypeAttribute : Attribute
	{
		/// <summary>Gets or sets a value that indicates whether to include the type in XML schema documents.</summary>
		/// <returns>
		///     <see langword="true" /> to include the type in XML schema documents; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x00006F00 File Offset: 0x00005100
		[Token(Token = "0x170003AF")]
		public bool IncludeInSchema
		{
			[Token(Token = "0x6000E48")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the namespace of the XML type.</summary>
		/// <returns>The namespace of the XML type.</returns>
		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003B0")]
		public string Namespace
		{
			[Token(Token = "0x6000E49")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the name of the XML type.</summary>
		/// <returns>The name of the XML type.</returns>
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003B1")]
		public string TypeName
		{
			[Token(Token = "0x6000E4A")]
			[Address(RVA = "0x392010", Offset = "0x391410", VA = "0x10392010")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E4B")]
		[Address(RVA = "0x391F90", Offset = "0x391390", VA = "0x10391F90")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x0400075D RID: 1885
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400075D")]
		private bool includeInSchema;

		// Token: 0x0400075E RID: 1886
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400075E")]
		private string ns;

		// Token: 0x0400075F RID: 1887
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400075F")]
		private string typeName;
	}
}
