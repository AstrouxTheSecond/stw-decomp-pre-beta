using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x0200005B RID: 91
	[Token(Token = "0x200005B")]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x50960", Offset = "0x4FD60")]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x50960", Offset = "0x4FD60")]
	public sealed class Light : Behaviour
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600022C RID: 556 RVA: 0x000031E0 File Offset: 0x000013E0
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008D")]
		[NativeProperty]
		public LightType type
		{
			[Token(Token = "0x600022C")]
			[Address(RVA = "0xA94D40", Offset = "0xA94140", VA = "0x10A94D40")]
			get
			{
				return LightType.Spot;
			}
			[Token(Token = "0x600022D")]
			[Address(RVA = "0xA94E20", Offset = "0xA94220", VA = "0x10A94E20")]
			set
			{
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600022E RID: 558 RVA: 0x000031F8 File Offset: 0x000013F8
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008E")]
		public float spotAngle
		{
			[Token(Token = "0x600022E")]
			[Address(RVA = "0xA94D10", Offset = "0xA94110", VA = "0x10A94D10")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600022F")]
			[Address(RVA = "0xA94DE0", Offset = "0xA941E0", VA = "0x10A94DE0")]
			set
			{
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00003210 File Offset: 0x00001410
		[Token(Token = "0x1700008F")]
		public Color color
		{
			[Token(Token = "0x6000230")]
			[Address(RVA = "0xA94C40", Offset = "0xA94040", VA = "0x10A94C40")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00003228 File Offset: 0x00001428
		[Token(Token = "0x17000090")]
		public float intensity
		{
			[Token(Token = "0x6000231")]
			[Address(RVA = "0xA94C80", Offset = "0xA94080", VA = "0x10A94C80")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x17000091")]
		public float bounceIntensity
		{
			[Token(Token = "0x6000232")]
			[Address(RVA = "0xA94BE0", Offset = "0xA93FE0", VA = "0x10A94BE0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00003258 File Offset: 0x00001458
		// (set) Token: 0x06000234 RID: 564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000092")]
		public float range
		{
			[Token(Token = "0x6000233")]
			[Address(RVA = "0xA94CB0", Offset = "0xA940B0", VA = "0x10A94CB0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000234")]
			[Address(RVA = "0xA94D70", Offset = "0xA94170", VA = "0x10A94D70")]
			set
			{
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00003270 File Offset: 0x00001470
		// (set) Token: 0x06000236 RID: 566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000093")]
		public LightShadows shadows
		{
			[Token(Token = "0x6000235")]
			[Address(RVA = "0xA94CE0", Offset = "0xA940E0", VA = "0x10A94CE0")]
			[NativeMethod]
			get
			{
				return LightShadows.None;
			}
			[Token(Token = "0x6000236")]
			[Address(RVA = "0xA94DB0", Offset = "0xA941B0", VA = "0x10A94DB0")]
			[FreeFunction]
			set
			{
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000237")]
		[Address(RVA = "0xA94B10", Offset = "0xA93F10", VA = "0x10A94B10")]
		public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer)
		{
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000238")]
		[Address(RVA = "0xA94B40", Offset = "0xA93F40", VA = "0x10A94B40")]
		[FreeFunction]
		public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask)
		{
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000239")]
		[Address(RVA = "0xA94BB0", Offset = "0xA93FB0", VA = "0x10A94BB0")]
		public void RemoveAllCommandBuffers()
		{
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600023A")]
		[Address(RVA = "0xA94B80", Offset = "0xA93F80", VA = "0x10A94B80")]
		[FreeFunction]
		public CommandBuffer[] GetCommandBuffers(LightEvent evt)
		{
			return null;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023B")]
		[Address(RVA = "0xA94C10", Offset = "0xA94010", VA = "0x10A94C10")]
		private void get_color_Injected(out Color ret)
		{
		}

		// Token: 0x040000C1 RID: 193
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000C1")]
		private int m_BakedIndex;
	}
}
