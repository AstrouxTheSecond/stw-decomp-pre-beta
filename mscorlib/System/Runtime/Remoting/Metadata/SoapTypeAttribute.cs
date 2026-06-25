using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Customizes SOAP generation and processing for target types. This class cannot be inherited.</summary>
	// Token: 0x020004AA RID: 1194
	[Token(Token = "0x20004AA")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26880", Offset = "0x25C80")]
	public sealed class SoapTypeAttribute : SoapAttribute
	{
		/// <summary>Creates an instance of <see cref="T:System.Runtime.Remoting.Metadata.SoapTypeAttribute" />.</summary>
		// Token: 0x06002505 RID: 9477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002505")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public SoapTypeAttribute()
		{
		}

		/// <summary>Gets or sets a value indicating whether the target of the current attribute will be serialized as an XML attribute instead of an XML field.</summary>
		/// <returns>The current implementation always returns <see langword="false" />.</returns>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">An attempt was made to set the current property.</exception>
		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x00014E98 File Offset: 0x00013098
		[Token(Token = "0x1700051D")]
		public override bool UseAttribute
		{
			[Token(Token = "0x6002506")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the XML element name.</summary>
		/// <returns>The XML element name.</returns>
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700051E")]
		public string XmlElementName
		{
			[Token(Token = "0x6002507")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the XML namespace that is used during serialization of the target object type.</summary>
		/// <returns>The XML namespace that is used during serialization of the target object type.</returns>
		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700051F")]
		public override string XmlNamespace
		{
			[Token(Token = "0x6002508")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the XML type name for the target object type.</summary>
		/// <returns>The XML type name for the target object type.</returns>
		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000520")]
		public string XmlTypeName
		{
			[Token(Token = "0x6002509")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the XML type namespace for the current object type.</summary>
		/// <returns>The XML type namespace for the current object type.</returns>
		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600250A RID: 9482 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000521")]
		public string XmlTypeNamespace
		{
			[Token(Token = "0x600250A")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x0600250B RID: 9483 RVA: 0x00014EB0 File Offset: 0x000130B0
		[Token(Token = "0x17000522")]
		internal bool IsInteropXmlElement
		{
			[Token(Token = "0x600250B")]
			[Address(RVA = "0x5FDE10", Offset = "0x5FD210", VA = "0x105FDE10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600250C RID: 9484 RVA: 0x00014EC8 File Offset: 0x000130C8
		[Token(Token = "0x17000523")]
		internal bool IsInteropXmlType
		{
			[Token(Token = "0x600250C")]
			[Address(RVA = "0x5FDE20", Offset = "0x5FD220", VA = "0x105FDE20")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600250D")]
		[Address(RVA = "0x5FDC30", Offset = "0x5FD030", VA = "0x105FDC30", Slot = "9")]
		internal override void SetReflectionObject(object reflectionObject)
		{
		}

		// Token: 0x040015B3 RID: 5555
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40015B3")]
		private bool _useAttribute;

		// Token: 0x040015B4 RID: 5556
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40015B4")]
		private string _xmlElementName;

		// Token: 0x040015B5 RID: 5557
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40015B5")]
		private string _xmlNamespace;

		// Token: 0x040015B6 RID: 5558
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40015B6")]
		private string _xmlTypeName;

		// Token: 0x040015B7 RID: 5559
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40015B7")]
		private string _xmlTypeNamespace;

		// Token: 0x040015B8 RID: 5560
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40015B8")]
		private bool _isType;

		// Token: 0x040015B9 RID: 5561
		[FieldOffset(Offset = "0x29")]
		[Token(Token = "0x40015B9")]
		private bool _isElement;
	}
}
