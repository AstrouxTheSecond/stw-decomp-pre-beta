using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Metadata
{
	/// <summary>Customizes SOAP generation and processing for a method. This class cannot be inherited.</summary>
	// Token: 0x020004A8 RID: 1192
	[Token(Token = "0x20004A8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26760", Offset = "0x25B60")]
	public sealed class SoapMethodAttribute : SoapAttribute
	{
		/// <summary>Creates an instance of <see cref="T:System.Runtime.Remoting.Metadata.SoapMethodAttribute" />.</summary>
		// Token: 0x06002500 RID: 9472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002500")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public SoapMethodAttribute()
		{
		}

		/// <summary>Gets or sets a value indicating whether the target of the current attribute will be serialized as an XML attribute instead of an XML field.</summary>
		/// <returns>The current implementation always returns <see langword="false" />.</returns>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">An attempt was made to set the current property.</exception>
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x00014E80 File Offset: 0x00013080
		[Token(Token = "0x1700051B")]
		public override bool UseAttribute
		{
			[Token(Token = "0x6002501")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the XML namespace that is used during serialization of remote method calls of the target method.</summary>
		/// <returns>The XML namespace that is used during serialization of remote method calls of the target method.</returns>
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700051C")]
		public override string XmlNamespace
		{
			[Token(Token = "0x6002502")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002503")]
		[Address(RVA = "0x5FDAC0", Offset = "0x5FCEC0", VA = "0x105FDAC0", Slot = "9")]
		internal override void SetReflectionObject(object reflectionObject)
		{
		}

		// Token: 0x040015AD RID: 5549
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40015AD")]
		private string _responseElement;

		// Token: 0x040015AE RID: 5550
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40015AE")]
		private string _responseNamespace;

		// Token: 0x040015AF RID: 5551
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40015AF")]
		private string _returnElement;

		// Token: 0x040015B0 RID: 5552
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40015B0")]
		private string _soapAction;

		// Token: 0x040015B1 RID: 5553
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40015B1")]
		private bool _useAttribute;

		// Token: 0x040015B2 RID: 5554
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40015B2")]
		private string _namespace;
	}
}
