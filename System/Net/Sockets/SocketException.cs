using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>The exception that is thrown when a socket error occurs.</summary>
	// Token: 0x020001E8 RID: 488
	[Token(Token = "0x20001E8")]
	[Serializable]
	public class SocketException : Win32Exception
	{
		// Token: 0x06000B7A RID: 2938 RVA: 0x000061C8 File Offset: 0x000043C8
		[Token(Token = "0x6000B7A")]
		[Address(RVA = "0x746C30", Offset = "0x746030", VA = "0x10746C30")]
		private static int WSAGetLastError_internal()
		{
			return 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.SocketException" /> class with the last operating system error code.</summary>
		// Token: 0x06000B7B RID: 2939 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B7B")]
		[Address(RVA = "0x746D90", Offset = "0x746190", VA = "0x10746D90")]
		public SocketException()
		{
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B7C")]
		[Address(RVA = "0x746D40", Offset = "0x746140", VA = "0x10746D40")]
		internal SocketException(int error, string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.SocketException" /> class with the specified error code.</summary>
		/// <param name="errorCode">The error code that indicates the error that occurred.</param>
		// Token: 0x06000B7D RID: 2941 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B7D")]
		[Address(RVA = "0x746C40", Offset = "0x746040", VA = "0x10746C40")]
		public SocketException(int errorCode)
		{
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B7E")]
		[Address(RVA = "0x746C90", Offset = "0x746090", VA = "0x10746C90")]
		internal SocketException(SocketError socketError)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.SocketException" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance that contains the information that is required to serialize the new <see cref="T:System.Net.Sockets.SocketException" /> instance.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains the source of the serialized stream that is associated with the new <see cref="T:System.Net.Sockets.SocketException" /> instance.</param>
		// Token: 0x06000B7F RID: 2943 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B7F")]
		[Address(RVA = "0x746CE0", Offset = "0x7460E0", VA = "0x10746CE0")]
		protected SocketException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Gets the error message that is associated with this exception.</summary>
		/// <returns>A string that contains the error message.</returns>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000244")]
		public override string Message
		{
			[Token(Token = "0x6000B80")]
			[Address(RVA = "0x746DF0", Offset = "0x7461F0", VA = "0x10746DF0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the error code that is associated with this exception.</summary>
		/// <returns>An integer error code that is associated with this exception.</returns>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x000061E0 File Offset: 0x000043E0
		[Token(Token = "0x17000245")]
		public SocketError SocketErrorCode
		{
			[Token(Token = "0x6000B81")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return SocketError.Success;
			}
		}

		// Token: 0x040007EA RID: 2026
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40007EA")]
		[NonSerialized]
		private EndPoint m_EndPoint;
	}
}
