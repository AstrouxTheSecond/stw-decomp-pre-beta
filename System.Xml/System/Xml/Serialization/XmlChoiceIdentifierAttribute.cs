using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the member can be further detected by using an enumeration.</summary>
	// Token: 0x02000124 RID: 292
	[Token(Token = "0x2000124")]
	public class XmlChoiceIdentifierAttribute : Attribute
	{
		/// <summary>Gets or sets the name of the field that returns the enumeration to use when detecting types.</summary>
		/// <returns>The name of a field that returns an enumeration.</returns>
		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700037F")]
		public string MemberName
		{
			[Token(Token = "0x6000D00")]
			[Address(RVA = "0x513820", Offset = "0x512C20", VA = "0x10513820")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D01")]
		[Address(RVA = "0x5137C0", Offset = "0x512BC0", VA = "0x105137C0")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x040006DC RID: 1756
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006DC")]
		private string memberName;
	}
}
