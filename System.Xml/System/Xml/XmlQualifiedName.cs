using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents an XML qualified name.</summary>
	// Token: 0x020000F8 RID: 248
	[Token(Token = "0x20000F8")]
	[Serializable]
	public class XmlQualifiedName
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlQualifiedName" /> class.</summary>
		// Token: 0x06000C03 RID: 3075 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C03")]
		[Address(RVA = "0x1F0DD0", Offset = "0x1F01D0", VA = "0x101F0DD0")]
		public XmlQualifiedName()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlQualifiedName" /> class with the specified name.</summary>
		/// <param name="name">The local name to use as the name of the <see cref="T:System.Xml.XmlQualifiedName" /> object. </param>
		// Token: 0x06000C04 RID: 3076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C04")]
		[Address(RVA = "0x1F0D40", Offset = "0x1F0140", VA = "0x101F0D40")]
		public XmlQualifiedName(string name)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlQualifiedName" /> class with the specified name and namespace.</summary>
		/// <param name="name">The local name to use as the name of the <see cref="T:System.Xml.XmlQualifiedName" /> object. </param>
		/// <param name="ns">The namespace for the <see cref="T:System.Xml.XmlQualifiedName" /> object. </param>
		// Token: 0x06000C05 RID: 3077 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C05")]
		[Address(RVA = "0x1F0CD0", Offset = "0x1F00D0", VA = "0x101F0CD0")]
		public XmlQualifiedName(string name, string ns)
		{
		}

		/// <summary>Gets a string representation of the namespace of the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>A string representation of the namespace or String.Empty if a namespace is not defined for the object.</returns>
		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000327")]
		public string Namespace
		{
			[Token(Token = "0x6000C06")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a string representation of the qualified name of the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>A string representation of the qualified name or String.Empty if a name is not defined for the object.</returns>
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000328")]
		public string Name
		{
			[Token(Token = "0x6000C07")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the hash code for the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>A hash code for this object.</returns>
		// Token: 0x06000C08 RID: 3080 RVA: 0x000067F8 File Offset: 0x000049F8
		[Token(Token = "0x6000C08")]
		[Address(RVA = "0x1F0770", Offset = "0x1EFB70", VA = "0x101F0770", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Xml.XmlQualifiedName" /> is empty.</summary>
		/// <returns>
		///     <see langword="true" /> if name and namespace are empty strings; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00006810 File Offset: 0x00004A10
		[Token(Token = "0x17000329")]
		public bool IsEmpty
		{
			[Token(Token = "0x6000C09")]
			[Address(RVA = "0x1F0E60", Offset = "0x1F0260", VA = "0x101F0E60")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns the string value of the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <returns>The string value of the <see cref="T:System.Xml.XmlQualifiedName" /> in the format of <see langword="namespace:localname" />. If the object does not have a namespace defined, this method returns just the local name.</returns>
		// Token: 0x06000C0A RID: 3082 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C0A")]
		[Address(RVA = "0x1F0B10", Offset = "0x1EFF10", VA = "0x101F0B10", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Determines whether the specified <see cref="T:System.Xml.XmlQualifiedName" /> object is equal to the current <see cref="T:System.Xml.XmlQualifiedName" /> object. </summary>
		/// <param name="other">The <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		/// <returns>
		///     <see langword="true" /> if the two are the same instance object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C0B RID: 3083 RVA: 0x00006828 File Offset: 0x00004A28
		[Token(Token = "0x6000C0B")]
		[Address(RVA = "0x1F0520", Offset = "0x1EF920", VA = "0x101F0520", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		/// <summary>Compares two <see cref="T:System.Xml.XmlQualifiedName" /> objects.</summary>
		/// <param name="a">An <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		/// <param name="b">An <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		/// <returns>
		///     <see langword="true" /> if the two objects have the same name and namespace values; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C0C RID: 3084 RVA: 0x00006840 File Offset: 0x00004A40
		[Token(Token = "0x6000C0C")]
		[Address(RVA = "0x1F0E90", Offset = "0x1F0290", VA = "0x101F0E90")]
		public static bool operator ==(XmlQualifiedName a, XmlQualifiedName b)
		{
			return default(bool);
		}

		/// <summary>Compares two <see cref="T:System.Xml.XmlQualifiedName" /> objects.</summary>
		/// <param name="a">An <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		/// <param name="b">An <see cref="T:System.Xml.XmlQualifiedName" /> to compare. </param>
		/// <returns>
		///     <see langword="true" /> if the name and namespace values for the two objects differ; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C0D RID: 3085 RVA: 0x00006858 File Offset: 0x00004A58
		[Token(Token = "0x6000C0D")]
		[Address(RVA = "0x1F0EE0", Offset = "0x1F02E0", VA = "0x101F0EE0")]
		public static bool operator !=(XmlQualifiedName a, XmlQualifiedName b)
		{
			return default(bool);
		}

		/// <summary>Returns the string value of the <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		/// <param name="name">The name of the object. </param>
		/// <param name="ns">The namespace of the object. </param>
		/// <returns>The string value of the <see cref="T:System.Xml.XmlQualifiedName" /> in the format of <see langword="namespace:localname" />. If the object does not have a namespace defined, this method returns just the local name.</returns>
		// Token: 0x06000C0E RID: 3086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0x1F0AC0", Offset = "0x1EFEC0", VA = "0x101F0AC0")]
		public static string ToString(string name, string ns)
		{
			return null;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C0F")]
		[Address(RVA = "0x1F0620", Offset = "0x1EFA20", VA = "0x101F0620")]
		private static XmlQualifiedName.HashCodeOfStringDelegate GetHashCodeDelegate()
		{
			return null;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00006870 File Offset: 0x00004A70
		[Token(Token = "0x6000C10")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		private static bool IsRandomizedHashingDisabled()
		{
			return default(bool);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00006888 File Offset: 0x00004A88
		[Token(Token = "0x6000C11")]
		[Address(RVA = "0x1F0740", Offset = "0x1EFB40", VA = "0x101F0740")]
		private static int GetHashCodeOfString(string s, int length, long additionalEntropy)
		{
			return 0;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C12")]
		[Address(RVA = "0x1F0960", Offset = "0x1EFD60", VA = "0x101F0960")]
		internal void Init(string name, string ns)
		{
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C13")]
		[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
		internal void SetNamespace(string ns)
		{
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C14")]
		[Address(RVA = "0x1F0B60", Offset = "0x1EFF60", VA = "0x101F0B60")]
		internal void Verify()
		{
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C15")]
		[Address(RVA = "0x1F0460", Offset = "0x1EF860", VA = "0x101F0460")]
		internal void Atomize(XmlNameTable nameTable)
		{
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C16")]
		[Address(RVA = "0x1F0980", Offset = "0x1EFD80", VA = "0x101F0980")]
		internal static XmlQualifiedName Parse(string s, IXmlNamespaceResolver nsmgr, out string prefix)
		{
			return null;
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C17")]
		[Address(RVA = "0x1F04B0", Offset = "0x1EF8B0", VA = "0x101F04B0")]
		internal XmlQualifiedName Clone()
		{
			return null;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C18")]
		[Address(RVA = "0x1F0BF0", Offset = "0x1EFFF0", VA = "0x101F0BF0")]
		static XmlQualifiedName()
		{
		}

		// Token: 0x0400064F RID: 1615
		[Token(Token = "0x400064F")]
		private static XmlQualifiedName.HashCodeOfStringDelegate hashCodeDelegate;

		// Token: 0x04000650 RID: 1616
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000650")]
		private string name;

		// Token: 0x04000651 RID: 1617
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000651")]
		private string ns;

		// Token: 0x04000652 RID: 1618
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000652")]
		[NonSerialized]
		private int hash;

		/// <summary>Provides an empty <see cref="T:System.Xml.XmlQualifiedName" />.</summary>
		// Token: 0x04000653 RID: 1619
		[Token(Token = "0x4000653")]
		public static readonly XmlQualifiedName Empty;

		// Token: 0x020000F9 RID: 249
		// (Invoke) Token: 0x06000C1A RID: 3098
		[Token(Token = "0x20000F9")]
		private delegate int HashCodeOfStringDelegate(string s, int sLen, long additionalEntropy);
	}
}
