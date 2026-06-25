using System;
using Cpp2IlInjected;

namespace System.Xml.Linq
{
	/// <summary>Represents an XML declaration.</summary>
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	public class XDeclaration
	{
		/// <summary>Gets or sets the encoding for this document.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the code page name for this document.</returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700001F")]
		public string Encoding
		{
			[Token(Token = "0x6000079")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the standalone property for this document.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the standalone property for this document.</returns>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000020")]
		public string Standalone
		{
			[Token(Token = "0x600007A")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the version property for this document.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the version property for this document.</returns>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000021")]
		public string Version
		{
			[Token(Token = "0x600007B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003A")]
		private string version;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400003B")]
		private string encoding;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003C")]
		private string standalone;
	}
}
