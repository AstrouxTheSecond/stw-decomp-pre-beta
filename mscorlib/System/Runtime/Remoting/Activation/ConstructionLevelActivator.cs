using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020004A0 RID: 1184
	[Token(Token = "0x20004A0")]
	[Serializable]
	internal class ConstructionLevelActivator : IActivator
	{
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000510")]
		public IActivator NextActivator
		{
			[Token(Token = "0x60024EA")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024EB")]
		[Address(RVA = "0x6903E0", Offset = "0x68F7E0", VA = "0x106903E0", Slot = "5")]
		public IConstructionReturnMessage Activate(IConstructionCallMessage msg)
		{
			return null;
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024EC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ConstructionLevelActivator()
		{
		}
	}
}
