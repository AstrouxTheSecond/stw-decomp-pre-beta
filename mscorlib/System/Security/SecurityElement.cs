using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System.Security
{
	/// <summary>Represents the XML object model for encoding security objects. This class cannot be inherited.</summary>
	// Token: 0x0200037F RID: 895
	[Token(Token = "0x200037F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class SecurityElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecurityElement" /> class with the specified tag.</summary>
		/// <param name="tag">The tag name of an XML element.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tag" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tag" /> parameter is invalid in XML.</exception>
		// Token: 0x06001E5F RID: 7775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E5F")]
		[Address(RVA = "0xABA020", Offset = "0xAB9420", VA = "0x10ABA020")]
		public SecurityElement(string tag)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecurityElement" /> class with the specified tag and text.</summary>
		/// <param name="tag">The tag name of the XML element.</param>
		/// <param name="text">The text content within the element.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tag" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tag" /> parameter or <paramref name="text" /> parameter is invalid in XML.</exception>
		// Token: 0x06001E60 RID: 7776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E60")]
		[Address(RVA = "0xABA040", Offset = "0xAB9440", VA = "0x10ABA040")]
		public SecurityElement(string tag, string text)
		{
		}

		/// <summary>Gets or sets the attributes of an XML element as name/value pairs.</summary>
		/// <returns>The <see cref="T:System.Collections.Hashtable" /> object for the attribute values of the XML element.</returns>
		/// <exception cref="T:System.InvalidCastException">The name or value of the <see cref="T:System.Collections.Hashtable" /> object is invalid.</exception>
		/// <exception cref="T:System.ArgumentException">The name is not a valid XML attribute name.</exception>
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001E61 RID: 7777 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700041F")]
		public Hashtable Attributes
		{
			[Token(Token = "0x6001E61")]
			[Address(RVA = "0xABA280", Offset = "0xAB9680", VA = "0x10ABA280")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the array of child elements of the XML element.</summary>
		/// <returns>The ordered child elements of the XML element as security elements.</returns>
		/// <exception cref="T:System.ArgumentException">A child of the XML parent node is <see langword="null" />.</exception>
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001E62 RID: 7778 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000420")]
		public ArrayList Children
		{
			[Token(Token = "0x6001E62")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the tag name of an XML element.</summary>
		/// <returns>The tag name of an XML element.</returns>
		/// <exception cref="T:System.ArgumentNullException">The tag is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The tag is not valid in XML.</exception>
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001E63 RID: 7779 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000421")]
		public string Tag
		{
			[Token(Token = "0x6001E63")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the text within an XML element.</summary>
		/// <returns>The value of the text within an XML element.</returns>
		/// <exception cref="T:System.ArgumentException">The text is not valid in XML.</exception>
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001E64 RID: 7780 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001E65 RID: 7781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000422")]
		public string Text
		{
			[Token(Token = "0x6001E64")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001E65")]
			[Address(RVA = "0xABA4C0", Offset = "0xAB98C0", VA = "0x10ABA4C0")]
			set
			{
			}
		}

		/// <summary>Adds a name/value attribute to an XML element.</summary>
		/// <param name="name">The name of the attribute.</param>
		/// <param name="value">The value of the attribute.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter or <paramref name="value" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="name" /> parameter or <paramref name="value" /> parameter is invalid in XML.  
		///  -or-  
		///  An attribute with the name specified by the <paramref name="name" /> parameter already exists.</exception>
		// Token: 0x06001E66 RID: 7782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E66")]
		[Address(RVA = "0xAB8E20", Offset = "0xAB8220", VA = "0x10AB8E20")]
		public void AddAttribute(string name, string value)
		{
		}

		/// <summary>Adds a child element to the XML element.</summary>
		/// <param name="child">The child element to add.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="child" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001E67 RID: 7783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E67")]
		[Address(RVA = "0xAB8F50", Offset = "0xAB8350", VA = "0x10AB8F50")]
		public void AddChild(SecurityElement child)
		{
		}

		/// <summary>Replaces invalid XML characters in a string with their valid XML equivalent.</summary>
		/// <param name="str">The string within which to escape invalid characters.</param>
		/// <returns>The input string with invalid characters replaced.</returns>
		// Token: 0x06001E68 RID: 7784 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E68")]
		[Address(RVA = "0xAB9000", Offset = "0xAB8400", VA = "0x10AB9000")]
		public static string Escape(string str)
		{
			return null;
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E69")]
		[Address(RVA = "0xAB9E00", Offset = "0xAB9200", VA = "0x10AB9E00")]
		private static string Unescape(string str)
		{
			return null;
		}

		/// <summary>Creates a security element from an XML-encoded string.</summary>
		/// <param name="xml">The XML-encoded string from which to create the security element.</param>
		/// <returns>A <see cref="T:System.Security.SecurityElement" /> created from the XML.</returns>
		/// <exception cref="T:System.Security.XmlSyntaxException">
		///   <paramref name="xml" /> contains one or more single quotation mark characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="xml" /> is <see langword="null" />.</exception>
		// Token: 0x06001E6A RID: 7786 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E6A")]
		[Address(RVA = "0xAB9180", Offset = "0xAB8580", VA = "0x10AB9180")]
		public static SecurityElement FromString(string xml)
		{
			return null;
		}

		/// <summary>Determines whether a string is a valid attribute name.</summary>
		/// <param name="name">The attribute name to test for validity.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="name" /> parameter is a valid XML attribute name; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E6B RID: 7787 RVA: 0x000134B8 File Offset: 0x000116B8
		[Token(Token = "0x6001E6B")]
		[Address(RVA = "0xAB94E0", Offset = "0xAB88E0", VA = "0x10AB94E0")]
		public static bool IsValidAttributeName(string name)
		{
			return default(bool);
		}

		/// <summary>Determines whether a string is a valid attribute value.</summary>
		/// <param name="value">The attribute value to test for validity.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter is a valid XML attribute value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E6C RID: 7788 RVA: 0x000134D0 File Offset: 0x000116D0
		[Token(Token = "0x6001E6C")]
		[Address(RVA = "0xAB9550", Offset = "0xAB8950", VA = "0x10AB9550")]
		public static bool IsValidAttributeValue(string value)
		{
			return default(bool);
		}

		/// <summary>Determines whether a string is a valid tag.</summary>
		/// <param name="tag">The tag to test for validity.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="tag" /> parameter is a valid XML tag; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E6D RID: 7789 RVA: 0x000134E8 File Offset: 0x000116E8
		[Token(Token = "0x6001E6D")]
		[Address(RVA = "0xAB95C0", Offset = "0xAB89C0", VA = "0x10AB95C0")]
		public static bool IsValidTag(string tag)
		{
			return default(bool);
		}

		/// <summary>Determines whether a string is valid as text within an XML element.</summary>
		/// <param name="text">The text to test for validity.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="text" /> parameter is a valid XML text element; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E6E RID: 7790 RVA: 0x00013500 File Offset: 0x00011700
		[Token(Token = "0x6001E6E")]
		[Address(RVA = "0xAB9630", Offset = "0xAB8A30", VA = "0x10AB9630")]
		public static bool IsValidText(string text)
		{
			return default(bool);
		}

		/// <summary>Finds a child by its tag name.</summary>
		/// <param name="tag">The tag for which to search in child elements.</param>
		/// <returns>The first child XML element with the specified tag value, or <see langword="null" /> if no child element with <paramref name="tag" /> exists.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tag" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001E6F RID: 7791 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E6F")]
		[Address(RVA = "0xAB96A0", Offset = "0xAB8AA0", VA = "0x10AB96A0")]
		public SecurityElement SearchForChildByTag(string tag)
		{
			return null;
		}

		/// <summary>Produces a string representation of an XML element and its constituent attributes, child elements, and text.</summary>
		/// <returns>The XML element and its contents.</returns>
		// Token: 0x06001E70 RID: 7792 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E70")]
		[Address(RVA = "0xAB9900", Offset = "0xAB8D00", VA = "0x10AB9900", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E71")]
		[Address(RVA = "0xAB9980", Offset = "0xAB8D80", VA = "0x10AB9980")]
		private void ToXml(ref StringBuilder s, int level)
		{
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E72")]
		[Address(RVA = "0xAB9310", Offset = "0xAB8710", VA = "0x10AB9310")]
		internal SecurityElement.SecurityAttribute GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x17000423 RID: 1059
		// (set) Token: 0x06001E73 RID: 7795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000423")]
		internal string m_strText
		{
			[Token(Token = "0x6001E73")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E74")]
		[Address(RVA = "0xAB97A0", Offset = "0xAB8BA0", VA = "0x10AB97A0")]
		internal string SearchForTextOfLocalName(string strLocalName)
		{
			return null;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001E75")]
		[Address(RVA = "0xAB9EE0", Offset = "0xAB92E0", VA = "0x10AB9EE0")]
		static SecurityElement()
		{
		}

		// Token: 0x04001114 RID: 4372
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001114")]
		private string text;

		// Token: 0x04001115 RID: 4373
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001115")]
		private string tag;

		// Token: 0x04001116 RID: 4374
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001116")]
		private ArrayList attributes;

		// Token: 0x04001117 RID: 4375
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001117")]
		private ArrayList children;

		// Token: 0x04001118 RID: 4376
		[Token(Token = "0x4001118")]
		private static readonly char[] invalid_tag_chars;

		// Token: 0x04001119 RID: 4377
		[Token(Token = "0x4001119")]
		private static readonly char[] invalid_text_chars;

		// Token: 0x0400111A RID: 4378
		[Token(Token = "0x400111A")]
		private static readonly char[] invalid_attr_name_chars;

		// Token: 0x0400111B RID: 4379
		[Token(Token = "0x400111B")]
		private static readonly char[] invalid_attr_value_chars;

		// Token: 0x0400111C RID: 4380
		[Token(Token = "0x400111C")]
		private static readonly char[] invalid_chars;

		// Token: 0x02000380 RID: 896
		[Token(Token = "0x2000380")]
		internal class SecurityAttribute
		{
			// Token: 0x06001E76 RID: 7798 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E76")]
			[Address(RVA = "0xAB83F0", Offset = "0xAB77F0", VA = "0x10AB83F0")]
			public SecurityAttribute(string name, string value)
			{
			}

			// Token: 0x17000424 RID: 1060
			// (get) Token: 0x06001E77 RID: 7799 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000424")]
			public string Name
			{
				[Token(Token = "0x6001E77")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000425 RID: 1061
			// (get) Token: 0x06001E78 RID: 7800 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000425")]
			public string Value
			{
				[Token(Token = "0x6001E78")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
			}

			// Token: 0x0400111D RID: 4381
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400111D")]
			private string _name;

			// Token: 0x0400111E RID: 4382
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400111E")]
			private string _value;
		}
	}
}
