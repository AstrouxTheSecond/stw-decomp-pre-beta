using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000455 RID: 1109
	[Token(Token = "0x2000455")]
	[Serializable]
	internal class EnvoyInfo : IEnvoyInfo
	{
		// Token: 0x0600234A RID: 9034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600234A")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public EnvoyInfo(IMessageSink sinks)
		{
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x0600234B RID: 9035 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004BE")]
		public IMessageSink EnvoySinks
		{
			[Token(Token = "0x600234B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x040014FB RID: 5371
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014FB")]
		private IMessageSink envoySinks;
	}
}
