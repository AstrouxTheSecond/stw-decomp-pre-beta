using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004B9 RID: 1209
	[Token(Token = "0x20004B9")]
	internal class CADMethodReturnMessage : CADMessageBase
	{
		// Token: 0x0600255D RID: 9565 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600255D")]
		[Address(RVA = "0x5E7400", Offset = "0x5E6800", VA = "0x105E7400")]
		internal static CADMethodReturnMessage Create(IMessage callMsg)
		{
			return null;
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600255E")]
		[Address(RVA = "0x5E75C0", Offset = "0x5E69C0", VA = "0x105E75C0")]
		internal CADMethodReturnMessage(IMethodReturnMessage retMsg)
		{
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600255F")]
		[Address(RVA = "0x5E7460", Offset = "0x5E6860", VA = "0x105E7460")]
		internal ArrayList GetArguments()
		{
			return null;
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002560")]
		[Address(RVA = "0x5E6B40", Offset = "0x5E5F40", VA = "0x105E6B40")]
		internal object[] GetArgs(ArrayList args)
		{
			return null;
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002561")]
		[Address(RVA = "0x5E75A0", Offset = "0x5E69A0", VA = "0x105E75A0")]
		internal object GetReturnValue(ArrayList args)
		{
			return null;
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002562")]
		[Address(RVA = "0x5E7510", Offset = "0x5E6910", VA = "0x105E7510")]
		internal Exception GetException(ArrayList args)
		{
			return null;
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06002563 RID: 9571 RVA: 0x00015018 File Offset: 0x00013218
		[Token(Token = "0x17000539")]
		internal int PropertiesCount
		{
			[Token(Token = "0x6002563")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x040015EE RID: 5614
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40015EE")]
		private object _returnValue;

		// Token: 0x040015EF RID: 5615
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40015EF")]
		private CADArgHolder _exception;

		// Token: 0x040015F0 RID: 5616
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40015F0")]
		private Type[] _sig;
	}
}
