using System;
using System.Collections;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004B7 RID: 1207
	[Token(Token = "0x20004B7")]
	internal class CADMessageBase
	{
		// Token: 0x0600254B RID: 9547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600254B")]
		[Address(RVA = "0x5E6990", Offset = "0x5E5D90", VA = "0x105E6990")]
		public CADMessageBase(IMethodMessage msg)
		{
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600254C")]
		[Address(RVA = "0x5E5290", Offset = "0x5E4690", VA = "0x105E5290")]
		internal MethodBase GetMethod()
		{
			return null;
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600254D")]
		[Address(RVA = "0x5E5310", Offset = "0x5E4710", VA = "0x105E5310")]
		protected static Type[] GetSignature(MethodBase methodBase, bool load)
		{
			return null;
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x00014FD0 File Offset: 0x000131D0
		[Token(Token = "0x600254E")]
		[Address(RVA = "0x5E59C0", Offset = "0x5E4DC0", VA = "0x105E59C0")]
		internal static int MarshalProperties(IDictionary dict, ref ArrayList args)
		{
			return 0;
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600254F")]
		[Address(RVA = "0x5E6880", Offset = "0x5E5C80", VA = "0x105E6880")]
		internal static void UnmarshalProperties(IDictionary dict, int count, ArrayList args)
		{
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x00014FE8 File Offset: 0x000131E8
		[Token(Token = "0x6002550")]
		[Address(RVA = "0x5E5460", Offset = "0x5E4860", VA = "0x105E5460")]
		private static bool IsPossibleToIgnoreMarshal(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002551")]
		[Address(RVA = "0x5E55B0", Offset = "0x5E49B0", VA = "0x105E55B0")]
		protected object MarshalArgument(object arg, ref ArrayList args)
		{
			return null;
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002552")]
		[Address(RVA = "0x5E5F10", Offset = "0x5E5310", VA = "0x105E5F10")]
		protected object UnmarshalArgument(object arg, ArrayList args)
		{
			return null;
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002553")]
		[Address(RVA = "0x5E58E0", Offset = "0x5E4CE0", VA = "0x105E58E0")]
		internal object[] MarshalArguments(object[] arguments, ref ArrayList args)
		{
			return null;
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002554")]
		[Address(RVA = "0x5E67A0", Offset = "0x5E5BA0", VA = "0x105E67A0")]
		internal object[] UnmarshalArguments(object[] arguments, ArrayList args)
		{
			return null;
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002555")]
		[Address(RVA = "0x5E5DD0", Offset = "0x5E51D0", VA = "0x105E5DD0")]
		protected void SaveLogicalCallContext(IMethodMessage msg, ref ArrayList serializeList)
		{
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002556")]
		[Address(RVA = "0x5E5210", Offset = "0x5E4610", VA = "0x105E5210")]
		internal LogicalCallContext GetLogicalCallContext(ArrayList args)
		{
			return null;
		}

		// Token: 0x040015E8 RID: 5608
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015E8")]
		protected object[] _args;

		// Token: 0x040015E9 RID: 5609
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015E9")]
		protected byte[] _serializedArgs;

		// Token: 0x040015EA RID: 5610
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015EA")]
		protected int _propertyCount;

		// Token: 0x040015EB RID: 5611
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40015EB")]
		protected CADArgHolder _callContext;

		// Token: 0x040015EC RID: 5612
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40015EC")]
		internal byte[] serializedMethod;
	}
}
