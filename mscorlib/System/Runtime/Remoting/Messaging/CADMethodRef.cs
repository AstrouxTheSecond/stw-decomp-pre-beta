using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004B6 RID: 1206
	[Token(Token = "0x20004B6")]
	[Serializable]
	internal class CADMethodRef
	{
		// Token: 0x06002548 RID: 9544 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002548")]
		[Address(RVA = "0x5E6D00", Offset = "0x5E6100", VA = "0x105E6D00")]
		private Type[] GetTypes(string[] typeArray)
		{
			return null;
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002549")]
		[Address(RVA = "0x5E6DF0", Offset = "0x5E61F0", VA = "0x105E6DF0")]
		public MethodBase Resolve()
		{
			return null;
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600254A")]
		[Address(RVA = "0x5E7180", Offset = "0x5E6580", VA = "0x105E7180")]
		public CADMethodRef(IMethodMessage msg)
		{
		}

		// Token: 0x040015E3 RID: 5603
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015E3")]
		private bool ctor;

		// Token: 0x040015E4 RID: 5604
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015E4")]
		private string typeName;

		// Token: 0x040015E5 RID: 5605
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015E5")]
		private string methodName;

		// Token: 0x040015E6 RID: 5606
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40015E6")]
		private string[] param_names;

		// Token: 0x040015E7 RID: 5607
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40015E7")]
		private string[] generic_arg_names;
	}
}
