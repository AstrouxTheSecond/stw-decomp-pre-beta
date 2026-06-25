using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x0200021C RID: 540
	[Token(Token = "0x200021C")]
	[Serializable]
	internal class MemberInfoSerializationHolder : ISerializable, IObjectReference
	{
		// Token: 0x060012E9 RID: 4841 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012E9")]
		[Address(RVA = "0xB017D0", Offset = "0xB00BD0", VA = "0x10B017D0")]
		public static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, MemberTypes type)
		{
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012EA")]
		[Address(RVA = "0xB01800", Offset = "0xB00C00", VA = "0x10B01800")]
		public static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, string signature2, MemberTypes type, Type[] genericArguments)
		{
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012EB")]
		[Address(RVA = "0xB019E0", Offset = "0xB00DE0", VA = "0x10B019E0")]
		internal MemberInfoSerializationHolder(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012EC")]
		[Address(RVA = "0xB00FA0", Offset = "0xB003A0", VA = "0x10B00FA0", Slot = "6")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012ED")]
		[Address(RVA = "0xB01000", Offset = "0xB00400", VA = "0x10B01000", Slot = "7")]
		public virtual object GetRealObject(StreamingContext context)
		{
			return null;
		}

		// Token: 0x04000A5F RID: 2655
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A5F")]
		private string m_memberName;

		// Token: 0x04000A60 RID: 2656
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000A60")]
		private RuntimeType m_reflectedType;

		// Token: 0x04000A61 RID: 2657
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A61")]
		private string m_signature;

		// Token: 0x04000A62 RID: 2658
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000A62")]
		private string m_signature2;

		// Token: 0x04000A63 RID: 2659
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A63")]
		private MemberTypes m_memberType;

		// Token: 0x04000A64 RID: 2660
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000A64")]
		private SerializationInfo m_info;
	}
}
