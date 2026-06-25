using System;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>
	///   <see cref="T:System.Data.SqlTypes.SqlChars" /> is a mutable reference type that wraps a <see cref="T:System.Char" /> array or a <see cref="T:System.Data.SqlTypes.SqlString" /> instance.</summary>
	// Token: 0x020000A1 RID: 161
	[Token(Token = "0x20000A1")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x42C70", Offset = "0x42070")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42C70", Offset = "0x42070")]
	[Serializable]
	public sealed class SqlChars : INullable, IXmlSerializable, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlChars" /> class.</summary>
		// Token: 0x06000897 RID: 2199 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000897")]
		[Address(RVA = "0x4DB6A0", Offset = "0x4DAAA0", VA = "0x104DB6A0")]
		public SqlChars()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlChars" /> class based on the specified character array.</summary>
		/// <param name="buffer">A <see cref="T:System.Char" /> array.</param>
		// Token: 0x06000898 RID: 2200 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000898")]
		[Address(RVA = "0x4DB5C0", Offset = "0x4DA9C0", VA = "0x104DB5C0")]
		public SqlChars(char[] buffer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlChars" /> class based on the specified <see cref="T:System.Data.SqlTypes.SqlString" /> value.</summary>
		/// <param name="value">A <see cref="T:System.Data.SqlTypes.SqlString" />.</param>
		// Token: 0x06000899 RID: 2201 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000899")]
		[Address(RVA = "0x4DC090", Offset = "0x4DB490", VA = "0x104DC090")]
		public SqlChars(SqlString value)
		{
		}

		/// <summary>Gets a Boolean value that indicates whether this <see cref="T:System.Data.SqlTypes.SqlChars" /> is null.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.SqlTypes.SqlChars" /> is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0000506C File Offset: 0x0000326C
		[Token(Token = "0x17000146")]
		public bool IsNull
		{
			[Token(Token = "0x600089A")]
			[Address(RVA = "0x4DB820", Offset = "0x4DAC20", VA = "0x104DB820", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns a reference to the internal buffer.</summary>
		/// <returns>A reference to the internal buffer. For <see cref="T:System.Data.SqlTypes.SqlChars" /> instances created on top of unmanaged pointers, it returns a managed copy of the internal buffer.</returns>
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000147")]
		public char[] Buffer
		{
			[Token(Token = "0x600089B")]
			[Address(RVA = "0x4DC130", Offset = "0x4DB530", VA = "0x104DC130")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the length of the value that is contained in the <see cref="T:System.Data.SqlTypes.SqlChars" /> instance.</summary>
		/// <returns>A <see cref="T:System.Int64" /> value that indicates the length in characters of the value that is contained in the <see cref="T:System.Data.SqlTypes.SqlChars" /> instance.  
		///  Returns -1 if no buffer is available to the instance, or if the value is null.  
		///  Returns a <see cref="P:System.IO.Stream.Length" /> for a stream-wrapped instance.</returns>
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00005084 File Offset: 0x00003284
		[Token(Token = "0x17000148")]
		public long Length
		{
			[Token(Token = "0x600089C")]
			[Address(RVA = "0x4DC270", Offset = "0x4DB670", VA = "0x104DC270")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Returns a managed copy of the value held by this <see cref="T:System.Data.SqlTypes.SqlChars" />.</summary>
		/// <returns>The value of this <see cref="T:System.Data.SqlTypes.SqlChars" /> as an array of characters.</returns>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000149")]
		public char[] Value
		{
			[Token(Token = "0x600089D")]
			[Address(RVA = "0x4DC370", Offset = "0x4DB770", VA = "0x104DC370")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets this <see cref="T:System.Data.SqlTypes.SqlChars" /> instance to null.</summary>
		// Token: 0x0600089E RID: 2206 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600089E")]
		[Address(RVA = "0x4DB180", Offset = "0x4DA580", VA = "0x104DB180")]
		public void SetNull()
		{
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0000509C File Offset: 0x0000329C
		[Token(Token = "0x600089F")]
		[Address(RVA = "0x4DB0E0", Offset = "0x4DA4E0", VA = "0x104DB0E0")]
		internal bool FStream()
		{
			return default(bool);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008A0")]
		[Address(RVA = "0x4DBB40", Offset = "0x4DAF40", VA = "0x104DBB40")]
		private void CopyStreamToBuffer()
		{
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008A1")]
		[Address(RVA = "0x4DB140", Offset = "0x4DA540", VA = "0x104DB140")]
		private void SetBuffer(char[] buffer)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</returns>
		// Token: 0x060008A2 RID: 2210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008A2")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="r">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x060008A3 RID: 2211 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008A3")]
		[Address(RVA = "0x4DBD20", Offset = "0x4DB120", VA = "0x104DBD20", Slot = "6")]
		void IXmlSerializable.ReadXml(XmlReader r)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x060008A4 RID: 2212 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008A4")]
		[Address(RVA = "0x4DBE40", Offset = "0x4DB240", VA = "0x104DBE40", Slot = "7")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x060008A5 RID: 2213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008A5")]
		[Address(RVA = "0x4DBC80", Offset = "0x4DB080", VA = "0x104DBC80")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		/// <summary>Gets serialization information with all the data needed to reinstantiate this <see cref="T:System.Data.SqlTypes.SqlChars" /> instance.</summary>
		/// <param name="info">The object to be populated with serialization information.</param>
		/// <param name="context">The destination context of the serialization.</param>
		// Token: 0x060008A6 RID: 2214 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008A6")]
		[Address(RVA = "0x4DBCD0", Offset = "0x4DB0D0", VA = "0x104DBCD0", Slot = "8")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns a null instance of this <see cref="T:System.Data.SqlTypes.SqlChars" />.</summary>
		/// <returns>An instance whose <see cref="P:System.Data.SqlTypes.SqlChars.IsNull" /> property returns <see langword="true" />. For more information, see Handling Null Values.</returns>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014A")]
		public static SqlChars Null
		{
			[Token(Token = "0x60008A7")]
			[Address(RVA = "0x4DC300", Offset = "0x4DB700", VA = "0x104DC300")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000340 RID: 832
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000340")]
		internal char[] _rgchBuf;

		// Token: 0x04000341 RID: 833
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000341")]
		private long _lCurLen;

		// Token: 0x04000342 RID: 834
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000342")]
		internal SqlStreamChars _stream;

		// Token: 0x04000343 RID: 835
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000343")]
		private SqlBytesCharsState _state;

		// Token: 0x04000344 RID: 836
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000344")]
		private char[] _rgchWorkBuf;
	}
}
