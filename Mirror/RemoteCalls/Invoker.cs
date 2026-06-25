using System;
using Cpp2IlInjected;

namespace Mirror.RemoteCalls
{
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200006B")]
	internal class Invoker
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x00003888 File Offset: 0x00001A88
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0x617F90", Offset = "0x617390", VA = "0x10617F90")]
		public bool AreEqual(Type componentType, RemoteCallType remoteCallType, RemoteCallDelegate invokeFunction)
		{
			return default(bool);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public Invoker()
		{
		}

		// Token: 0x0400017F RID: 383
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400013B")]
		public Type componentType;

		// Token: 0x04000180 RID: 384
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400013C")]
		public RemoteCallType callType;

		// Token: 0x04000181 RID: 385
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400013D")]
		public RemoteCallDelegate function;

		// Token: 0x04000182 RID: 386
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400013E")]
		public bool cmdRequiresAuthority;
	}
}
