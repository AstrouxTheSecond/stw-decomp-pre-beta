using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x0200046D RID: 1133
	[Token(Token = "0x200046D")]
	[Serializable]
	internal class TypeInfo : IRemotingTypeInfo
	{
		// Token: 0x0600240B RID: 9227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600240B")]
		[Address(RVA = "0x674D10", Offset = "0x674110", VA = "0x10674D10")]
		public TypeInfo(Type type)
		{
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600240C RID: 9228 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004DE")]
		public string TypeName
		{
			[Token(Token = "0x600240C")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x00014B80 File Offset: 0x00012D80
		[Token(Token = "0x600240D")]
		[Address(RVA = "0x674AF0", Offset = "0x673EF0", VA = "0x10674AF0", Slot = "5")]
		public bool CanCastTo(Type fromType, object o)
		{
			return default(bool);
		}

		// Token: 0x04001549 RID: 5449
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001549")]
		private string serverType;

		// Token: 0x0400154A RID: 5450
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400154A")]
		private string[] serverHierarchy;

		// Token: 0x0400154B RID: 5451
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400154B")]
		private string[] interfacesImplemented;
	}
}
