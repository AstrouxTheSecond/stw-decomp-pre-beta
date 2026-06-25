using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004B8 RID: 1208
	[Token(Token = "0x20004B8")]
	internal class CADMethodCallMessage : CADMessageBase
	{
		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06002557 RID: 9559 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000537")]
		internal string Uri
		{
			[Token(Token = "0x6002557")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002558")]
		[Address(RVA = "0x5E6A10", Offset = "0x5E5E10", VA = "0x105E6A10")]
		internal static CADMethodCallMessage Create(IMessage callMsg)
		{
			return null;
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002559")]
		[Address(RVA = "0x5E6C10", Offset = "0x5E6010", VA = "0x105E6C10")]
		internal CADMethodCallMessage(IMethodCallMessage callMsg)
		{
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600255A")]
		[Address(RVA = "0x5E6B60", Offset = "0x5E5F60", VA = "0x105E6B60")]
		internal ArrayList GetArguments()
		{
			return null;
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600255B")]
		[Address(RVA = "0x5E6B40", Offset = "0x5E5F40", VA = "0x105E6B40")]
		internal object[] GetArgs(ArrayList args)
		{
			return null;
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x0600255C RID: 9564 RVA: 0x00015000 File Offset: 0x00013200
		[Token(Token = "0x17000538")]
		internal int PropertiesCount
		{
			[Token(Token = "0x600255C")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x040015ED RID: 5613
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40015ED")]
		private string _uri;
	}
}
