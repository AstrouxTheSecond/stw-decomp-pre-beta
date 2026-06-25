using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Customizes SOAP generation and processing for a field. This class cannot be inherited.</summary>
	// Token: 0x020004A7 RID: 1191
	[Token(Token = "0x20004A7")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26620", Offset = "0x25A20")]
	public sealed class SoapFieldAttribute : SoapAttribute
	{
		/// <summary>Creates an instance of <see cref="T:System.Runtime.Remoting.Metadata.SoapFieldAttribute" /> class.</summary>
		// Token: 0x060024FC RID: 9468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024FC")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public SoapFieldAttribute()
		{
		}

		/// <summary>Gets or sets the XML element name of the field contained in the <see cref="T:System.Runtime.Remoting.Metadata.SoapFieldAttribute" /> attribute.</summary>
		/// <returns>The XML element name of the field contained in this attribute.</returns>
		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700051A")]
		public string XmlElementName
		{
			[Token(Token = "0x60024FD")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a value indicating whether the current attribute contains interop XML element values.</summary>
		/// <returns>
		///   <see langword="true" /> if the current attribute contains interop XML element values; otherwise, <see langword="false" />.</returns>
		// Token: 0x060024FE RID: 9470 RVA: 0x00014E68 File Offset: 0x00013068
		[Token(Token = "0x60024FE")]
		[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
		public bool IsInteropXmlElement()
		{
			return default(bool);
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024FF")]
		[Address(RVA = "0x5FDA30", Offset = "0x5FCE30", VA = "0x105FDA30", Slot = "9")]
		internal override void SetReflectionObject(object reflectionObject)
		{
		}

		// Token: 0x040015AB RID: 5547
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40015AB")]
		private string _elementName;

		// Token: 0x040015AC RID: 5548
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40015AC")]
		private bool _isElement;
	}
}
