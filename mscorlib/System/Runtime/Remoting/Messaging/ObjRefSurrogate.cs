using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004D4 RID: 1236
	[Token(Token = "0x20004D4")]
	internal class ObjRefSurrogate : ISerializationSurrogate
	{
		// Token: 0x0600261C RID: 9756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600261C")]
		[Address(RVA = "0x5F7850", Offset = "0x5F6C50", VA = "0x105F7850", Slot = "6")]
		public virtual void GetObjectData(object obj, SerializationInfo si, StreamingContext sc)
		{
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600261D")]
		[Address(RVA = "0x5F7900", Offset = "0x5F6D00", VA = "0x105F7900", Slot = "7")]
		public virtual object SetObjectData(object obj, SerializationInfo si, StreamingContext sc, ISurrogateSelector selector)
		{
			return null;
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600261E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ObjRefSurrogate()
		{
		}
	}
}
