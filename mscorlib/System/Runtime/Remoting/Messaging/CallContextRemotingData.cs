using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004B0 RID: 1200
	[Token(Token = "0x20004B0")]
	[Serializable]
	internal class CallContextRemotingData : ICloneable
	{
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06002527 RID: 9511 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002528 RID: 9512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700052D")]
		internal string LogicalCallID
		{
			[Token(Token = "0x6002527")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002528")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06002529 RID: 9513 RVA: 0x00014F70 File Offset: 0x00013170
		[Token(Token = "0x1700052E")]
		internal bool HasInfo
		{
			[Token(Token = "0x6002529")]
			[Address(RVA = "0x5E7890", Offset = "0x5E6C90", VA = "0x105E7890")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600252A")]
		[Address(RVA = "0x5E7830", Offset = "0x5E6C30", VA = "0x105E7830", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600252B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CallContextRemotingData()
		{
		}

		// Token: 0x040015C7 RID: 5575
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015C7")]
		private string _logicalCallID;
	}
}
