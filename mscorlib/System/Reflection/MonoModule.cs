using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x0200024E RID: 590
	[Token(Token = "0x200024E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xD220", Offset = "0xC620")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xD220", Offset = "0xC620")]
	[ComDefaultInterface(typeof(_Module))]
	[Serializable]
	internal class MonoModule : RuntimeModule
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000241")]
		public override Assembly Assembly
		{
			[Token(Token = "0x6001498")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000242")]
		public override string ScopeName
		{
			[Token(Token = "0x6001499")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x0000F018 File Offset: 0x0000D218
		[Token(Token = "0x17000243")]
		public override Guid ModuleVersionId
		{
			[Token(Token = "0x600149A")]
			[Address(RVA = "0xB05AC0", Offset = "0xB04EC0", VA = "0x10B05AC0", Slot = "12")]
			get
			{
				return default(Guid);
			}
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x0000F030 File Offset: 0x0000D230
		[Token(Token = "0x600149B")]
		[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0", Slot = "13")]
		public override bool IsResource()
		{
			return default(bool);
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600149C")]
		[Address(RVA = "0xB058C0", Offset = "0xB04CC0", VA = "0x10B058C0", Slot = "14")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600149D")]
		[Address(RVA = "0xB05870", Offset = "0xB04C70", VA = "0x10B05870", Slot = "15")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x0000F048 File Offset: 0x0000D248
		[Token(Token = "0x600149E")]
		[Address(RVA = "0xB05A60", Offset = "0xB04E60", VA = "0x10B05A60", Slot = "16")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600149F")]
		[Address(RVA = "0xB05910", Offset = "0xB04D10", VA = "0x10B05910", Slot = "8")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014A0")]
		[Address(RVA = "0xB05A00", Offset = "0xB04E00", VA = "0x10B05A00")]
		internal RuntimeAssembly GetRuntimeAssembly()
		{
			return null;
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014A1")]
		[Address(RVA = "0xB05AB0", Offset = "0xB04EB0", VA = "0x10B05AB0")]
		public MonoModule()
		{
		}
	}
}
