using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000169 RID: 361
	[Token(Token = "0x2000169")]
	[Serializable]
	internal class DelegateSerializationHolder : ISerializable, IObjectReference
	{
		// Token: 0x06000E48 RID: 3656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E48")]
		[Address(RVA = "0x423C60", Offset = "0x423060", VA = "0x10423C60")]
		private DelegateSerializationHolder(SerializationInfo info, StreamingContext ctx)
		{
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E49")]
		[Address(RVA = "0x423A40", Offset = "0x422E40", VA = "0x10423A40")]
		public static void GetDelegateData(Delegate instance, SerializationInfo info, StreamingContext ctx)
		{
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E4A")]
		[Address(RVA = "0x423C10", Offset = "0x423010", VA = "0x10423C10", Slot = "4")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E4B")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
		public object GetRealObject(StreamingContext context)
		{
			return null;
		}

		// Token: 0x040005FA RID: 1530
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005FA")]
		private Delegate _delegate;

		// Token: 0x0200016A RID: 362
		[Token(Token = "0x200016A")]
		[Serializable]
		private class DelegateEntry
		{
			// Token: 0x06000E4C RID: 3660 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E4C")]
			[Address(RVA = "0x4238B0", Offset = "0x422CB0", VA = "0x104238B0")]
			public DelegateEntry(Delegate del, string targetLabel)
			{
			}

			// Token: 0x06000E4D RID: 3661 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000E4D")]
			[Address(RVA = "0x423580", Offset = "0x422980", VA = "0x10423580")]
			public Delegate DeserializeDelegate(SerializationInfo info, int index)
			{
				return null;
			}

			// Token: 0x040005FB RID: 1531
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005FB")]
			private string type;

			// Token: 0x040005FC RID: 1532
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005FC")]
			private string assembly;

			// Token: 0x040005FD RID: 1533
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40005FD")]
			private object target;

			// Token: 0x040005FE RID: 1534
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40005FE")]
			private string targetTypeAssembly;

			// Token: 0x040005FF RID: 1535
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40005FF")]
			private string targetTypeName;

			// Token: 0x04000600 RID: 1536
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000600")]
			private string methodName;

			// Token: 0x04000601 RID: 1537
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000601")]
			public DelegateSerializationHolder.DelegateEntry delegateEntry;
		}
	}
}
