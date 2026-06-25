using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001F1 RID: 497
	[Token(Token = "0x20001F1")]
	public abstract class RenderPipeline
	{
		// Token: 0x06000899 RID: 2201
		[Token(Token = "0x6000899")]
		[Address(Slot = "4")]
		protected abstract void Render(ScriptableRenderContext context, Camera[] cameras);

		// Token: 0x0600089A RID: 2202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600089A")]
		[Address(RVA = "0xA2EC60", Offset = "0xA2E060", VA = "0x10A2EC60")]
		internal void InternalRender(ScriptableRenderContext context, Camera[] cameras)
		{
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x00006588 File Offset: 0x00004788
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A4")]
		public bool disposed
		{
			[Token(Token = "0x600089B")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600089C")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600089D")]
		[Address(RVA = "0xA2EBF0", Offset = "0xA2DFF0", VA = "0x10A2EBF0")]
		internal void Dispose()
		{
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600089E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x040005A9 RID: 1449
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005A9")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <disposed>k__BackingField;
	}
}
