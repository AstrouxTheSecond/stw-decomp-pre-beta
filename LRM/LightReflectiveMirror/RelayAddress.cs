using System;
using Cpp2IlInjected;

namespace LightReflectiveMirror
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000014")]
	[Serializable]
	public struct RelayAddress
	{
		// Token: 0x04000082 RID: 130
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000082")]
		public ushort port;

		// Token: 0x04000083 RID: 131
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000083")]
		public ushort endpointPort;

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000084")]
		public string address;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000085")]
		public LRMRegions serverRegion;
	}
}
