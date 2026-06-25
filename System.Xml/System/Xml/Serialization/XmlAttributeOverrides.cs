using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Allows you to override property, field, and class attributes when you use the <see cref="T:System.Xml.Serialization.XmlSerializer" /> to serialize or deserialize an object.</summary>
	// Token: 0x02000122 RID: 290
	[Token(Token = "0x2000122")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class XmlAttributeOverrides
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> class. </summary>
		// Token: 0x06000CE9 RID: 3305 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CE9")]
		[Address(RVA = "0x512690", Offset = "0x511A90", VA = "0x10512690")]
		public XmlAttributeOverrides()
		{
		}

		/// <summary>Gets the object associated with the specified, base-class, type.</summary>
		/// <param name="type">The base class <see cref="T:System.Type" /> that is associated with the collection of attributes you want to retrieve. </param>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributes" /> that represents the collection of overriding attributes.</returns>
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700036E")]
		public XmlAttributes Item
		{
			[Token(Token = "0x6000CEA")]
			[Address(RVA = "0x5126E0", Offset = "0x511AE0", VA = "0x105126E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the object associated with the specified (base-class) type. The member parameter specifies the base-class member that is overridden.</summary>
		/// <param name="type">The base class <see cref="T:System.Type" /> that is associated with the collection of attributes you want. </param>
		/// <param name="member">The name of the overridden member that specifies the <see cref="T:System.Xml.Serialization.XmlAttributes" /> to return. </param>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributes" /> that represents the collection of overriding attributes.</returns>
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700036F")]
		public XmlAttributes Item
		{
			[Token(Token = "0x6000CEB")]
			[Address(RVA = "0x5127D0", Offset = "0x511BD0", VA = "0x105127D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CEC")]
		[Address(RVA = "0x512640", Offset = "0x511A40", VA = "0x10512640")]
		private TypeMember GetKey(Type type, string member)
		{
			return null;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CED")]
		[Address(RVA = "0x5123A0", Offset = "0x5117A0", VA = "0x105123A0")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x040006CD RID: 1741
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006CD")]
		private Hashtable overrides;
	}
}
