using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200049F RID: 1183
	[Token(Token = "0x200049F")]
	internal class AppDomainLevelActivator : IActivator
	{
		// Token: 0x060024E7 RID: 9447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024E7")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public AppDomainLevelActivator(string activationUrl, IActivator next)
		{
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700050F")]
		public IActivator NextActivator
		{
			[Token(Token = "0x60024E8")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024E9")]
		[Address(RVA = "0x68C2A0", Offset = "0x68B6A0", VA = "0x1068C2A0", Slot = "5")]
		public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall)
		{
			return null;
		}

		// Token: 0x040015A5 RID: 5541
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015A5")]
		private string _activationUrl;

		// Token: 0x040015A6 RID: 5542
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015A6")]
		private IActivator _next;
	}
}
