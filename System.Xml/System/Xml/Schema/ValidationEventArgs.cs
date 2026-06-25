using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Returns detailed information related to the <see langword="ValidationEventHandler" />.</summary>
	// Token: 0x020001F9 RID: 505
	[Token(Token = "0x20001F9")]
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x060013F8 RID: 5112 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013F8")]
		[Address(RVA = "0x3A76B0", Offset = "0x3A6AB0", VA = "0x103A76B0")]
		internal ValidationEventArgs(XmlSchemaException ex)
		{
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013F9")]
		[Address(RVA = "0x3A7650", Offset = "0x3A6A50", VA = "0x103A7650")]
		internal ValidationEventArgs(XmlSchemaException ex, XmlSeverityType severity)
		{
		}

		/// <summary>Gets the severity of the validation event.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSeverityType" /> value representing the severity of the validation event.</returns>
		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x00009240 File Offset: 0x00007440
		[Token(Token = "0x17000578")]
		public XmlSeverityType Severity
		{
			[Token(Token = "0x60013FA")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return XmlSeverityType.Error;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaException" /> associated with the validation event.</summary>
		/// <returns>The <see langword="XmlSchemaException" /> associated with the validation event.</returns>
		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000579")]
		public XmlSchemaException Exception
		{
			[Token(Token = "0x60013FB")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000AED RID: 2797
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AED")]
		private XmlSchemaException ex;

		// Token: 0x04000AEE RID: 2798
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AEE")]
		private XmlSeverityType severity;
	}
}
