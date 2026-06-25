using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Contains protocol headers associated with a request or response.</summary>
	// Token: 0x02000180 RID: 384
	[Token(Token = "0x2000180")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x9660", Offset = "0x8A60")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x9660", Offset = "0x8A60")]
	[Serializable]
	public class WebHeaderCollection : NameValueCollection, ISerializable
	{
		// Token: 0x06000826 RID: 2086 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000826")]
		[Address(RVA = "0x555E40", Offset = "0x555240", VA = "0x10555E40")]
		private void NormalizeCommonHeaders()
		{
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000159")]
		private NameValueCollection InnerCollection
		{
			[Token(Token = "0x6000827")]
			[Address(RVA = "0x5570B0", Offset = "0x5564B0", VA = "0x105570B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00004ED8 File Offset: 0x000030D8
		[Token(Token = "0x6000828")]
		[Address(RVA = "0x555110", Offset = "0x554510", VA = "0x10555110")]
		internal static bool AllowMultiValues(string name)
		{
			return default(bool);
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00004EF0 File Offset: 0x000030F0
		[Token(Token = "0x1700015A")]
		private bool AllowHttpRequestHeader
		{
			[Token(Token = "0x6000829")]
			[Address(RVA = "0x557040", Offset = "0x556440", VA = "0x10557040")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Removes the specified header from the collection.</summary>
		/// <param name="header">The <see cref="T:System.Net.HttpRequestHeader" /> instance to remove from the collection.</param>
		/// <exception cref="T:System.InvalidOperationException">This <see cref="T:System.Net.WebHeaderCollection" /> instance does not allow instances of <see cref="T:System.Net.HttpRequestHeader" />.</exception>
		// Token: 0x0600082A RID: 2090 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600082A")]
		[Address(RVA = "0x555FA0", Offset = "0x5553A0", VA = "0x10555FA0")]
		public void Remove(HttpRequestHeader header)
		{
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600082B")]
		[Address(RVA = "0x554D70", Offset = "0x554170", VA = "0x10554D70")]
		internal void AddInternal(string name, string value)
		{
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600082C")]
		[Address(RVA = "0x5551A0", Offset = "0x5545A0", VA = "0x105551A0")]
		internal void ChangeInternal(string name, string value)
		{
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600082D")]
		[Address(RVA = "0x555F50", Offset = "0x555350", VA = "0x10555F50")]
		internal void RemoveInternal(string name)
		{
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600082E")]
		[Address(RVA = "0x5551F0", Offset = "0x5545F0", VA = "0x105551F0")]
		internal static string CheckBadChars(string name, bool isHeaderValue)
		{
			return null;
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00004F08 File Offset: 0x00003108
		[Token(Token = "0x600082F")]
		[Address(RVA = "0x555500", Offset = "0x554900", VA = "0x10555500")]
		internal static bool ContainsNonAsciiChars(string token)
		{
			return default(bool);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000830")]
		[Address(RVA = "0x556510", Offset = "0x555910", VA = "0x10556510")]
		internal void ThrowOnRestrictedHeader(string headerName)
		{
		}

		/// <summary>Inserts a header with the specified name and value into the collection.</summary>
		/// <param name="name">The header to add to the collection.</param>
		/// <param name="value">The content of the header.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is <see langword="null" />, <see cref="F:System.String.Empty" />, or contains invalid characters.  
		/// -or-  
		/// <paramref name="name" /> is a restricted header that must be set with a property setting.  
		/// -or-  
		/// <paramref name="value" /> contains invalid characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of <paramref name="value" /> is greater than 65535.</exception>
		// Token: 0x06000831 RID: 2097 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000831")]
		[Address(RVA = "0x554FD0", Offset = "0x5543D0", VA = "0x10554FD0", Slot = "14")]
		public override void Add(string name, string value)
		{
		}

		/// <summary>Inserts the specified header into the collection.</summary>
		/// <param name="header">The header to add, with the name and value separated by a colon.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="header" /> is <see langword="null" /> or <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="header" /> does not contain a colon (:) character.  
		/// The length of <paramref name="value" /> is greater than 65535.  
		/// -or-  
		/// The name part of <paramref name="header" /> is <see cref="F:System.String.Empty" /> or contains invalid characters.  
		/// -or-  
		/// <paramref name="header" /> is a restricted header that should be set with a property.  
		/// -or-  
		/// The value part of <paramref name="header" /> contains invalid characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length the string after the colon (:) is greater than 65535.</exception>
		// Token: 0x06000832 RID: 2098 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000832")]
		[Address(RVA = "0x554DC0", Offset = "0x5541C0", VA = "0x10554DC0")]
		public void Add(string header)
		{
		}

		/// <summary>Sets the specified header to the specified value.</summary>
		/// <param name="name">The header to set.</param>
		/// <param name="value">The content of the header to set.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" /> or <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of <paramref name="value" /> is greater than 65535.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is a restricted header.  
		/// -or-  
		/// <paramref name="name" /> or <paramref name="value" /> contain invalid characters.</exception>
		// Token: 0x06000833 RID: 2099 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000833")]
		[Address(RVA = "0x556370", Offset = "0x555770", VA = "0x10556370", Slot = "17")]
		public override void Set(string name, string value)
		{
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000834")]
		[Address(RVA = "0x5561D0", Offset = "0x5555D0", VA = "0x105561D0")]
		internal void SetInternal(string name, string value)
		{
		}

		/// <summary>Removes the specified header from the collection.</summary>
		/// <param name="name">The name of the header to remove from the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" /><see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is a restricted header.  
		/// -or-  
		/// <paramref name="name" /> contains invalid characters.</exception>
		// Token: 0x06000835 RID: 2101 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000835")]
		[Address(RVA = "0x5560D0", Offset = "0x5554D0", VA = "0x105560D0", Slot = "18")]
		public override void Remove(string name)
		{
		}

		/// <summary>Gets an array of header values stored in a header.</summary>
		/// <param name="header">The header to return.</param>
		/// <returns>An array of header strings.</returns>
		// Token: 0x06000836 RID: 2102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000836")]
		[Address(RVA = "0x555940", Offset = "0x554D40", VA = "0x10555940", Slot = "16")]
		public override string[] GetValues(string header)
		{
			return null;
		}

		/// <summary>This method is obsolete.</summary>
		/// <returns>The <see cref="T:System.String" /> representation of the collection.</returns>
		// Token: 0x06000837 RID: 2103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000837")]
		[Address(RVA = "0x556650", Offset = "0x555A50", VA = "0x10556650", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000838")]
		[Address(RVA = "0x555550", Offset = "0x554950", VA = "0x10555550")]
		internal static string GetAsString(NameValueCollection cc, bool winInetCompat, bool forTrace)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebHeaderCollection" /> class.</summary>
		// Token: 0x06000839 RID: 2105 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000839")]
		[Address(RVA = "0x556FE0", Offset = "0x5563E0", VA = "0x10556FE0")]
		public WebHeaderCollection()
		{
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600083A")]
		[Address(RVA = "0x556F30", Offset = "0x556330", VA = "0x10556F30")]
		internal WebHeaderCollection(WebHeaderCollectionType type)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebHeaderCollection" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> containing the information required to serialize the <see cref="T:System.Net.WebHeaderCollection" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> containing the source of the serialized stream associated with the new <see cref="T:System.Net.WebHeaderCollection" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="headerName" /> contains invalid characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="headerName" /> is a null reference or <see cref="F:System.String.Empty" />.</exception>
		// Token: 0x0600083B RID: 2107 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600083B")]
		[Address(RVA = "0x556D60", Offset = "0x556160", VA = "0x10556D60")]
		protected WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and raises the deserialization event when the deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		// Token: 0x0600083C RID: 2108 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600083C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "11")]
		public override void OnDeserialization(object sender)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x0600083D RID: 2109 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600083D")]
		[Address(RVA = "0x555800", Offset = "0x554C00", VA = "0x10555800", Slot = "10")]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Serializes this instance into the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</summary>
		/// <param name="serializationInfo">The object into which this <see cref="T:System.Net.WebHeaderCollection" /> will be serialized.</param>
		/// <param name="streamingContext">The destination of the serialization.</param>
		// Token: 0x0600083E RID: 2110 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600083E")]
		[Address(RVA = "0x554A20", Offset = "0x553E20", VA = "0x10554A20", Slot = "8")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Gets the value of a particular header in the collection, specified by the name of the header.</summary>
		/// <param name="name">The name of the Web header.</param>
		/// <returns>A <see cref="T:System.String" /> holding the value of the specified header.</returns>
		// Token: 0x0600083F RID: 2111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083F")]
		[Address(RVA = "0x555B50", Offset = "0x554F50", VA = "0x10555B50", Slot = "15")]
		public override string Get(string name)
		{
			return null;
		}

		/// <summary>Returns an enumerator that can iterate through the <see cref="T:System.Net.WebHeaderCollection" /> instance.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Net.WebHeaderCollection" />.</returns>
		// Token: 0x06000840 RID: 2112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000840")]
		[Address(RVA = "0x555760", Offset = "0x554B60", VA = "0x10555760", Slot = "12")]
		public override IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets the number of headers in the collection.</summary>
		/// <returns>An <see cref="T:System.Int32" /> indicating the number of headers in a request.</returns>
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00004F20 File Offset: 0x00003120
		[Token(Token = "0x1700015B")]
		public override int Count
		{
			[Token(Token = "0x6000841")]
			[Address(RVA = "0x557070", Offset = "0x556470", VA = "0x10557070", Slot = "13")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the value of a particular header in the collection, specified by an index into the collection.</summary>
		/// <param name="index">The zero-based index of the key to get from the collection.</param>
		/// <returns>A <see cref="T:System.String" /> containing the value of the specified header.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is negative.  
		/// -or-  
		/// <paramref name="index" /> exceeds the size of the collection.</exception>
		// Token: 0x06000842 RID: 2114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000842")]
		[Address(RVA = "0x555B10", Offset = "0x554F10", VA = "0x10555B10", Slot = "19")]
		public override string Get(int index)
		{
			return null;
		}

		/// <summary>Gets the header name at the specified position in the collection.</summary>
		/// <param name="index">The zero-based index of the key to get from the collection.</param>
		/// <returns>A <see cref="T:System.String" /> holding the header name.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is negative.  
		/// -or-  
		/// <paramref name="index" /> exceeds the size of the collection.</exception>
		// Token: 0x06000843 RID: 2115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000843")]
		[Address(RVA = "0x5557C0", Offset = "0x554BC0", VA = "0x105557C0", Slot = "20")]
		public override string GetKey(int index)
		{
			return null;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000844")]
		[Address(RVA = "0x5566B0", Offset = "0x555AB0", VA = "0x105566B0")]
		static WebHeaderCollection()
		{
		}

		// Token: 0x040005B8 RID: 1464
		[Token(Token = "0x40005B8")]
		private static readonly HeaderInfoTable HInfo;

		// Token: 0x040005B9 RID: 1465
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40005B9")]
		private string[] m_CommonHeaders;

		// Token: 0x040005BA RID: 1466
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40005BA")]
		private int m_NumCommonHeaders;

		// Token: 0x040005BB RID: 1467
		[Token(Token = "0x40005BB")]
		private static readonly string[] s_CommonHeaderNames;

		// Token: 0x040005BC RID: 1468
		[Token(Token = "0x40005BC")]
		private static readonly sbyte[] s_CommonHeaderHints;

		// Token: 0x040005BD RID: 1469
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40005BD")]
		private NameValueCollection m_InnerCollection;

		// Token: 0x040005BE RID: 1470
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40005BE")]
		private WebHeaderCollectionType m_Type;

		// Token: 0x040005BF RID: 1471
		[Token(Token = "0x40005BF")]
		private static readonly char[] HttpTrimCharacters;

		// Token: 0x040005C0 RID: 1472
		[Token(Token = "0x40005C0")]
		private static WebHeaderCollection.RfcChar[] RfcCharMap;

		// Token: 0x02000181 RID: 385
		[Token(Token = "0x2000181")]
		private enum RfcChar : byte
		{
			// Token: 0x040005C2 RID: 1474
			[Token(Token = "0x40005C2")]
			High,
			// Token: 0x040005C3 RID: 1475
			[Token(Token = "0x40005C3")]
			Reg,
			// Token: 0x040005C4 RID: 1476
			[Token(Token = "0x40005C4")]
			Ctl,
			// Token: 0x040005C5 RID: 1477
			[Token(Token = "0x40005C5")]
			CR,
			// Token: 0x040005C6 RID: 1478
			[Token(Token = "0x40005C6")]
			LF,
			// Token: 0x040005C7 RID: 1479
			[Token(Token = "0x40005C7")]
			WS,
			// Token: 0x040005C8 RID: 1480
			[Token(Token = "0x40005C8")]
			Colon,
			// Token: 0x040005C9 RID: 1481
			[Token(Token = "0x40005C9")]
			Delim
		}
	}
}
