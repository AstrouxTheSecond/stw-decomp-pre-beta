using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>When applied to a type, stores the name of a static method of the type that returns an XML schema and a <see cref="T:System.Xml.XmlQualifiedName" /> (or <see cref="T:System.Xml.Schema.XmlSchemaType" /> for anonymous types) that controls the serialization of the type.</summary>
	// Token: 0x02000135 RID: 309
	[Token(Token = "0x2000135")]
	public sealed class XmlSchemaProviderAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSchemaProviderAttribute" /> class, taking the name of the static method that supplies the type's XML schema.</summary>
		/// <param name="methodName">The name of the static method that must be implemented.</param>
		// Token: 0x06000D5A RID: 3418 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D5A")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public XmlSchemaProviderAttribute(string methodName)
		{
		}

		/// <summary>Gets the name of the static method that supplies the type's XML schema and the name of its XML Schema data type.</summary>
		/// <returns>The name of the method that is invoked by the XML infrastructure to return an XML schema.</returns>
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700039C")]
		public string MethodName
		{
			[Token(Token = "0x6000D5B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value that determines whether the target class is a wildcard, or that the schema for the class has contains only an <see langword="xs:any" /> element.</summary>
		/// <returns>
		///     <see langword="true" />, if the class is a wildcard, or if the schema contains only the <see langword="xs:any" /> element; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x00006DE0 File Offset: 0x00004FE0
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700039D")]
		public bool IsAny
		{
			[Token(Token = "0x6000D5C")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000D5D")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			set
			{
			}
		}

		// Token: 0x04000707 RID: 1799
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000707")]
		private string _methodName;

		// Token: 0x04000708 RID: 1800
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000708")]
		private bool _isAny;
	}
}
