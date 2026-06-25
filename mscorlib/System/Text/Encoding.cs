using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Represents a character encoding.</summary>
	// Token: 0x020001CB RID: 459
	[Token(Token = "0x20001CB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class Encoding : ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.Encoding" /> class.</summary>
		// Token: 0x06001098 RID: 4248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001098")]
		[Address(RVA = "0xA3AE30", Offset = "0xA3A230", VA = "0x10A3AE30")]
		protected Encoding()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.Encoding" /> class that corresponds to the specified code page.</summary>
		/// <param name="codePage">The code page identifier of the preferred encoding.  
		///  -or-  
		///  0, to use the default encoding.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="codePage" /> is less than zero.</exception>
		// Token: 0x06001099 RID: 4249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001099")]
		[Address(RVA = "0xA3ADB0", Offset = "0xA3A1B0", VA = "0x10A3ADB0")]
		protected Encoding(int codePage)
		{
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109A")]
		[Address(RVA = "0xA3AAD0", Offset = "0xA39ED0", VA = "0x10A3AAD0", Slot = "5")]
		internal virtual void SetDefaultFallbacks()
		{
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109B")]
		[Address(RVA = "0xA3A9D0", Offset = "0xA39DD0", VA = "0x10A3A9D0")]
		internal void OnDeserializing()
		{
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109C")]
		[Address(RVA = "0xA3A990", Offset = "0xA39D90", VA = "0x10A3A990")]
		internal void OnDeserialized()
		{
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109D")]
		[Address(RVA = "0xA3A9D0", Offset = "0xA39DD0", VA = "0x10A3A9D0")]
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109E")]
		[Address(RVA = "0xA3A990", Offset = "0xA39D90", VA = "0x10A3A990")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600109F")]
		[Address(RVA = "0x48C850", Offset = "0x48BC50", VA = "0x1048C850")]
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A0")]
		[Address(RVA = "0xA38DD0", Offset = "0xA381D0", VA = "0x10A38DD0")]
		internal void DeserializeEncoding(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A1")]
		[Address(RVA = "0xA3A9F0", Offset = "0xA39DF0", VA = "0x10A3A9F0")]
		internal void SerializeEncoding(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001A1")]
		private static object InternalSyncObject
		{
			[Token(Token = "0x60010A2")]
			[Address(RVA = "0xA3B080", Offset = "0xA3A480", VA = "0x10A3B080")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the encoding associated with the specified code page identifier.</summary>
		/// <param name="codepage">The code page identifier of the preferred encoding. Possible values are listed in the Code Page column of the table that appears in the <see cref="T:System.Text.Encoding" /> class topic.  
		///  -or-  
		///  0 (zero), to use the default encoding.</param>
		/// <returns>The encoding that is associated with the specified code page.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="codepage" /> is less than zero or greater than 65535.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="codepage" /> is not supported by the underlying platform.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="codepage" /> is not supported by the underlying platform.</exception>
		// Token: 0x060010A3 RID: 4259 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010A3")]
		[Address(RVA = "0xA39D20", Offset = "0xA39120", VA = "0x10A39D20")]
		public static Encoding GetEncoding(int codepage)
		{
			return null;
		}

		/// <summary>Returns the encoding associated with the specified code page name.</summary>
		/// <param name="name">The code page name of the preferred encoding. Any value returned by the <see cref="P:System.Text.Encoding.WebName" /> property is valid. Possible values are listed in the Name column of the table that appears in the <see cref="T:System.Text.Encoding" /> class topic.</param>
		/// <returns>The encoding  associated with the specified code page.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is not a valid code page name.  
		/// -or-  
		/// The code page indicated by <paramref name="name" /> is not supported by the underlying platform.</exception>
		// Token: 0x060010A4 RID: 4260 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010A4")]
		[Address(RVA = "0xA3A700", Offset = "0xA39B00", VA = "0x10A3A700")]
		public static Encoding GetEncoding(string name)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, returns a sequence of bytes that specifies the encoding used.</summary>
		/// <returns>A byte array containing a sequence of bytes that specifies the encoding used.  
		///  -or-  
		///  A byte array of length zero, if a preamble is not required.</returns>
		// Token: 0x060010A5 RID: 4261 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010A5")]
		[Address(RVA = "0xA3A7F0", Offset = "0xA39BF0", VA = "0x10A3A7F0", Slot = "6")]
		public virtual byte[] GetPreamble()
		{
			return null;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A6")]
		[Address(RVA = "0xA39BA0", Offset = "0xA38FA0", VA = "0x10A39BA0")]
		private void GetDataItem()
		{
		}

		/// <summary>When overridden in a derived class, gets the human-readable description of the current encoding.</summary>
		/// <returns>The human-readable description of the current <see cref="T:System.Text.Encoding" />.</returns>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001A2")]
		public virtual string EncodingName
		{
			[Token(Token = "0x60010A7")]
			[Address(RVA = "0xA3B060", Offset = "0xA3A460", VA = "0x10A3B060", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a derived class, gets the name registered with the Internet Assigned Numbers Authority (IANA) for the current encoding.</summary>
		/// <returns>The IANA name for the current <see cref="T:System.Text.Encoding" />.</returns>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060010A8 RID: 4264 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001A3")]
		public virtual string WebName
		{
			[Token(Token = "0x60010A8")]
			[Address(RVA = "0xA3B350", Offset = "0xA3A750", VA = "0x10A3B350", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Text.EncoderFallback" /> object for the current <see cref="T:System.Text.Encoding" /> object.</summary>
		/// <returns>The encoder fallback object for the current <see cref="T:System.Text.Encoding" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value in a set operation is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">A value cannot be assigned in a set operation because the current <see cref="T:System.Text.Encoding" /> object is read-only.</exception>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A4")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public EncoderFallback EncoderFallback
		{
			[Token(Token = "0x60010A9")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x60010AA")]
			[Address(RVA = "0xA3B4F0", Offset = "0xA3A8F0", VA = "0x10A3B4F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Text.DecoderFallback" /> object for the current <see cref="T:System.Text.Encoding" /> object.</summary>
		/// <returns>The decoder fallback object for the current <see cref="T:System.Text.Encoding" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value in a set operation is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">A value cannot be assigned in a set operation because the current <see cref="T:System.Text.Encoding" /> object is read-only.</exception>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A5")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public DecoderFallback DecoderFallback
		{
			[Token(Token = "0x60010AB")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x60010AC")]
			[Address(RVA = "0xA3B450", Offset = "0xA3A850", VA = "0x10A3B450")]
			set
			{
			}
		}

		/// <summary>When overridden in a derived class, creates a shallow copy of the current <see cref="T:System.Text.Encoding" /> object.</summary>
		/// <returns>A copy of the current <see cref="T:System.Text.Encoding" /> object.</returns>
		// Token: 0x060010AD RID: 4269 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010AD")]
		[Address(RVA = "0xA38D00", Offset = "0xA38100", VA = "0x10A38D00", Slot = "9")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual object Clone()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, gets a value indicating whether the current encoding is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Text.Encoding" /> is read-only; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0000D350 File Offset: 0x0000B550
		[Token(Token = "0x170001A6")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public bool IsReadOnly
		{
			[Token(Token = "0x60010AE")]
			[Address(RVA = "0x1C96B0", Offset = "0x1C8AB0", VA = "0x101C96B0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an encoding for the ASCII (7-bit) character set.</summary>
		/// <returns>An  encoding for the ASCII (7-bit) character set.</returns>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001A7")]
		public static Encoding ASCII
		{
			[Token(Token = "0x60010AF")]
			[Address(RVA = "0xA3AE80", Offset = "0xA3A280", VA = "0x10A3AE80")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001A8")]
		private static Encoding Latin1
		{
			[Token(Token = "0x60010B0")]
			[Address(RVA = "0xA3B0F0", Offset = "0xA3A4F0", VA = "0x10A3B0F0")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a derived class, calculates the number of bytes produced by encoding the characters in the specified string.</summary>
		/// <param name="s">The string containing the set of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010B1 RID: 4273 RVA: 0x0000D368 File Offset: 0x0000B568
		[Token(Token = "0x60010B1")]
		[Address(RVA = "0xA391D0", Offset = "0xA385D0", VA = "0x10A391D0", Slot = "10")]
		public virtual int GetByteCount(string s)
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, calculates the number of bytes produced by encoding a set of characters from the specified character array.</summary>
		/// <param name="chars">The character array containing the set of characters to encode.</param>
		/// <param name="index">The index of the first character to encode.</param>
		/// <param name="count">The number of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="chars" />.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010B2 RID: 4274
		[Token(Token = "0x60010B2")]
		[Address(Slot = "11")]
		public abstract int GetByteCount(char[] chars, int index, int count);

		/// <summary>When overridden in a derived class, calculates the number of bytes produced by encoding a set of characters starting at the specified character pointer.</summary>
		/// <param name="chars">A pointer to the first character to encode.</param>
		/// <param name="count">The number of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is less than zero.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010B3 RID: 4275 RVA: 0x0000D380 File Offset: 0x0000B580
		[Token(Token = "0x60010B3")]
		[Address(RVA = "0xA39290", Offset = "0xA38690", VA = "0x10A39290", Slot = "12")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		public unsafe virtual int GetByteCount(char* chars, int count)
		{
			return 0;
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0000D398 File Offset: 0x0000B598
		[Token(Token = "0x60010B4")]
		[Address(RVA = "0xA39260", Offset = "0xA38660", VA = "0x10A39260", Slot = "13")]
		internal unsafe virtual int GetByteCount(char* chars, int count, EncoderNLS encoder)
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, encodes all the characters in the specified character array into a sequence of bytes.</summary>
		/// <param name="chars">The character array containing the characters to encode.</param>
		/// <returns>A byte array containing the results of encoding the specified set of characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010B5 RID: 4277 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010B5")]
		[Address(RVA = "0xA39710", Offset = "0xA38B10", VA = "0x10A39710", Slot = "14")]
		public virtual byte[] GetBytes(char[] chars)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, encodes a set of characters from the specified character array into a sequence of bytes.</summary>
		/// <param name="chars">The character array containing the set of characters to encode.</param>
		/// <param name="index">The index of the first character to encode.</param>
		/// <param name="count">The number of characters to encode.</param>
		/// <returns>A byte array containing the results of encoding the specified set of characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="chars" />.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010B6 RID: 4278 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010B6")]
		[Address(RVA = "0xA39690", Offset = "0xA38A90", VA = "0x10A39690", Slot = "15")]
		public virtual byte[] GetBytes(char[] chars, int index, int count)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, encodes a set of characters from the specified character array into the specified byte array.</summary>
		/// <param name="chars">The character array containing the set of characters to encode.</param>
		/// <param name="charIndex">The index of the first character to encode.</param>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <param name="bytes">The byte array to contain the resulting sequence of bytes.</param>
		/// <param name="byteIndex">The index at which to start writing the resulting sequence of bytes.</param>
		/// <returns>The actual number of bytes written into <paramref name="bytes" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charIndex" /> or <paramref name="charCount" /> or <paramref name="byteIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="charIndex" /> and <paramref name="charCount" /> do not denote a valid range in <paramref name="chars" />.  
		/// -or-  
		/// <paramref name="byteIndex" /> is not a valid index in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="bytes" /> does not have enough capacity from <paramref name="byteIndex" /> to the end of the array to accommodate the resulting bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010B7 RID: 4279
		[Token(Token = "0x60010B7")]
		[Address(Slot = "16")]
		public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex);

		/// <summary>When overridden in a derived class, encodes all the characters in the specified string into a sequence of bytes.</summary>
		/// <param name="s">The string containing the characters to encode.</param>
		/// <returns>A byte array containing the results of encoding the specified set of characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010B8 RID: 4280 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010B8")]
		[Address(RVA = "0xA39520", Offset = "0xA38920", VA = "0x10A39520", Slot = "17")]
		public virtual byte[] GetBytes(string s)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, encodes a set of characters from the specified string into the specified byte array.</summary>
		/// <param name="s">The string containing the set of characters to encode.</param>
		/// <param name="charIndex">The index of the first character to encode.</param>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <param name="bytes">The byte array to contain the resulting sequence of bytes.</param>
		/// <param name="byteIndex">The index at which to start writing the resulting sequence of bytes.</param>
		/// <returns>The actual number of bytes written into <paramref name="bytes" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charIndex" /> or <paramref name="charCount" /> or <paramref name="byteIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="charIndex" /> and <paramref name="charCount" /> do not denote a valid range in <paramref name="chars" />.  
		/// -or-  
		/// <paramref name="byteIndex" /> is not a valid index in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="bytes" /> does not have enough capacity from <paramref name="byteIndex" /> to the end of the array to accommodate the resulting bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010B9 RID: 4281 RVA: 0x0000D3B0 File Offset: 0x0000B5B0
		[Token(Token = "0x60010B9")]
		[Address(RVA = "0xA395D0", Offset = "0xA389D0", VA = "0x10A395D0", Slot = "18")]
		public virtual int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0000D3C8 File Offset: 0x0000B5C8
		[Token(Token = "0x60010BA")]
		[Address(RVA = "0xA39660", Offset = "0xA38A60", VA = "0x10A39660", Slot = "19")]
		internal unsafe virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder)
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, encodes a set of characters starting at the specified character pointer into a sequence of bytes that are stored starting at the specified byte pointer.</summary>
		/// <param name="chars">A pointer to the first character to encode.</param>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <param name="bytes">A pointer to the location at which to start writing the resulting sequence of bytes.</param>
		/// <param name="byteCount">The maximum number of bytes to write.</param>
		/// <returns>The actual number of bytes written at the location indicated by the <paramref name="bytes" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charCount" /> or <paramref name="byteCount" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="byteCount" /> is less than the resulting number of bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010BB RID: 4283 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		[Token(Token = "0x60010BB")]
		[Address(RVA = "0xA393A0", Offset = "0xA387A0", VA = "0x10A393A0", Slot = "20")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		public unsafe virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount)
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, calculates the number of characters produced by decoding a sequence of bytes from the specified byte array.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <param name="index">The index of the first byte to decode.</param>
		/// <param name="count">The number of bytes to decode.</param>
		/// <returns>The number of characters produced by decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010BC RID: 4284
		[Token(Token = "0x60010BC")]
		[Address(Slot = "21")]
		public abstract int GetCharCount(byte[] bytes, int index, int count);

		/// <summary>When overridden in a derived class, calculates the number of characters produced by decoding a sequence of bytes starting at the specified byte pointer.</summary>
		/// <param name="bytes">A pointer to the first byte to decode.</param>
		/// <param name="count">The number of bytes to decode.</param>
		/// <returns>The number of characters produced by decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is less than zero.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010BD RID: 4285 RVA: 0x0000D3F8 File Offset: 0x0000B5F8
		[Token(Token = "0x60010BD")]
		[Address(RVA = "0xA397A0", Offset = "0xA38BA0", VA = "0x10A397A0", Slot = "22")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		public unsafe virtual int GetCharCount(byte* bytes, int count)
		{
			return 0;
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0000D410 File Offset: 0x0000B610
		[Token(Token = "0x60010BE")]
		[Address(RVA = "0xA398B0", Offset = "0xA38CB0", VA = "0x10A398B0", Slot = "23")]
		internal unsafe virtual int GetCharCount(byte* bytes, int count, DecoderNLS decoder)
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, decodes all the bytes in the specified byte array into a set of characters.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <returns>A character array containing the results of decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010BF RID: 4287 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010BF")]
		[Address(RVA = "0xA39B10", Offset = "0xA38F10", VA = "0x10A39B10", Slot = "24")]
		public virtual char[] GetChars(byte[] bytes)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, decodes a sequence of bytes from the specified byte array into a set of characters.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <param name="index">The index of the first byte to decode.</param>
		/// <param name="count">The number of bytes to decode.</param>
		/// <returns>A character array containing the results of decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010C0 RID: 4288 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010C0")]
		[Address(RVA = "0xA398E0", Offset = "0xA38CE0", VA = "0x10A398E0", Slot = "25")]
		public virtual char[] GetChars(byte[] bytes, int index, int count)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, decodes a sequence of bytes from the specified byte array into the specified character array.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <param name="byteIndex">The index of the first byte to decode.</param>
		/// <param name="byteCount">The number of bytes to decode.</param>
		/// <param name="chars">The character array to contain the resulting set of characters.</param>
		/// <param name="charIndex">The index at which to start writing the resulting set of characters.</param>
		/// <returns>The actual number of characters written into <paramref name="chars" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="byteIndex" /> or <paramref name="byteCount" /> or <paramref name="charIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="byteindex" /> and <paramref name="byteCount" /> do not denote a valid range in <paramref name="bytes" />.  
		/// -or-  
		/// <paramref name="charIndex" /> is not a valid index in <paramref name="chars" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="chars" /> does not have enough capacity from <paramref name="charIndex" /> to the end of the array to accommodate the resulting characters.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010C1 RID: 4289
		[Token(Token = "0x60010C1")]
		[Address(Slot = "26")]
		public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

		/// <summary>When overridden in a derived class, decodes a sequence of bytes starting at the specified byte pointer into a set of characters that are stored starting at the specified character pointer.</summary>
		/// <param name="bytes">A pointer to the first byte to decode.</param>
		/// <param name="byteCount">The number of bytes to decode.</param>
		/// <param name="chars">A pointer to the location at which to start writing the resulting set of characters.</param>
		/// <param name="charCount">The maximum number of characters to write.</param>
		/// <returns>The actual number of characters written at the location indicated by the <paramref name="chars" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="byteCount" /> or <paramref name="charCount" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="charCount" /> is less than the resulting number of characters.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010C2 RID: 4290 RVA: 0x0000D428 File Offset: 0x0000B628
		[Token(Token = "0x60010C2")]
		[Address(RVA = "0xA39960", Offset = "0xA38D60", VA = "0x10A39960", Slot = "27")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		public unsafe virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount)
		{
			return 0;
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0000D440 File Offset: 0x0000B640
		[Token(Token = "0x60010C3")]
		[Address(RVA = "0xA39AE0", Offset = "0xA38EE0", VA = "0x10A39AE0", Slot = "28")]
		internal unsafe virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder)
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, gets the code page identifier of the current <see cref="T:System.Text.Encoding" />.</summary>
		/// <returns>The code page identifier of the current <see cref="T:System.Text.Encoding" />.</returns>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0000D458 File Offset: 0x0000B658
		[Token(Token = "0x170001A9")]
		public virtual int CodePage
		{
			[Token(Token = "0x60010C4")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "29")]
			get
			{
				return 0;
			}
		}

		/// <summary>When overridden in a derived class, obtains a decoder that converts an encoded sequence of bytes into a sequence of characters.</summary>
		/// <returns>A <see cref="T:System.Text.Decoder" /> that converts an encoded sequence of bytes into a sequence of characters.</returns>
		// Token: 0x060010C5 RID: 4293 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010C5")]
		[Address(RVA = "0xA39C80", Offset = "0xA39080", VA = "0x10A39C80", Slot = "30")]
		public virtual Decoder GetDecoder()
		{
			return null;
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010C6")]
		[Address(RVA = "0xA38D70", Offset = "0xA38170", VA = "0x10A38D70")]
		private static Encoding CreateDefaultEncoding()
		{
			return null;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010C7")]
		[Address(RVA = "0x8E9E60", Offset = "0x8E9260", VA = "0x108E9E60")]
		internal void setReadOnly(bool value = true)
		{
		}

		/// <summary>Gets the default encoding for this .NET implementation.</summary>
		/// <returns>The default encoding for this .NET implementation.</returns>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001AA")]
		public static Encoding Default
		{
			[Token(Token = "0x60010C8")]
			[Address(RVA = "0xA3AFB0", Offset = "0xA3A3B0", VA = "0x10A3AFB0")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a derived class, obtains an encoder that converts a sequence of Unicode characters into an encoded sequence of bytes.</summary>
		/// <returns>A <see cref="T:System.Text.Encoder" /> that converts a sequence of Unicode characters into an encoded sequence of bytes.</returns>
		// Token: 0x060010C9 RID: 4297 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010C9")]
		[Address(RVA = "0xA39CD0", Offset = "0xA390D0", VA = "0x10A39CD0", Slot = "31")]
		public virtual Encoder GetEncoder()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, calculates the maximum number of bytes produced by encoding the specified number of characters.</summary>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <returns>The maximum number of bytes produced by encoding the specified number of characters.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charCount" /> is less than zero.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060010CA RID: 4298
		[Token(Token = "0x60010CA")]
		[Address(Slot = "32")]
		public abstract int GetMaxByteCount(int charCount);

		/// <summary>When overridden in a derived class, calculates the maximum number of characters produced by decoding the specified number of bytes.</summary>
		/// <param name="byteCount">The number of bytes to decode.</param>
		/// <returns>The maximum number of characters produced by decoding the specified number of bytes.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="byteCount" /> is less than zero.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010CB RID: 4299
		[Token(Token = "0x60010CB")]
		[Address(Slot = "33")]
		public abstract int GetMaxCharCount(int byteCount);

		/// <summary>When overridden in a derived class, decodes all the bytes in the specified byte array into a string.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <returns>A string that contains the results of decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentException">The byte array contains invalid Unicode code points.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010CC RID: 4300 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010CC")]
		[Address(RVA = "0xA3A840", Offset = "0xA39C40", VA = "0x10A3A840", Slot = "34")]
		public virtual string GetString(byte[] bytes)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, decodes a sequence of bytes from the specified byte array into a string.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <param name="index">The index of the first byte to decode.</param>
		/// <param name="count">The number of bytes to decode.</param>
		/// <returns>A string that contains the results of decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentException">The byte array contains invalid Unicode code points.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in .NET for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060010CD RID: 4301 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010CD")]
		[Address(RVA = "0xA3A8D0", Offset = "0xA39CD0", VA = "0x10A3A8D0", Slot = "35")]
		public virtual string GetString(byte[] bytes, int index, int count)
		{
			return null;
		}

		/// <summary>Gets an encoding for the UTF-16 format using the little endian byte order.</summary>
		/// <returns>An encoding for the UTF-16 format using the little endian byte order.</returns>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001AB")]
		public static Encoding Unicode
		{
			[Token(Token = "0x60010CE")]
			[Address(RVA = "0xA3B2D0", Offset = "0xA3A6D0", VA = "0x10A3B2D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an encoding for the UTF-16 format that uses the big endian byte order.</summary>
		/// <returns>An encoding object for the UTF-16 format that uses the big endian byte order.</returns>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001AC")]
		public static Encoding BigEndianUnicode
		{
			[Token(Token = "0x60010CF")]
			[Address(RVA = "0xA3AF30", Offset = "0xA3A330", VA = "0x10A3AF30")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an encoding for the UTF-7 format.</summary>
		/// <returns>An encoding for the UTF-7 format.</returns>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001AD")]
		public static Encoding UTF7
		{
			[Token(Token = "0x60010D0")]
			[Address(RVA = "0xA3B1E0", Offset = "0xA3A5E0", VA = "0x10A3B1E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an encoding for the UTF-8 format.</summary>
		/// <returns>An encoding for the UTF-8 format.</returns>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001AE")]
		public static Encoding UTF8
		{
			[Token(Token = "0x60010D1")]
			[Address(RVA = "0xA3B250", Offset = "0xA3A650", VA = "0x10A3B250")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an encoding for the UTF-32 format using the little endian byte order.</summary>
		/// <returns>An  encoding object for the UTF-32 format using the little endian byte order.</returns>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001AF")]
		public static Encoding UTF32
		{
			[Token(Token = "0x60010D2")]
			[Address(RVA = "0xA3B160", Offset = "0xA3A560", VA = "0x10A3B160")]
			get
			{
				return null;
			}
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equal to the current instance.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to compare with the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is an instance of <see cref="T:System.Text.Encoding" /> and is equal to the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060010D3 RID: 4307 RVA: 0x0000D470 File Offset: 0x0000B670
		[Token(Token = "0x60010D3")]
		[Address(RVA = "0xA39080", Offset = "0xA38480", VA = "0x10A39080", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for the current instance.</summary>
		/// <returns>The hash code for the current instance.</returns>
		// Token: 0x060010D4 RID: 4308 RVA: 0x0000D488 File Offset: 0x0000B688
		[Token(Token = "0x60010D4")]
		[Address(RVA = "0xA3A790", Offset = "0xA39B90", VA = "0x10A3A790", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010D5")]
		[Address(RVA = "0xA39180", Offset = "0xA38580", VA = "0x10A39180", Slot = "36")]
		internal virtual char[] GetBestFitUnicodeToBytesData()
		{
			return null;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60010D6")]
		[Address(RVA = "0xA39130", Offset = "0xA38530", VA = "0x10A39130", Slot = "37")]
		internal virtual char[] GetBestFitBytesToUnicodeData()
		{
			return null;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010D7")]
		[Address(RVA = "0xA3ABA0", Offset = "0xA39FA0", VA = "0x10A3ABA0")]
		internal void ThrowBytesOverflow()
		{
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010D8")]
		[Address(RVA = "0xA3AB30", Offset = "0xA39F30", VA = "0x10A3AB30")]
		internal void ThrowBytesOverflow(EncoderNLS encoder, bool nothingEncoded)
		{
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010D9")]
		[Address(RVA = "0xA3ACE0", Offset = "0xA3A0E0", VA = "0x10A3ACE0")]
		internal void ThrowCharsOverflow()
		{
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010DA")]
		[Address(RVA = "0xA3AC70", Offset = "0xA3A070", VA = "0x10A3AC70")]
		internal void ThrowCharsOverflow(DecoderNLS decoder, bool nothingDecoded)
		{
		}

		// Token: 0x040008EB RID: 2283
		[Token(Token = "0x40008EB")]
		private static Encoding defaultEncoding;

		// Token: 0x040008EC RID: 2284
		[Token(Token = "0x40008EC")]
		private static Encoding unicodeEncoding;

		// Token: 0x040008ED RID: 2285
		[Token(Token = "0x40008ED")]
		private static Encoding bigEndianUnicode;

		// Token: 0x040008EE RID: 2286
		[Token(Token = "0x40008EE")]
		private static Encoding utf7Encoding;

		// Token: 0x040008EF RID: 2287
		[Token(Token = "0x40008EF")]
		private static Encoding utf8Encoding;

		// Token: 0x040008F0 RID: 2288
		[Token(Token = "0x40008F0")]
		private static Encoding utf32Encoding;

		// Token: 0x040008F1 RID: 2289
		[Token(Token = "0x40008F1")]
		private static Encoding asciiEncoding;

		// Token: 0x040008F2 RID: 2290
		[Token(Token = "0x40008F2")]
		private static Encoding latin1Encoding;

		// Token: 0x040008F3 RID: 2291
		[Token(Token = "0x40008F3")]
		private static Hashtable encodings;

		// Token: 0x040008F4 RID: 2292
		[Token(Token = "0x40008F4")]
		private const int MIMECONTF_MAILNEWS = 1;

		// Token: 0x040008F5 RID: 2293
		[Token(Token = "0x40008F5")]
		private const int MIMECONTF_BROWSER = 2;

		// Token: 0x040008F6 RID: 2294
		[Token(Token = "0x40008F6")]
		private const int MIMECONTF_SAVABLE_MAILNEWS = 256;

		// Token: 0x040008F7 RID: 2295
		[Token(Token = "0x40008F7")]
		private const int MIMECONTF_SAVABLE_BROWSER = 512;

		// Token: 0x040008F8 RID: 2296
		[Token(Token = "0x40008F8")]
		private const int CodePageDefault = 0;

		// Token: 0x040008F9 RID: 2297
		[Token(Token = "0x40008F9")]
		private const int CodePageNoOEM = 1;

		// Token: 0x040008FA RID: 2298
		[Token(Token = "0x40008FA")]
		private const int CodePageNoMac = 2;

		// Token: 0x040008FB RID: 2299
		[Token(Token = "0x40008FB")]
		private const int CodePageNoThread = 3;

		// Token: 0x040008FC RID: 2300
		[Token(Token = "0x40008FC")]
		private const int CodePageNoSymbol = 42;

		// Token: 0x040008FD RID: 2301
		[Token(Token = "0x40008FD")]
		private const int CodePageUnicode = 1200;

		// Token: 0x040008FE RID: 2302
		[Token(Token = "0x40008FE")]
		private const int CodePageBigEndian = 1201;

		// Token: 0x040008FF RID: 2303
		[Token(Token = "0x40008FF")]
		private const int CodePageWindows1252 = 1252;

		// Token: 0x04000900 RID: 2304
		[Token(Token = "0x4000900")]
		private const int CodePageMacGB2312 = 10008;

		// Token: 0x04000901 RID: 2305
		[Token(Token = "0x4000901")]
		private const int CodePageGB2312 = 20936;

		// Token: 0x04000902 RID: 2306
		[Token(Token = "0x4000902")]
		private const int CodePageMacKorean = 10003;

		// Token: 0x04000903 RID: 2307
		[Token(Token = "0x4000903")]
		private const int CodePageDLLKorean = 20949;

		// Token: 0x04000904 RID: 2308
		[Token(Token = "0x4000904")]
		private const int ISO2022JP = 50220;

		// Token: 0x04000905 RID: 2309
		[Token(Token = "0x4000905")]
		private const int ISO2022JPESC = 50221;

		// Token: 0x04000906 RID: 2310
		[Token(Token = "0x4000906")]
		private const int ISO2022JPSISO = 50222;

		// Token: 0x04000907 RID: 2311
		[Token(Token = "0x4000907")]
		private const int ISOKorean = 50225;

		// Token: 0x04000908 RID: 2312
		[Token(Token = "0x4000908")]
		private const int ISOSimplifiedCN = 50227;

		// Token: 0x04000909 RID: 2313
		[Token(Token = "0x4000909")]
		private const int EUCJP = 51932;

		// Token: 0x0400090A RID: 2314
		[Token(Token = "0x400090A")]
		private const int ChineseHZ = 52936;

		// Token: 0x0400090B RID: 2315
		[Token(Token = "0x400090B")]
		private const int DuplicateEUCCN = 51936;

		// Token: 0x0400090C RID: 2316
		[Token(Token = "0x400090C")]
		private const int EUCCN = 936;

		// Token: 0x0400090D RID: 2317
		[Token(Token = "0x400090D")]
		private const int EUCKR = 51949;

		// Token: 0x0400090E RID: 2318
		[Token(Token = "0x400090E")]
		internal const int CodePageASCII = 20127;

		// Token: 0x0400090F RID: 2319
		[Token(Token = "0x400090F")]
		internal const int ISO_8859_1 = 28591;

		// Token: 0x04000910 RID: 2320
		[Token(Token = "0x4000910")]
		private const int ISCIIAssemese = 57006;

		// Token: 0x04000911 RID: 2321
		[Token(Token = "0x4000911")]
		private const int ISCIIBengali = 57003;

		// Token: 0x04000912 RID: 2322
		[Token(Token = "0x4000912")]
		private const int ISCIIDevanagari = 57002;

		// Token: 0x04000913 RID: 2323
		[Token(Token = "0x4000913")]
		private const int ISCIIGujarathi = 57010;

		// Token: 0x04000914 RID: 2324
		[Token(Token = "0x4000914")]
		private const int ISCIIKannada = 57008;

		// Token: 0x04000915 RID: 2325
		[Token(Token = "0x4000915")]
		private const int ISCIIMalayalam = 57009;

		// Token: 0x04000916 RID: 2326
		[Token(Token = "0x4000916")]
		private const int ISCIIOriya = 57007;

		// Token: 0x04000917 RID: 2327
		[Token(Token = "0x4000917")]
		private const int ISCIIPanjabi = 57011;

		// Token: 0x04000918 RID: 2328
		[Token(Token = "0x4000918")]
		private const int ISCIITamil = 57004;

		// Token: 0x04000919 RID: 2329
		[Token(Token = "0x4000919")]
		private const int ISCIITelugu = 57005;

		// Token: 0x0400091A RID: 2330
		[Token(Token = "0x400091A")]
		private const int GB18030 = 54936;

		// Token: 0x0400091B RID: 2331
		[Token(Token = "0x400091B")]
		private const int ISO_8859_8I = 38598;

		// Token: 0x0400091C RID: 2332
		[Token(Token = "0x400091C")]
		private const int ISO_8859_8_Visual = 28598;

		// Token: 0x0400091D RID: 2333
		[Token(Token = "0x400091D")]
		private const int ENC50229 = 50229;

		// Token: 0x0400091E RID: 2334
		[Token(Token = "0x400091E")]
		private const int CodePageUTF7 = 65000;

		// Token: 0x0400091F RID: 2335
		[Token(Token = "0x400091F")]
		private const int CodePageUTF8 = 65001;

		// Token: 0x04000920 RID: 2336
		[Token(Token = "0x4000920")]
		private const int CodePageUTF32 = 12000;

		// Token: 0x04000921 RID: 2337
		[Token(Token = "0x4000921")]
		private const int CodePageUTF32BE = 12001;

		// Token: 0x04000922 RID: 2338
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000922")]
		internal int m_codePage;

		// Token: 0x04000923 RID: 2339
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000923")]
		internal CodePageDataItem dataItem;

		// Token: 0x04000924 RID: 2340
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000924")]
		[NonSerialized]
		internal bool m_deserializedFromEverett;

		// Token: 0x04000925 RID: 2341
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4000925")]
		[OptionalField]
		private bool m_isReadOnly;

		// Token: 0x04000926 RID: 2342
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000926")]
		[OptionalField]
		internal EncoderFallback encoderFallback;

		// Token: 0x04000927 RID: 2343
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000927")]
		[OptionalField]
		internal DecoderFallback decoderFallback;

		// Token: 0x04000928 RID: 2344
		[Token(Token = "0x4000928")]
		private static object s_InternalSyncObject;

		// Token: 0x020001CC RID: 460
		[Token(Token = "0x20001CC")]
		[Serializable]
		internal class DefaultEncoder : Encoder, ISerializable, IObjectReference
		{
			// Token: 0x060010DB RID: 4315 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010DB")]
			[Address(RVA = "0xB87380", Offset = "0xB86780", VA = "0x10B87380")]
			public DefaultEncoder(Encoding encoding)
			{
			}

			// Token: 0x060010DC RID: 4316 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010DC")]
			[Address(RVA = "0xB875A0", Offset = "0xB869A0", VA = "0x10B875A0")]
			internal DefaultEncoder(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060010DD RID: 4317 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60010DD")]
			[Address(RVA = "0xB87490", Offset = "0xB86890", VA = "0x10B87490", Slot = "12")]
			public object GetRealObject(StreamingContext context)
			{
				return null;
			}

			// Token: 0x060010DE RID: 4318 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010DE")]
			[Address(RVA = "0xB87530", Offset = "0xB86930", VA = "0x10B87530", Slot = "11")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060010DF RID: 4319 RVA: 0x0000D4A0 File Offset: 0x0000B6A0
			[Token(Token = "0x60010DF")]
			[Address(RVA = "0xB873A0", Offset = "0xB867A0", VA = "0x10B873A0", Slot = "5")]
			public override int GetByteCount(char[] chars, int index, int count, bool flush)
			{
				return 0;
			}

			// Token: 0x060010E0 RID: 4320 RVA: 0x0000D4B8 File Offset: 0x0000B6B8
			[Token(Token = "0x60010E0")]
			[Address(RVA = "0xB873E0", Offset = "0xB867E0", VA = "0x10B873E0", Slot = "6")]
			public unsafe override int GetByteCount(char* chars, int count, bool flush)
			{
				return 0;
			}

			// Token: 0x060010E1 RID: 4321 RVA: 0x0000D4D0 File Offset: 0x0000B6D0
			[Token(Token = "0x60010E1")]
			[Address(RVA = "0xB87410", Offset = "0xB86810", VA = "0x10B87410", Slot = "7")]
			public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush)
			{
				return 0;
			}

			// Token: 0x060010E2 RID: 4322 RVA: 0x0000D4E8 File Offset: 0x0000B6E8
			[Token(Token = "0x60010E2")]
			[Address(RVA = "0xB87450", Offset = "0xB86850", VA = "0x10B87450", Slot = "8")]
			public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush)
			{
				return 0;
			}

			// Token: 0x04000929 RID: 2345
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000929")]
			private Encoding m_encoding;

			// Token: 0x0400092A RID: 2346
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400092A")]
			[NonSerialized]
			private bool m_hasInitializedEncoding;

			// Token: 0x0400092B RID: 2347
			[FieldOffset(Offset = "0x16")]
			[Token(Token = "0x400092B")]
			[NonSerialized]
			internal char charLeftOver;
		}

		// Token: 0x020001CD RID: 461
		[Token(Token = "0x20001CD")]
		[Serializable]
		internal class DefaultDecoder : Decoder, ISerializable, IObjectReference
		{
			// Token: 0x060010E3 RID: 4323 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010E3")]
			[Address(RVA = "0xB87380", Offset = "0xB86780", VA = "0x10B87380")]
			public DefaultDecoder(Encoding encoding)
			{
			}

			// Token: 0x060010E4 RID: 4324 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010E4")]
			[Address(RVA = "0xB87180", Offset = "0xB86580", VA = "0x10B87180")]
			internal DefaultDecoder(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060010E5 RID: 4325 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60010E5")]
			[Address(RVA = "0xB870C0", Offset = "0xB864C0", VA = "0x10B870C0", Slot = "14")]
			public object GetRealObject(StreamingContext context)
			{
				return null;
			}

			// Token: 0x060010E6 RID: 4326 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010E6")]
			[Address(RVA = "0xB87110", Offset = "0xB86510", VA = "0x10B87110", Slot = "13")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060010E7 RID: 4327 RVA: 0x0000D500 File Offset: 0x0000B700
			[Token(Token = "0x60010E7")]
			[Address(RVA = "0x37BFF0", Offset = "0x37B3F0", VA = "0x1037BFF0", Slot = "5")]
			public override int GetCharCount(byte[] bytes, int index, int count)
			{
				return 0;
			}

			// Token: 0x060010E8 RID: 4328 RVA: 0x0000D518 File Offset: 0x0000B718
			[Token(Token = "0x60010E8")]
			[Address(RVA = "0xB87000", Offset = "0xB86400", VA = "0x10B87000", Slot = "6")]
			public override int GetCharCount(byte[] bytes, int index, int count, bool flush)
			{
				return 0;
			}

			// Token: 0x060010E9 RID: 4329 RVA: 0x0000D530 File Offset: 0x0000B730
			[Token(Token = "0x60010E9")]
			[Address(RVA = "0xB86FD0", Offset = "0xB863D0", VA = "0x10B86FD0", Slot = "7")]
			public unsafe override int GetCharCount(byte* bytes, int count, bool flush)
			{
				return 0;
			}

			// Token: 0x060010EA RID: 4330 RVA: 0x0000D548 File Offset: 0x0000B748
			[Token(Token = "0x60010EA")]
			[Address(RVA = "0xA35820", Offset = "0xA34C20", VA = "0x10A35820", Slot = "8")]
			public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
			{
				return 0;
			}

			// Token: 0x060010EB RID: 4331 RVA: 0x0000D560 File Offset: 0x0000B760
			[Token(Token = "0x60010EB")]
			[Address(RVA = "0xB87080", Offset = "0xB86480", VA = "0x10B87080", Slot = "9")]
			public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush)
			{
				return 0;
			}

			// Token: 0x060010EC RID: 4332 RVA: 0x0000D578 File Offset: 0x0000B778
			[Token(Token = "0x60010EC")]
			[Address(RVA = "0xB87040", Offset = "0xB86440", VA = "0x10B87040", Slot = "10")]
			public unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush)
			{
				return 0;
			}

			// Token: 0x0400092C RID: 2348
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400092C")]
			private Encoding m_encoding;

			// Token: 0x0400092D RID: 2349
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400092D")]
			[NonSerialized]
			private bool m_hasInitializedEncoding;
		}

		// Token: 0x020001CE RID: 462
		[Token(Token = "0x20001CE")]
		internal class EncodingCharBuffer
		{
			// Token: 0x060010ED RID: 4333 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010ED")]
			[Address(RVA = "0xB88160", Offset = "0xB87560", VA = "0x10B88160")]
			internal unsafe EncodingCharBuffer(Encoding enc, DecoderNLS decoder, char* charStart, int charCount, byte* byteStart, int byteCount)
			{
			}

			// Token: 0x060010EE RID: 4334 RVA: 0x0000D590 File Offset: 0x0000B790
			[Token(Token = "0x60010EE")]
			[Address(RVA = "0xB87E90", Offset = "0xB87290", VA = "0x10B87E90")]
			internal bool AddChar(char ch, int numBytes)
			{
				return default(bool);
			}

			// Token: 0x060010EF RID: 4335 RVA: 0x0000D5A8 File Offset: 0x0000B7A8
			[Token(Token = "0x60010EF")]
			[Address(RVA = "0xB87EF0", Offset = "0xB872F0", VA = "0x10B87EF0")]
			internal bool AddChar(char ch)
			{
				return default(bool);
			}

			// Token: 0x060010F0 RID: 4336 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010F0")]
			[Address(RVA = "0x942430", Offset = "0x941830", VA = "0x10942430")]
			internal void AdjustBytes(int count)
			{
			}

			// Token: 0x170001B0 RID: 432
			// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0000D5C0 File Offset: 0x0000B7C0
			[Token(Token = "0x170001B0")]
			internal bool MoreData
			{
				[Token(Token = "0x60010F1")]
				[Address(RVA = "0xB88210", Offset = "0xB87610", VA = "0x10B88210")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x060010F2 RID: 4338 RVA: 0x0000D5D8 File Offset: 0x0000B7D8
			[Token(Token = "0x60010F2")]
			[Address(RVA = "0xB88140", Offset = "0xB87540", VA = "0x10B88140")]
			internal byte GetNextByte()
			{
				return 0;
			}

			// Token: 0x170001B1 RID: 433
			// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0000D5F0 File Offset: 0x0000B7F0
			[Token(Token = "0x170001B1")]
			internal int BytesUsed
			{
				[Token(Token = "0x60010F3")]
				[Address(RVA = "0xB88200", Offset = "0xB87600", VA = "0x10B88200")]
				get
				{
					return 0;
				}
			}

			// Token: 0x060010F4 RID: 4340 RVA: 0x0000D608 File Offset: 0x0000B808
			[Token(Token = "0x60010F4")]
			[Address(RVA = "0xB88020", Offset = "0xB87420", VA = "0x10B88020")]
			internal bool Fallback(byte fallbackByte)
			{
				return default(bool);
			}

			// Token: 0x060010F5 RID: 4341 RVA: 0x0000D620 File Offset: 0x0000B820
			[Token(Token = "0x60010F5")]
			[Address(RVA = "0xB87F50", Offset = "0xB87350", VA = "0x10B87F50")]
			internal bool Fallback(byte[] byteBuffer)
			{
				return default(bool);
			}

			// Token: 0x170001B2 RID: 434
			// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0000D638 File Offset: 0x0000B838
			[Token(Token = "0x170001B2")]
			internal int Count
			{
				[Token(Token = "0x60010F6")]
				[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
				get
				{
					return 0;
				}
			}

			// Token: 0x0400092E RID: 2350
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400092E")]
			private unsafe char* chars;

			// Token: 0x0400092F RID: 2351
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400092F")]
			private unsafe char* charStart;

			// Token: 0x04000930 RID: 2352
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000930")]
			private unsafe char* charEnd;

			// Token: 0x04000931 RID: 2353
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000931")]
			private int charCountResult;

			// Token: 0x04000932 RID: 2354
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000932")]
			private Encoding enc;

			// Token: 0x04000933 RID: 2355
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000933")]
			private DecoderNLS decoder;

			// Token: 0x04000934 RID: 2356
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000934")]
			private unsafe byte* byteStart;

			// Token: 0x04000935 RID: 2357
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000935")]
			private unsafe byte* byteEnd;

			// Token: 0x04000936 RID: 2358
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000936")]
			private unsafe byte* bytes;

			// Token: 0x04000937 RID: 2359
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000937")]
			private DecoderFallbackBuffer fallbackBuffer;
		}

		// Token: 0x020001CF RID: 463
		[Token(Token = "0x20001CF")]
		internal class EncodingByteBuffer
		{
			// Token: 0x060010F7 RID: 4343 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010F7")]
			[Address(RVA = "0xB87C50", Offset = "0xB87050", VA = "0x10B87C50")]
			internal unsafe EncodingByteBuffer(Encoding inEncoding, EncoderNLS inEncoder, byte* inByteStart, int inByteCount, char* inCharStart, int inCharCount)
			{
			}

			// Token: 0x060010F8 RID: 4344 RVA: 0x0000D650 File Offset: 0x0000B850
			[Token(Token = "0x60010F8")]
			[Address(RVA = "0xB87B10", Offset = "0xB86F10", VA = "0x10B87B10")]
			internal bool AddByte(byte b, int moreBytesExpected)
			{
				return default(bool);
			}

			// Token: 0x060010F9 RID: 4345 RVA: 0x0000D668 File Offset: 0x0000B868
			[Token(Token = "0x60010F9")]
			[Address(RVA = "0xB87A80", Offset = "0xB86E80", VA = "0x10B87A80")]
			internal bool AddByte(byte b1)
			{
				return default(bool);
			}

			// Token: 0x060010FA RID: 4346 RVA: 0x0000D680 File Offset: 0x0000B880
			[Token(Token = "0x60010FA")]
			[Address(RVA = "0xB87AA0", Offset = "0xB86EA0", VA = "0x10B87AA0")]
			internal bool AddByte(byte b1, byte b2)
			{
				return default(bool);
			}

			// Token: 0x060010FB RID: 4347 RVA: 0x0000D698 File Offset: 0x0000B898
			[Token(Token = "0x60010FB")]
			[Address(RVA = "0xB87AD0", Offset = "0xB86ED0", VA = "0x10B87AD0")]
			internal bool AddByte(byte b1, byte b2, int moreBytesExpected)
			{
				return default(bool);
			}

			// Token: 0x060010FC RID: 4348 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60010FC")]
			[Address(RVA = "0xB87BE0", Offset = "0xB86FE0", VA = "0x10B87BE0")]
			internal void MovePrevious(bool bThrow)
			{
			}

			// Token: 0x170001B3 RID: 435
			// (get) Token: 0x060010FD RID: 4349 RVA: 0x0000D6B0 File Offset: 0x0000B8B0
			[Token(Token = "0x170001B3")]
			internal bool MoreData
			{
				[Token(Token = "0x60010FD")]
				[Address(RVA = "0xB87E50", Offset = "0xB87250", VA = "0x10B87E50")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x060010FE RID: 4350 RVA: 0x0000D6C8 File Offset: 0x0000B8C8
			[Token(Token = "0x60010FE")]
			[Address(RVA = "0xB87BA0", Offset = "0xB86FA0", VA = "0x10B87BA0")]
			internal char GetNextChar()
			{
				return '\0';
			}

			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x060010FF RID: 4351 RVA: 0x0000D6E0 File Offset: 0x0000B8E0
			[Token(Token = "0x170001B4")]
			internal int CharsUsed
			{
				[Token(Token = "0x60010FF")]
				[Address(RVA = "0xB87E30", Offset = "0xB87230", VA = "0x10B87E30")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x06001100 RID: 4352 RVA: 0x0000D6F8 File Offset: 0x0000B8F8
			[Token(Token = "0x170001B5")]
			internal int Count
			{
				[Token(Token = "0x6001100")]
				[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
				get
				{
					return 0;
				}
			}

			// Token: 0x04000938 RID: 2360
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000938")]
			private unsafe byte* bytes;

			// Token: 0x04000939 RID: 2361
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000939")]
			private unsafe byte* byteStart;

			// Token: 0x0400093A RID: 2362
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400093A")]
			private unsafe byte* byteEnd;

			// Token: 0x0400093B RID: 2363
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400093B")]
			private unsafe char* chars;

			// Token: 0x0400093C RID: 2364
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400093C")]
			private unsafe char* charStart;

			// Token: 0x0400093D RID: 2365
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400093D")]
			private unsafe char* charEnd;

			// Token: 0x0400093E RID: 2366
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400093E")]
			private int byteCountResult;

			// Token: 0x0400093F RID: 2367
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x400093F")]
			private Encoding enc;

			// Token: 0x04000940 RID: 2368
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000940")]
			private EncoderNLS encoder;

			// Token: 0x04000941 RID: 2369
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000941")]
			internal EncoderFallbackBuffer fallbackBuffer;
		}
	}
}
