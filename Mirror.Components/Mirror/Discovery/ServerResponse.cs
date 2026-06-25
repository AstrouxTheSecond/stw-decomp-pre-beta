using System;
using System.Net;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror.Discovery
{
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x200002C")]
	public struct ServerResponse : NetworkMessage
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x000020FA File Offset: 0x000002FA
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000022")]
		public IPEndPoint EndPoint
		{
			[Token(Token = "0x60001D2")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001D3")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x040000E7 RID: 231
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000E7")]
		[CompilerGenerated]
		private IPEndPoint <EndPoint>k__BackingField;

		// Token: 0x040000E8 RID: 232
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000E8")]
		public Uri uri;

		// Token: 0x040000E9 RID: 233
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E9")]
		public long serverId;
	}
}
