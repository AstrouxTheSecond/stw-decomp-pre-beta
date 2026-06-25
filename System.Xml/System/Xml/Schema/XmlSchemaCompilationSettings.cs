using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Provides schema compilation options for the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> class This class cannot be inherited.</summary>
	// Token: 0x0200021A RID: 538
	[Token(Token = "0x200021A")]
	public sealed class XmlSchemaCompilationSettings
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaCompilationSettings" /> class. </summary>
		// Token: 0x0600155F RID: 5471 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600155F")]
		[Address(RVA = "0x4A43A0", Offset = "0x4A37A0", VA = "0x104A43A0")]
		public XmlSchemaCompilationSettings()
		{
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> should check for Unique Particle Attribution (UPA) violations.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> should check for Unique Particle Attribution (UPA) violations; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x000096F0 File Offset: 0x000078F0
		[Token(Token = "0x170005DF")]
		public bool EnableUpaCheck
		{
			[Token(Token = "0x6001560")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000BC2 RID: 3010
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BC2")]
		private bool enableUpaCheck;
	}
}
