using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	internal struct RuntimeClassHandle
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal unsafe RuntimeClassHandle(RuntimeStructs.MonoClass* value)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x692E20", Offset = "0x692220", VA = "0x10692E20")]
		internal RuntimeClassHandle(IntPtr ptr)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000001")]
		internal unsafe RuntimeStructs.MonoClass* Value
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x8A5F50", Offset = "0x8A5350", VA = "0x108A5F50", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x8A6030", Offset = "0x8A5430", VA = "0x108A6030", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x8A6060", Offset = "0x8A5460", VA = "0x108A6060")]
		internal unsafe static IntPtr GetTypeFromClass(RuntimeStructs.MonoClass* klass)
		{
			return 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x8A6070", Offset = "0x8A5470", VA = "0x108A6070")]
		internal RuntimeTypeHandle GetTypeHandle()
		{
			return default(RuntimeTypeHandle);
		}

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000002")]
		private unsafe RuntimeStructs.MonoClass* value;
	}
}
