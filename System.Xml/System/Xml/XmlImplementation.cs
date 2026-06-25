using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Defines the context for a set of <see cref="T:System.Xml.XmlDocument" /> objects.</summary>
	// Token: 0x020000B4 RID: 180
	[Token(Token = "0x20000B4")]
	public class XmlImplementation
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlImplementation" /> class.</summary>
		// Token: 0x0600091F RID: 2335 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600091F")]
		[Address(RVA = "0x5B7140", Offset = "0x5B6540", VA = "0x105B7140")]
		public XmlImplementation()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlImplementation" /> class with the <see cref="T:System.Xml.XmlNameTable" /> specified.</summary>
		/// <param name="nt">An <see cref="T:System.Xml.XmlNameTable" /> object.</param>
		// Token: 0x06000920 RID: 2336 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000920")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public XmlImplementation(XmlNameTable nt)
		{
		}

		/// <summary>Creates a new <see cref="T:System.Xml.XmlDocument" />.</summary>
		/// <returns>The new <see langword="XmlDocument" /> object.</returns>
		// Token: 0x06000921 RID: 2337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000921")]
		[Address(RVA = "0x5B70F0", Offset = "0x5B64F0", VA = "0x105B70F0", Slot = "4")]
		public virtual XmlDocument CreateDocument()
		{
			return null;
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000282")]
		internal XmlNameTable NameTable
		{
			[Token(Token = "0x6000922")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000524 RID: 1316
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000524")]
		private XmlNameTable nameTable;
	}
}
