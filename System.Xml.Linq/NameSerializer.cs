using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Linq
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Serializable]
	internal sealed class NameSerializer : IObjectReference, ISerializable
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1047D30", Offset = "0x1047130", VA = "0x11047D30")]
		private NameSerializer(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1047CC0", Offset = "0x10470C0", VA = "0x11047CC0", Slot = "4")]
		object IObjectReference.GetRealObject(StreamingContext context)
		{
			return null;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x1047CE0", Offset = "0x10470E0", VA = "0x11047CE0", Slot = "5")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000004")]
		private string expandedName;
	}
}
