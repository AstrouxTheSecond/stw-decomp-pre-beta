using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a mutable reference type that wraps either a <see cref="P:System.Data.SqlTypes.SqlBytes.Buffer" /> or a <see cref="P:System.Data.SqlTypes.SqlBytes.Stream" />.</summary>
	// Token: 0x020000A0 RID: 160
	[Token(Token = "0x20000A0")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42EF0", Offset = "0x422F0")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x42EF0", Offset = "0x422F0")]
	[Serializable]
	public sealed class SqlBytes : INullable, IXmlSerializable, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlBytes" /> class.</summary>
		// Token: 0x06000886 RID: 2182 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000886")]
		[Address(RVA = "0x4DB6A0", Offset = "0x4DAAA0", VA = "0x104DB6A0")]
		public SqlBytes()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlBytes" /> class based on the specified byte array.</summary>
		/// <param name="buffer">The array of unsigned bytes.</param>
		// Token: 0x06000887 RID: 2183 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000887")]
		[Address(RVA = "0x4DB5C0", Offset = "0x4DA9C0", VA = "0x104DB5C0")]
		public SqlBytes(byte[] buffer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlBytes" /> class based on the specified <see cref="T:System.Data.SqlTypes.SqlBinary" /> value.</summary>
		/// <param name="value">A <see cref="T:System.Data.SqlTypes.SqlBinary" /> value.</param>
		// Token: 0x06000888 RID: 2184 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000888")]
		[Address(RVA = "0x4DB620", Offset = "0x4DAA20", VA = "0x104DB620")]
		public SqlBytes(SqlBinary value)
		{
		}

		/// <summary>Gets a Boolean value that indicates whether this <see cref="T:System.Data.SqlTypes.SqlBytes" /> is null.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.SqlTypes.SqlBytes" /> is null, <see langword="false" /> otherwise.</returns>
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00005024 File Offset: 0x00003224
		[Token(Token = "0x17000141")]
		public bool IsNull
		{
			[Token(Token = "0x6000889")]
			[Address(RVA = "0x4DB820", Offset = "0x4DAC20", VA = "0x104DB820", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns a reference to the internal buffer.</summary>
		/// <returns>A reference to the internal buffer. For <see cref="T:System.Data.SqlTypes.SqlBytes" /> instances created on top of unmanaged pointers, it returns a managed copy of the internal buffer.</returns>
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000142")]
		public byte[] Buffer
		{
			[Token(Token = "0x600088A")]
			[Address(RVA = "0x4DB6E0", Offset = "0x4DAAE0", VA = "0x104DB6E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the length of the value that is contained in the <see cref="T:System.Data.SqlTypes.SqlBytes" /> instance.</summary>
		/// <returns>A <see cref="T:System.Int64" /> value representing the length of the value that is contained in the <see cref="T:System.Data.SqlTypes.SqlBytes" /> instance.  
		///  Returns -1 if no buffer is available to the instance or if the value is null.  
		///  Returns a <see cref="P:System.IO.Stream.Length" /> for a stream-wrapped instance.</returns>
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x0000503C File Offset: 0x0000323C
		[Token(Token = "0x17000143")]
		public long Length
		{
			[Token(Token = "0x600088B")]
			[Address(RVA = "0x4DB830", Offset = "0x4DAC30", VA = "0x104DB830")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Returns a managed copy of the value held by this <see cref="T:System.Data.SqlTypes.SqlBytes" />.</summary>
		/// <returns>The value of this <see cref="T:System.Data.SqlTypes.SqlBytes" /> as an array of bytes.</returns>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000144")]
		public byte[] Value
		{
			[Token(Token = "0x600088C")]
			[Address(RVA = "0x4DB930", Offset = "0x4DAD30", VA = "0x104DB930")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets this <see cref="T:System.Data.SqlTypes.SqlBytes" /> instance to null.</summary>
		// Token: 0x0600088D RID: 2189 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600088D")]
		[Address(RVA = "0x4DB180", Offset = "0x4DA580", VA = "0x104DB180")]
		public void SetNull()
		{
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600088E")]
		[Address(RVA = "0x4DAFA0", Offset = "0x4DA3A0", VA = "0x104DAFA0")]
		private void CopyStreamToBuffer()
		{
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00005054 File Offset: 0x00003254
		[Token(Token = "0x600088F")]
		[Address(RVA = "0x4DB0E0", Offset = "0x4DA4E0", VA = "0x104DB0E0")]
		internal bool FStream()
		{
			return default(bool);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000890")]
		[Address(RVA = "0x4DB140", Offset = "0x4DA540", VA = "0x104DB140")]
		private void SetBuffer(byte[] buffer)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</returns>
		// Token: 0x06000891 RID: 2193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000891")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="r">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x06000892 RID: 2194 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000892")]
		[Address(RVA = "0x4DB200", Offset = "0x4DA600", VA = "0x104DB200", Slot = "6")]
		void IXmlSerializable.ReadXml(XmlReader r)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x06000893 RID: 2195 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000893")]
		[Address(RVA = "0x4DB350", Offset = "0x4DA750", VA = "0x104DB350", Slot = "7")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> that indicates the XSD of the specified <see langword="XmlSchemaSet" />.</returns>
		// Token: 0x06000894 RID: 2196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000894")]
		[Address(RVA = "0x4DB0F0", Offset = "0x4DA4F0", VA = "0x104DB0F0")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		/// <summary>Gets serialization information with all the data needed to reinstantiate this <see cref="T:System.Data.SqlTypes.SqlBytes" /> instance.</summary>
		/// <param name="info">The object to be populated with serialization information.</param>
		/// <param name="context">The destination context of the serialization.</param>
		// Token: 0x06000895 RID: 2197 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000895")]
		[Address(RVA = "0x4DB1B0", Offset = "0x4DA5B0", VA = "0x104DB1B0", Slot = "8")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets a null instance of this <see cref="T:System.Data.SqlTypes.SqlBytes" />.</summary>
		/// <returns>An instance whose <see cref="P:System.Data.SqlTypes.SqlBytes.IsNull" /> property returns <see langword="true" />.</returns>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000145")]
		public static SqlBytes Null
		{
			[Token(Token = "0x6000896")]
			[Address(RVA = "0x4DB8C0", Offset = "0x4DACC0", VA = "0x104DB8C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400033B RID: 827
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400033B")]
		internal byte[] _rgbBuf;

		// Token: 0x0400033C RID: 828
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400033C")]
		private long _lCurLen;

		// Token: 0x0400033D RID: 829
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400033D")]
		internal Stream _stream;

		// Token: 0x0400033E RID: 830
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400033E")]
		private SqlBytesCharsState _state;

		// Token: 0x0400033F RID: 831
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400033F")]
		private byte[] _rgbWorkBuf;
	}
}
