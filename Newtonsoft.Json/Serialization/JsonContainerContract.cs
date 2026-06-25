using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000093 RID: 147
	[Token(Token = "0x2000093")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	public class JsonContainerContract : JsonContract
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000081")]
		internal JsonContract ItemContract
		{
			[Token(Token = "0x60002F8")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002F9")]
			[Address(RVA = "0x440510", Offset = "0x43F910", VA = "0x10440510")]
			set
			{
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000082")]
		internal JsonContract FinalItemContract
		{
			[Token(Token = "0x60002FA")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060002FC RID: 764 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000083")]
		public JsonConverter ItemConverter
		{
			[Token(Token = "0x60002FB")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60002FC")]
			[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00002F58 File Offset: 0x00001158
		// (set) Token: 0x060002FE RID: 766 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000084")]
		public bool? ItemIsReference
		{
			[Token(Token = "0x60002FD")]
			[Address(RVA = "0x4404E0", Offset = "0x43F8E0", VA = "0x104404E0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60002FE")]
			[Address(RVA = "0x440550", Offset = "0x43F950", VA = "0x10440550")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00002F70 File Offset: 0x00001170
		// (set) Token: 0x06000300 RID: 768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000085")]
		public ReferenceLoopHandling? ItemReferenceLoopHandling
		{
			[Token(Token = "0x60002FF")]
			[Address(RVA = "0x4404F0", Offset = "0x43F8F0", VA = "0x104404F0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000300")]
			[Address(RVA = "0x440560", Offset = "0x43F960", VA = "0x10440560")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00002F88 File Offset: 0x00001188
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000086")]
		public TypeNameHandling? ItemTypeNameHandling
		{
			[Token(Token = "0x6000301")]
			[Address(RVA = "0x440500", Offset = "0x43F900", VA = "0x10440500")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000302")]
			[Address(RVA = "0x440580", Offset = "0x43F980", VA = "0x10440580")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000303")]
		[Address(RVA = "0x440340", Offset = "0x43F740", VA = "0x10440340")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		internal JsonContainerContract(Type underlyingType)
		{
		}

		// Token: 0x040001EB RID: 491
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40001EB")]
		private JsonContract _itemContract;

		// Token: 0x040001EC RID: 492
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40001EC")]
		private JsonContract _finalItemContract;

		// Token: 0x040001ED RID: 493
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40001ED")]
		[CompilerGenerated]
		private JsonConverter <ItemConverter>k__BackingField;

		// Token: 0x040001EE RID: 494
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40001EE")]
		[CompilerGenerated]
		private bool? <ItemIsReference>k__BackingField;

		// Token: 0x040001EF RID: 495
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40001EF")]
		[CompilerGenerated]
		private ReferenceLoopHandling? <ItemReferenceLoopHandling>k__BackingField;

		// Token: 0x040001F0 RID: 496
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40001F0")]
		[CompilerGenerated]
		private TypeNameHandling? <ItemTypeNameHandling>k__BackingField;
	}
}
