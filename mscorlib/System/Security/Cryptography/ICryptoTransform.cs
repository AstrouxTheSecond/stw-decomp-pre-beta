using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Defines the basic operations of cryptographic transformations.</summary>
	// Token: 0x020003B3 RID: 947
	[Token(Token = "0x20003B3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ICryptoTransform : IDisposable
	{
		/// <summary>Gets the input block size.</summary>
		/// <returns>The size of the input data blocks in bytes.</returns>
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001F33 RID: 7987
		[Token(Token = "0x17000441")]
		int InputBlockSize { [Token(Token = "0x6001F33")] [Address(Slot = "0")] get; }

		/// <summary>Gets the output block size.</summary>
		/// <returns>The size of the output data blocks in bytes.</returns>
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001F34 RID: 7988
		[Token(Token = "0x17000442")]
		int OutputBlockSize { [Token(Token = "0x6001F34")] [Address(Slot = "1")] get; }

		/// <summary>Gets a value indicating whether multiple blocks can be transformed.</summary>
		/// <returns>
		///   <see langword="true" /> if multiple blocks can be transformed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001F35 RID: 7989
		[Token(Token = "0x17000443")]
		bool CanTransformMultipleBlocks { [Token(Token = "0x6001F35")] [Address(Slot = "2")] get; }

		/// <summary>Transforms the specified region of the input byte array and copies the resulting transform to the specified region of the output byte array.</summary>
		/// <param name="inputBuffer">The input for which to compute the transform.</param>
		/// <param name="inputOffset">The offset into the input byte array from which to begin using data.</param>
		/// <param name="inputCount">The number of bytes in the input byte array to use as data.</param>
		/// <param name="outputBuffer">The output to which to write the transform.</param>
		/// <param name="outputOffset">The offset into the output byte array from which to begin writing data.</param>
		/// <returns>The number of bytes written.</returns>
		// Token: 0x06001F36 RID: 7990
		[Token(Token = "0x6001F36")]
		[Address(Slot = "3")]
		int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);

		/// <summary>Transforms the specified region of the specified byte array.</summary>
		/// <param name="inputBuffer">The input for which to compute the transform.</param>
		/// <param name="inputOffset">The offset into the byte array from which to begin using data.</param>
		/// <param name="inputCount">The number of bytes in the byte array to use as data.</param>
		/// <returns>The computed transform.</returns>
		// Token: 0x06001F37 RID: 7991
		[Token(Token = "0x6001F37")]
		[Address(Slot = "4")]
		byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount);
	}
}
