using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4F1F0", Offset = "0x4E5F0")]
	public struct MeshGenerationResult : IEquatable<MeshGenerationResult>
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x1700000D")]
		public MeshId MeshId
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0x48FAE0", Offset = "0x48EEE0", VA = "0x1048FAE0")]
			[CompilerGenerated]
			get
			{
				return default(MeshId);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700000E")]
		public Mesh Mesh
		{
			[Token(Token = "0x600002E")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700000F")]
		public MeshCollider MeshCollider
		{
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x17000010")]
		public MeshGenerationStatus Status
		{
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return MeshGenerationStatus.Success;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x17000011")]
		public MeshVertexAttributes Attributes
		{
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			[CompilerGenerated]
			get
			{
				return MeshVertexAttributes.None;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x10604C0", Offset = "0x105F8C0", VA = "0x110604C0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x1060540", Offset = "0x105F940", VA = "0x11060540", Slot = "4")]
		public bool Equals(MeshGenerationResult other)
		{
			return default(bool);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x10606D0", Offset = "0x105FAD0", VA = "0x110606D0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000059 RID: 89
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000059")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private readonly MeshId <MeshId>k__BackingField;

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private readonly Mesh <Mesh>k__BackingField;

		// Token: 0x0400005B RID: 91
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400005B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private readonly MeshCollider <MeshCollider>k__BackingField;

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005C")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private readonly MeshGenerationStatus <Status>k__BackingField;

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400005D")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private readonly MeshVertexAttributes <Attributes>k__BackingField;
	}
}
