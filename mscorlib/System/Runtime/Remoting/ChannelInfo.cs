using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000452 RID: 1106
	[Token(Token = "0x2000452")]
	[Serializable]
	internal class ChannelInfo : IChannelInfo
	{
		// Token: 0x0600233F RID: 9023 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600233F")]
		[Address(RVA = "0x68DE50", Offset = "0x68D250", VA = "0x1068DE50")]
		public ChannelInfo()
		{
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002340")]
		[Address(RVA = "0x68DEB0", Offset = "0x68D2B0", VA = "0x1068DEB0")]
		public ChannelInfo(object remoteChannelData)
		{
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004B9")]
		public object[] ChannelData
		{
			[Token(Token = "0x6002341")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x040014F7 RID: 5367
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014F7")]
		private object[] channelData;
	}
}
