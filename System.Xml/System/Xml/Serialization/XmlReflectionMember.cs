using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Provides mappings between code entities in .NET Framework Web service methods and the content of Web Services Description Language (WSDL) messages that are defined for SOAP Web services. </summary>
	// Token: 0x02000133 RID: 307
	[Token(Token = "0x2000133")]
	public class XmlReflectionMember
	{
		// Token: 0x06000D48 RID: 3400 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D48")]
		[Address(RVA = "0x9796C0", Offset = "0x978AC0", VA = "0x109796C0")]
		internal XmlReflectionMember(string name, Type type, XmlAttributes attributes)
		{
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlReflectionMember" /> represents a Web service method return value, as opposed to an output parameter. </summary>
		/// <returns>
		///     <see langword="true" />, if the member represents a Web service return value; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x00006DB0 File Offset: 0x00004FB0
		[Token(Token = "0x17000393")]
		public bool IsReturnValue
		{
			[Token(Token = "0x6000D49")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the name of the Web service method member for this mapping. </summary>
		/// <returns>The name of the Web service method.</returns>
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000394")]
		public string MemberName
		{
			[Token(Token = "0x6000D4A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the type of the Web service method member code entity that is represented by this mapping. </summary>
		/// <returns>The <see cref="T:System.Type" /> of the Web service method member code entity that is represented by this mapping.</returns>
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000395")]
		public Type MemberType
		{
			[Token(Token = "0x6000D4B")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets an <see cref="T:System.Xml.Serialization.XmlAttributes" /> with the collection of <see cref="T:System.Xml.Serialization.XmlSerializer" />-related attributes that have been applied to the member code entity. </summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributes" /> that represents XML attributes that have been applied to the member code.</returns>
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000396")]
		public XmlAttributes XmlAttributes
		{
			[Token(Token = "0x6000D4C")]
			[Address(RVA = "0x9796F0", Offset = "0x978AF0", VA = "0x109796F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000397")]
		internal Type DeclaringType
		{
			[Token(Token = "0x6000D4D")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D4E")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x040006FE RID: 1790
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006FE")]
		private bool isReturnValue;

		// Token: 0x040006FF RID: 1791
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006FF")]
		private string memberName;

		// Token: 0x04000700 RID: 1792
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000700")]
		private Type memberType;

		// Token: 0x04000701 RID: 1793
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000701")]
		private XmlAttributes xmlAttributes;

		// Token: 0x04000702 RID: 1794
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000702")]
		private Type declaringType;
	}
}
