using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004D3 RID: 1235
	[Token(Token = "0x20004D3")]
	internal class RemotingSurrogate : ISerializationSurrogate
	{
		// Token: 0x06002619 RID: 9753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002619")]
		[Address(RVA = "0x5FCB40", Offset = "0x5FBF40", VA = "0x105FCB40", Slot = "6")]
		public virtual void GetObjectData(object obj, SerializationInfo si, StreamingContext sc)
		{
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600261A")]
		[Address(RVA = "0x5FCC50", Offset = "0x5FC050", VA = "0x105FCC50", Slot = "7")]
		public virtual object SetObjectData(object obj, SerializationInfo si, StreamingContext sc, ISurrogateSelector selector)
		{
			return null;
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600261B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public RemotingSurrogate()
		{
		}
	}
}
