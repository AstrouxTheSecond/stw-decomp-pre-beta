using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020004A1 RID: 1185
	[Token(Token = "0x20004A1")]
	[Serializable]
	internal class ContextLevelActivator : IActivator
	{
		// Token: 0x060024ED RID: 9453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024ED")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public ContextLevelActivator(IActivator next)
		{
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x060024EE RID: 9454 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000511")]
		public IActivator NextActivator
		{
			[Token(Token = "0x60024EE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024EF")]
		[Address(RVA = "0x690470", Offset = "0x68F870", VA = "0x10690470", Slot = "5")]
		public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall)
		{
			return null;
		}

		// Token: 0x040015A7 RID: 5543
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015A7")]
		private IActivator m_NextActivator;
	}
}
