using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Provides default functionality for all SOAP attributes.</summary>
	// Token: 0x020004A6 RID: 1190
	[Token(Token = "0x20004A6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class SoapAttribute : Attribute
	{
		/// <summary>Creates an instance of <see cref="T:System.Runtime.Remoting.Metadata.SoapAttribute" />.</summary>
		// Token: 0x060024F8 RID: 9464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024F8")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public SoapAttribute()
		{
		}

		/// <summary>Gets or sets a value indicating whether the target of the current attribute will be serialized as an XML attribute instead of an XML field.</summary>
		/// <returns>
		///   <see langword="true" /> if the target object of the current attribute must be serialized as an XML attribute; <see langword="false" /> if the target object must be serialized as a subelement.</returns>
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x00014E50 File Offset: 0x00013050
		[Token(Token = "0x17000518")]
		public virtual bool UseAttribute
		{
			[Token(Token = "0x60024F9")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the XML namespace name.</summary>
		/// <returns>The XML namespace name under which the target of the current attribute is serialized.</returns>
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060024FA RID: 9466 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000519")]
		public virtual string XmlNamespace
		{
			[Token(Token = "0x60024FA")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024FB")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0", Slot = "9")]
		internal virtual void SetReflectionObject(object reflectionObject)
		{
		}

		// Token: 0x040015A8 RID: 5544
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015A8")]
		private bool _useAttribute;

		/// <summary>The XML namespace to which the target of the current SOAP attribute is serialized.</summary>
		// Token: 0x040015A9 RID: 5545
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015A9")]
		protected string ProtXmlNamespace;

		/// <summary>A reflection object used by attribute classes derived from the <see cref="T:System.Runtime.Remoting.Metadata.SoapAttribute" /> class to set XML serialization information.</summary>
		// Token: 0x040015AA RID: 5546
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015AA")]
		protected object ReflectInfo;
	}
}
