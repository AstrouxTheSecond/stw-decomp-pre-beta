using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Throws an exception for a Win32 error code.</summary>
	// Token: 0x0200011E RID: 286
	[Token(Token = "0x200011E")]
	[Serializable]
	public class Win32Exception : ExternalException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Win32Exception" /> class with the last Win32 error that occurred.</summary>
		// Token: 0x0600065B RID: 1627 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065B")]
		[Address(RVA = "0x858180", Offset = "0x857580", VA = "0x10858180")]
		public Win32Exception()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Win32Exception" /> class with the specified error.</summary>
		/// <param name="error">The Win32 error code associated with this exception.</param>
		// Token: 0x0600065C RID: 1628 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065C")]
		[Address(RVA = "0x858010", Offset = "0x857410", VA = "0x10858010")]
		public Win32Exception(int error)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Win32Exception" /> class with the specified error and the specified detailed description.</summary>
		/// <param name="error">The Win32 error code associated with this exception.</param>
		/// <param name="message">A detailed description of the error.</param>
		// Token: 0x0600065D RID: 1629 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065D")]
		[Address(RVA = "0x858160", Offset = "0x857560", VA = "0x10858160")]
		public Win32Exception(int error, string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Win32Exception" /> class with the specified context and the serialization information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> associated with this exception.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that represents the context of this exception.</param>
		// Token: 0x0600065E RID: 1630 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065E")]
		[Address(RVA = "0x858310", Offset = "0x857710", VA = "0x10858310")]
		protected Win32Exception(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the Win32 error code associated with this exception.</summary>
		/// <returns>The Win32 error code associated with this exception.</returns>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x00004620 File Offset: 0x00002820
		[Token(Token = "0x170000F8")]
		public int NativeErrorCode
		{
			[Token(Token = "0x600065F")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the file name and line number at which this <see cref="T:System.ComponentModel.Win32Exception" /> occurred.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" />.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000660 RID: 1632 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000660")]
		[Address(RVA = "0x856F30", Offset = "0x856330", VA = "0x10856F30", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000661")]
		[Address(RVA = "0x856E30", Offset = "0x856230", VA = "0x10856E30")]
		internal static string GetErrorMessage(int error)
		{
			return null;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000662")]
		[Address(RVA = "0x856FB0", Offset = "0x8563B0", VA = "0x10856FB0")]
		private static void InitializeErrorMessages()
		{
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000663")]
		[Address(RVA = "0x857FB0", Offset = "0x8573B0", VA = "0x10857FB0")]
		static Win32Exception()
		{
		}

		// Token: 0x0400040C RID: 1036
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400040C")]
		private readonly int nativeErrorCode;

		// Token: 0x0400040D RID: 1037
		[Token(Token = "0x400040D")]
		private static bool s_ErrorMessagesInitialized;

		// Token: 0x0400040E RID: 1038
		[Token(Token = "0x400040E")]
		private static Dictionary<int, string> s_ErrorMessage;
	}
}
