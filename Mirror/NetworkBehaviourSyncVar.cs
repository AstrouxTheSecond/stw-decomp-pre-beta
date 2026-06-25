using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200002D RID: 45
	[Token(Token = "0x200002C")]
	public struct NetworkBehaviourSyncVar : IEquatable<NetworkBehaviourSyncVar>
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x62F260", Offset = "0x62E660", VA = "0x1062F260")]
		public NetworkBehaviourSyncVar(uint netId, int componentIndex)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x62F1B0", Offset = "0x62E5B0", VA = "0x1062F1B0", Slot = "4")]
		public bool Equals(NetworkBehaviourSyncVar other)
		{
			return default(bool);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x62F1D0", Offset = "0x62E5D0", VA = "0x1062F1D0")]
		public bool Equals(uint netId, int componentIndex)
		{
			return default(bool);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x62F1F0", Offset = "0x62E5F0", VA = "0x1062F1F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000048")]
		public uint netId;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000049")]
		public byte componentIndex;
	}
}
