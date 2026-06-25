using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the base class from which all implementations of cryptographic hash algorithms must derive.</summary>
	// Token: 0x020003AB RID: 939
	[Token(Token = "0x20003AB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class HashAlgorithm : IDisposable, ICryptoTransform
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HashAlgorithm" /> class.</summary>
		// Token: 0x06001F07 RID: 7943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F07")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected HashAlgorithm()
		{
		}

		/// <summary>Gets the size, in bits, of the computed hash code.</summary>
		/// <returns>The size, in bits, of the computed hash code.</returns>
		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001F08 RID: 7944 RVA: 0x00013830 File Offset: 0x00011A30
		[Token(Token = "0x17000438")]
		public virtual int HashSize
		{
			[Token(Token = "0x6001F08")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "10")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the value of the computed hash code.</summary>
		/// <returns>The current value of the computed hash code.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicUnexpectedOperationException">
		///   <see cref="F:System.Security.Cryptography.HashAlgorithm.HashValue" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed.</exception>
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001F09 RID: 7945 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000439")]
		public virtual byte[] Hash
		{
			[Token(Token = "0x6001F09")]
			[Address(RVA = "0x9CACB0", Offset = "0x9CA0B0", VA = "0x109CACB0", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Computes the hash value for the specified <see cref="T:System.IO.Stream" /> object.</summary>
		/// <param name="inputStream">The input to compute the hash code for.</param>
		/// <returns>The computed hash code.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed.</exception>
		// Token: 0x06001F0A RID: 7946 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F0A")]
		[Address(RVA = "0x9CA5A0", Offset = "0x9C99A0", VA = "0x109CA5A0")]
		public byte[] ComputeHash(Stream inputStream)
		{
			return null;
		}

		/// <summary>Computes the hash value for the specified byte array.</summary>
		/// <param name="buffer">The input to compute the hash code for.</param>
		/// <returns>The computed hash code.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed.</exception>
		// Token: 0x06001F0B RID: 7947 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F0B")]
		[Address(RVA = "0x9CA490", Offset = "0x9C9890", VA = "0x109CA490")]
		public byte[] ComputeHash(byte[] buffer)
		{
			return null;
		}

		/// <summary>Computes the hash value for the specified region of the specified byte array.</summary>
		/// <param name="buffer">The input to compute the hash code for.</param>
		/// <param name="offset">The offset into the byte array from which to begin using data.</param>
		/// <param name="count">The number of bytes in the array to use as data.</param>
		/// <returns>The computed hash code.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="count" /> is an invalid value.  
		/// -or-  
		/// <paramref name="buffer" /> length is invalid.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is out of range. This parameter requires a non-negative number.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed.</exception>
		// Token: 0x06001F0C RID: 7948 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F0C")]
		[Address(RVA = "0x9CA6D0", Offset = "0x9C9AD0", VA = "0x109CA6D0")]
		public byte[] ComputeHash(byte[] buffer, int offset, int count)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, gets the input block size.</summary>
		/// <returns>The input block size.</returns>
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001F0D RID: 7949 RVA: 0x00013848 File Offset: 0x00011A48
		[Token(Token = "0x1700043A")]
		public virtual int InputBlockSize
		{
			[Token(Token = "0x6001F0D")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "12")]
			get
			{
				return 0;
			}
		}

		/// <summary>When overridden in a derived class, gets the output block size.</summary>
		/// <returns>The output block size.</returns>
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001F0E RID: 7950 RVA: 0x00013860 File Offset: 0x00011A60
		[Token(Token = "0x1700043B")]
		public virtual int OutputBlockSize
		{
			[Token(Token = "0x6001F0E")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "13")]
			get
			{
				return 0;
			}
		}

		/// <summary>When overridden in a derived class, gets a value indicating whether multiple blocks can be transformed.</summary>
		/// <returns>
		///   <see langword="true" /> if multiple blocks can be transformed; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001F0F RID: 7951 RVA: 0x00013878 File Offset: 0x00011A78
		[Token(Token = "0x1700043C")]
		public virtual bool CanTransformMultipleBlocks
		{
			[Token(Token = "0x6001F0F")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Computes the hash value for the specified region of the input byte array and copies the specified region of the input byte array to the specified region of the output byte array.</summary>
		/// <param name="inputBuffer">The input to compute the hash code for.</param>
		/// <param name="inputOffset">The offset into the input byte array from which to begin using data.</param>
		/// <param name="inputCount">The number of bytes in the input byte array to use as data.</param>
		/// <param name="outputBuffer">A copy of the part of the input array used to compute the hash code.</param>
		/// <param name="outputOffset">The offset into the output byte array from which to begin writing data.</param>
		/// <returns>The number of bytes written.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="inputCount" /> uses an invalid value.  
		/// -or-  
		/// <paramref name="inputBuffer" /> has an invalid length.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="inputBuffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="inputOffset" /> is out of range. This parameter requires a non-negative number.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed.</exception>
		// Token: 0x06001F10 RID: 7952 RVA: 0x00013890 File Offset: 0x00011A90
		[Token(Token = "0x6001F10")]
		[Address(RVA = "0x9CA940", Offset = "0x9C9D40", VA = "0x109CA940", Slot = "8")]
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			return 0;
		}

		/// <summary>Computes the hash value for the specified region of the specified byte array.</summary>
		/// <param name="inputBuffer">The input to compute the hash code for.</param>
		/// <param name="inputOffset">The offset into the byte array from which to begin using data.</param>
		/// <param name="inputCount">The number of bytes in the byte array to use as data.</param>
		/// <returns>An array that is a copy of the part of the input that is hashed.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="inputCount" /> uses an invalid value.  
		/// -or-  
		/// <paramref name="inputBuffer" /> has an invalid offset length.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="inputBuffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="inputOffset" /> is out of range. This parameter requires a non-negative number.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The object has already been disposed.</exception>
		// Token: 0x06001F11 RID: 7953 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F11")]
		[Address(RVA = "0x9CAAD0", Offset = "0x9C9ED0", VA = "0x109CAAD0", Slot = "9")]
		public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			return null;
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Security.Cryptography.HashAlgorithm" /> class.</summary>
		// Token: 0x06001F12 RID: 7954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F12")]
		[Address(RVA = "0x9CA8D0", Offset = "0x9C9CD0", VA = "0x109CA8D0", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Security.Cryptography.HashAlgorithm" /> class.</summary>
		// Token: 0x06001F13 RID: 7955 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F13")]
		[Address(RVA = "0x9CA450", Offset = "0x9C9850", VA = "0x109CA450")]
		public void Clear()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Security.Cryptography.HashAlgorithm" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001F14 RID: 7956 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F14")]
		[Address(RVA = "0x9CA890", Offset = "0x9C9C90", VA = "0x109CA890", Slot = "15")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Initializes an implementation of the <see cref="T:System.Security.Cryptography.HashAlgorithm" /> class.</summary>
		// Token: 0x06001F15 RID: 7957
		[Token(Token = "0x6001F15")]
		[Address(Slot = "16")]
		public abstract void Initialize();

		/// <summary>When overridden in a derived class, routes data written to the object into the hash algorithm for computing the hash.</summary>
		/// <param name="array">The input to compute the hash code for.</param>
		/// <param name="ibStart">The offset into the byte array from which to begin using data.</param>
		/// <param name="cbSize">The number of bytes in the byte array to use as data.</param>
		// Token: 0x06001F16 RID: 7958
		[Token(Token = "0x6001F16")]
		[Address(Slot = "17")]
		protected abstract void HashCore(byte[] array, int ibStart, int cbSize);

		/// <summary>When overridden in a derived class, finalizes the hash computation after the last data is processed by the cryptographic stream object.</summary>
		/// <returns>The computed hash code.</returns>
		// Token: 0x06001F17 RID: 7959
		[Token(Token = "0x6001F17")]
		[Address(Slot = "18")]
		protected abstract byte[] HashFinal();

		/// <summary>Represents the size, in bits, of the computed hash code.</summary>
		// Token: 0x040011C5 RID: 4549
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40011C5")]
		protected int HashSizeValue;

		/// <summary>Represents the value of the computed hash code.</summary>
		// Token: 0x040011C6 RID: 4550
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40011C6")]
		protected internal byte[] HashValue;

		/// <summary>Represents the state of the hash computation.</summary>
		// Token: 0x040011C7 RID: 4551
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011C7")]
		protected int State;

		// Token: 0x040011C8 RID: 4552
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40011C8")]
		private bool m_bDisposed;
	}
}
