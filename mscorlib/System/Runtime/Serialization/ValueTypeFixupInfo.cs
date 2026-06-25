using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x02000414 RID: 1044
	[Token(Token = "0x2000414")]
	internal class ValueTypeFixupInfo
	{
		// Token: 0x060021C2 RID: 8642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021C2")]
		[Address(RVA = "0x35D460", Offset = "0x35C860", VA = "0x1035D460")]
		public ValueTypeFixupInfo(long containerID, FieldInfo member, int[] parentIndex)
		{
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060021C3 RID: 8643 RVA: 0x00014658 File Offset: 0x00012858
		[Token(Token = "0x170004A6")]
		public long ContainerID
		{
			[Token(Token = "0x60021C3")]
			[Address(RVA = "0x35D5F0", Offset = "0x35C9F0", VA = "0x1035D5F0")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004A7")]
		public FieldInfo ParentField
		{
			[Token(Token = "0x60021C4")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060021C5 RID: 8645 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004A8")]
		public int[] ParentIndex
		{
			[Token(Token = "0x60021C5")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x040012EF RID: 4847
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012EF")]
		private long m_containerID;

		// Token: 0x040012F0 RID: 4848
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012F0")]
		private FieldInfo m_parentField;

		// Token: 0x040012F1 RID: 4849
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40012F1")]
		private int[] m_parentIndex;
	}
}
