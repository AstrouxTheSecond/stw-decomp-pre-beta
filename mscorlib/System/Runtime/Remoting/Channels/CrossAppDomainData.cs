using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000490 RID: 1168
	[Token(Token = "0x2000490")]
	[Serializable]
	internal class CrossAppDomainData
	{
		// Token: 0x060024BA RID: 9402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024BA")]
		[Address(RVA = "0x690B60", Offset = "0x68FF60", VA = "0x10690B60")]
		internal CrossAppDomainData(int domainId)
		{
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x00014DF0 File Offset: 0x00012FF0
		[Token(Token = "0x17000500")]
		internal int DomainID
		{
			[Token(Token = "0x60024BB")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000501")]
		internal string ProcessID
		{
			[Token(Token = "0x60024BC")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04001596 RID: 5526
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001596")]
		private object _ContextID;

		// Token: 0x04001597 RID: 5527
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001597")]
		private int _DomainID;

		// Token: 0x04001598 RID: 5528
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001598")]
		private string _processGuid;
	}
}
