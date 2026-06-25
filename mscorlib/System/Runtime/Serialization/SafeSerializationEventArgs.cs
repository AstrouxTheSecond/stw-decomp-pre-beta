using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Exception.SerializeObjectState" /> event.</summary>
	// Token: 0x02000401 RID: 1025
	[Token(Token = "0x2000401")]
	public sealed class SafeSerializationEventArgs : EventArgs
	{
		// Token: 0x06002155 RID: 8533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002155")]
		[Address(RVA = "0x3578F0", Offset = "0x356CF0", VA = "0x103578F0")]
		internal SafeSerializationEventArgs(StreamingContext streamingContext)
		{
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700048A")]
		internal IList<object> SerializedStates
		{
			[Token(Token = "0x6002156")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040012B7 RID: 4791
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012B7")]
		private StreamingContext m_streamingContext;

		// Token: 0x040012B8 RID: 4792
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012B8")]
		private List<object> m_serializedStates;
	}
}
