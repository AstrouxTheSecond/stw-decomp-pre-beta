using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Performs a cryptographic transformation of data using the Rijndael algorithm. This class cannot be inherited.</summary>
	// Token: 0x020003BE RID: 958
	[Token(Token = "0x20003BE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class RijndaelManagedTransform : ICryptoTransform, IDisposable
	{
		// Token: 0x06001F6C RID: 8044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F6C")]
		[Address(RVA = "0xAB17E0", Offset = "0xAB0BE0", VA = "0x10AB17E0")]
		internal RijndaelManagedTransform(byte[] rgbKey, CipherMode mode, byte[] rgbIV, int blockSize, int feedbackSize, PaddingMode PaddingValue, RijndaelManagedTransformMode transformMode)
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Security.Cryptography.RijndaelManagedTransform" /> class.</summary>
		// Token: 0x06001F6D RID: 8045 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F6D")]
		[Address(RVA = "0xAAFE70", Offset = "0xAAF270", VA = "0x10AAFE70", Slot = "9")]
		public void Dispose()
		{
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F6E")]
		[Address(RVA = "0xAAFF30", Offset = "0xAAF330", VA = "0x10AAFF30")]
		private void Dispose(bool disposing)
		{
		}

		/// <summary>Gets the input block size.</summary>
		/// <returns>The size of the input data blocks in bytes.</returns>
		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x000139E0 File Offset: 0x00011BE0
		[Token(Token = "0x1700044E")]
		public int InputBlockSize
		{
			[Token(Token = "0x6001F6F")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "4")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the output block size.</summary>
		/// <returns>The size of the output data blocks in bytes.</returns>
		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x000139F8 File Offset: 0x00011BF8
		[Token(Token = "0x1700044F")]
		public int OutputBlockSize
		{
			[Token(Token = "0x6001F70")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value indicating whether multiple blocks can be transformed.</summary>
		/// <returns>
		///   <see langword="true" /> if multiple blocks can be transformed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001F71 RID: 8049 RVA: 0x00013A10 File Offset: 0x00011C10
		[Token(Token = "0x17000450")]
		public bool CanTransformMultipleBlocks
		{
			[Token(Token = "0x6001F71")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Computes the transformation for the specified region of the input byte array and copies the resulting transformation to the specified region of the output byte array.</summary>
		/// <param name="inputBuffer">The input to perform the operation on.</param>
		/// <param name="inputOffset">The offset into the input byte array to begin using data from.</param>
		/// <param name="inputCount">The number of bytes in the input byte array to use as data.</param>
		/// <param name="outputBuffer">The output to write the data to.</param>
		/// <param name="outputOffset">The offset into the output byte array to begin writing data from.</param>
		/// <returns>The number of bytes written.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="inputBuffer" /> parameter is <see langword="null" />.  
		///  -or-  
		///  The <paramref name="outputBuffer" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The length of the input buffer is less than the sum of the input offset and the input count.  
		///  -or-  
		///  The value of the <paramref name="inputCount" /> parameter is less than or equal to 0.  
		///  -or-  
		///  The value of the <paramref name="inputCount" /> parameter is greater than the length of the <paramref name="inputBuffer" /> parameter.  
		///  -or-  
		///  The length of the <paramref name="inputCount" /> parameter is not evenly devisable by input block size.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of the <paramref name="inputOffset" /> parameter is negative.</exception>
		// Token: 0x06001F72 RID: 8050 RVA: 0x00013A28 File Offset: 0x00011C28
		[Token(Token = "0x6001F72")]
		[Address(RVA = "0xAB11E0", Offset = "0xAB05E0", VA = "0x10AB11E0", Slot = "7")]
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			return 0;
		}

		/// <summary>Computes the transformation for the specified region of the specified byte array.</summary>
		/// <param name="inputBuffer">The input to perform the operation on.</param>
		/// <param name="inputOffset">The offset into the byte array to begin using data from.</param>
		/// <param name="inputCount">The number of bytes in the byte array to use as data.</param>
		/// <returns>The computed transformation.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="inputBuffer" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The value of the <paramref name="inputCount" /> parameter is less than 0.  
		///  -or-  
		///  The value of the <paramref name="inputCount" /> parameter is grater than the length of <paramref name="inputBuffer" /> parameter.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of the <paramref name="inputOffset" /> parameter is negative.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The length of the <paramref name="inputCount" /> parameter is not evenly devisable by input block size.</exception>
		// Token: 0x06001F73 RID: 8051 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F73")]
		[Address(RVA = "0xAB1450", Offset = "0xAB0850", VA = "0x10AB1450", Slot = "8")]
		public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			return null;
		}

		/// <summary>Resets the internal state of <see cref="T:System.Security.Cryptography.RijndaelManagedTransform" /> so it can be used again to do a different encryption or decryption.</summary>
		// Token: 0x06001F74 RID: 8052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F74")]
		[Address(RVA = "0xAB1090", Offset = "0xAB0490", VA = "0x10AB1090")]
		public void Reset()
		{
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x00013A40 File Offset: 0x00011C40
		[Token(Token = "0x6001F75")]
		[Address(RVA = "0xAB01B0", Offset = "0xAAF5B0", VA = "0x10AB01B0")]
		private int EncryptData(byte[] inputBuffer, int inputOffset, int inputCount, ref byte[] outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast)
		{
			return 0;
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x00013A58 File Offset: 0x00011C58
		[Token(Token = "0x6001F76")]
		[Address(RVA = "0xAAF510", Offset = "0xAAE910", VA = "0x10AAF510")]
		private int DecryptData(byte[] inputBuffer, int inputOffset, int inputCount, ref byte[] outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast)
		{
			return 0;
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F77")]
		[Address(RVA = "0xAB0000", Offset = "0xAAF400", VA = "0x10AB0000")]
		private unsafe void Enc(int* encryptindex, int* encryptKeyExpansion, int* T, int* TF, int* work, int* temp)
		{
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F78")]
		[Address(RVA = "0xAAF340", Offset = "0xAAE740", VA = "0x10AAF340")]
		private unsafe void Dec(int* decryptindex, int* decryptKeyExpansion, int* iT, int* iTF, int* work, int* temp)
		{
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F79")]
		[Address(RVA = "0xAB0B30", Offset = "0xAAFF30", VA = "0x10AB0B30")]
		private void GenerateKeyExpansion(byte[] rgbKey)
		{
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x00013A70 File Offset: 0x00011C70
		[Token(Token = "0x6001F7A")]
		[Address(RVA = "0xAB1D20", Offset = "0xAB1120", VA = "0x10AB1D20")]
		private static int rot1(int val)
		{
			return 0;
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x00013A88 File Offset: 0x00011C88
		[Token(Token = "0x6001F7B")]
		[Address(RVA = "0xAB1D40", Offset = "0xAB1140", VA = "0x10AB1D40")]
		private static int rot2(int val)
		{
			return 0;
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x00013AA0 File Offset: 0x00011CA0
		[Token(Token = "0x6001F7C")]
		[Address(RVA = "0xAB1D60", Offset = "0xAB1160", VA = "0x10AB1D60")]
		private static int rot3(int val)
		{
			return 0;
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x00013AB8 File Offset: 0x00011CB8
		[Token(Token = "0x6001F7D")]
		[Address(RVA = "0xAB10F0", Offset = "0xAB04F0", VA = "0x10AB10F0")]
		private static int SubWord(int a)
		{
			return 0;
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x00013AD0 File Offset: 0x00011CD0
		[Token(Token = "0x6001F7E")]
		[Address(RVA = "0xAB1060", Offset = "0xAB0460", VA = "0x10AB1060")]
		private static int MulX(int x)
		{
			return 0;
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001F7F")]
		[Address(RVA = "0xAB16B0", Offset = "0xAB0AB0", VA = "0x10AB16B0")]
		static RijndaelManagedTransform()
		{
		}

		// Token: 0x040011E6 RID: 4582
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40011E6")]
		private CipherMode m_cipherMode;

		// Token: 0x040011E7 RID: 4583
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40011E7")]
		private PaddingMode m_paddingValue;

		// Token: 0x040011E8 RID: 4584
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011E8")]
		private RijndaelManagedTransformMode m_transformMode;

		// Token: 0x040011E9 RID: 4585
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40011E9")]
		private int m_blockSizeBits;

		// Token: 0x040011EA RID: 4586
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011EA")]
		private int m_blockSizeBytes;

		// Token: 0x040011EB RID: 4587
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40011EB")]
		private int m_inputBlockSize;

		// Token: 0x040011EC RID: 4588
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011EC")]
		private int m_outputBlockSize;

		// Token: 0x040011ED RID: 4589
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40011ED")]
		private int[] m_encryptKeyExpansion;

		// Token: 0x040011EE RID: 4590
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40011EE")]
		private int[] m_decryptKeyExpansion;

		// Token: 0x040011EF RID: 4591
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40011EF")]
		private int m_Nr;

		// Token: 0x040011F0 RID: 4592
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40011F0")]
		private int m_Nb;

		// Token: 0x040011F1 RID: 4593
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40011F1")]
		private int m_Nk;

		// Token: 0x040011F2 RID: 4594
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40011F2")]
		private int[] m_encryptindex;

		// Token: 0x040011F3 RID: 4595
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40011F3")]
		private int[] m_decryptindex;

		// Token: 0x040011F4 RID: 4596
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40011F4")]
		private int[] m_IV;

		// Token: 0x040011F5 RID: 4597
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40011F5")]
		private int[] m_lastBlockBuffer;

		// Token: 0x040011F6 RID: 4598
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40011F6")]
		private byte[] m_depadBuffer;

		// Token: 0x040011F7 RID: 4599
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40011F7")]
		private byte[] m_shiftRegister;

		// Token: 0x040011F8 RID: 4600
		[Token(Token = "0x40011F8")]
		private static readonly byte[] s_Sbox;

		// Token: 0x040011F9 RID: 4601
		[Token(Token = "0x40011F9")]
		private static readonly int[] s_Rcon;

		// Token: 0x040011FA RID: 4602
		[Token(Token = "0x40011FA")]
		private static readonly int[] s_T;

		// Token: 0x040011FB RID: 4603
		[Token(Token = "0x40011FB")]
		private static readonly int[] s_TF;

		// Token: 0x040011FC RID: 4604
		[Token(Token = "0x40011FC")]
		private static readonly int[] s_iT;

		// Token: 0x040011FD RID: 4605
		[Token(Token = "0x40011FD")]
		private static readonly int[] s_iTF;
	}
}
