using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Provides a set of properties that are carried with the execution code path. This class cannot be inherited.</summary>
	// Token: 0x020004AB RID: 1195
	[Token(Token = "0x20004AB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class CallContext
	{
		// Token: 0x0600250E RID: 9486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600250E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private CallContext()
		{
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600250F")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
		internal static object SetCurrentCallContext(LogicalCallContext ctx)
		{
			return null;
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002510")]
		[Address(RVA = "0x5E7900", Offset = "0x5E6D00", VA = "0x105E7900")]
		internal static LogicalCallContext SetLogicalCallContext(LogicalCallContext callCtx)
		{
			return null;
		}
	}
}
