using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Provides mappings between .NET Framework Web service methods and Web Services Description Language (WSDL) messages that are defined for SOAP Web services. </summary>
	// Token: 0x0200012F RID: 303
	[Token(Token = "0x200012F")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class XmlMembersMapping : XmlMapping
	{
		/// <summary>Gets the number of .NET Framework code entities that belong to a Web service method to which a SOAP message is being mapped. </summary>
		/// <returns>The number of mappings in the collection.</returns>
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00006D50 File Offset: 0x00004F50
		[Token(Token = "0x17000391")]
		public int Count
		{
			[Token(Token = "0x6000D28")]
			[Address(RVA = "0x973AF0", Offset = "0x972EF0", VA = "0x10973AF0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x00006D68 File Offset: 0x00004F68
		[Token(Token = "0x17000392")]
		internal bool HasWrapperElement
		{
			[Token(Token = "0x6000D29")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x040006F1 RID: 1777
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40006F1")]
		private bool _hasWrapperElement;

		// Token: 0x040006F2 RID: 1778
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40006F2")]
		private XmlMemberMapping[] _mapping;
	}
}
