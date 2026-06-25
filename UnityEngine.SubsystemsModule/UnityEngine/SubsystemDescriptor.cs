using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	public abstract class SubsystemDescriptor : ISubsystemDescriptor
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000003")]
		public string id
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected SubsystemDescriptor()
		{
		}

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000002")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private string <id>k__BackingField;
	}
}
