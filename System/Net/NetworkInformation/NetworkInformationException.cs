using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	/// <summary>The exception that is thrown when an error occurs while retrieving network information.</summary>
	// Token: 0x0200020E RID: 526
	[Token(Token = "0x200020E")]
	[Serializable]
	public class NetworkInformationException : Win32Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.NetworkInformationException" /> class.</summary>
		// Token: 0x06000CC4 RID: 3268 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CC4")]
		[Address(RVA = "0x740100", Offset = "0x73F500", VA = "0x10740100")]
		public NetworkInformationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.NetworkInformationException" /> class with serialized data.</summary>
		/// <param name="serializationInfo">A SerializationInfo object that contains the serialized exception data.</param>
		/// <param name="streamingContext">A StreamingContext that contains contextual information about the serialized exception.</param>
		// Token: 0x06000CC5 RID: 3269 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CC5")]
		[Address(RVA = "0x740180", Offset = "0x73F580", VA = "0x10740180")]
		protected NetworkInformationException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}
	}
}
