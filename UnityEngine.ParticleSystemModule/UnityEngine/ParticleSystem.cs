using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16C70", Offset = "0x16070")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16C70", Offset = "0x16070")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16C70", Offset = "0x16070")]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16C70", Offset = "0x16070")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16C70", Offset = "0x16070")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16C70", Offset = "0x16070")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16C70", Offset = "0x16070")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16C70", Offset = "0x16070")]
	public sealed class ParticleSystem : Component
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1070E90", Offset = "0x1070290", VA = "0x11070E90")]
		[Obsolete]
		public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color)
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1070E60", Offset = "0x1070260", VA = "0x11070E60")]
		[Obsolete]
		public void Emit(ParticleSystem.Particle particle)
		{
		}

		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		[Obsolete]
		public bool enableEmission
		{
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x1071040", Offset = "0x1070440", VA = "0x11071040")]
			set
			{
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1070E30", Offset = "0x1070230", VA = "0x11070E30")]
		[RequiredByNativeCode]
		public void Emit(int count)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1070E30", Offset = "0x1070230", VA = "0x11070E30")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x170E0", Offset = "0x164E0")]
		private void Emit_Internal(int count)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1071000", Offset = "0x1070400", VA = "0x11071000")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x171A0", Offset = "0x165A0")]
		public void Emit(ParticleSystem.EmitParams emitParams, int count)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1070DD0", Offset = "0x10701D0", VA = "0x11070DD0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x17230", Offset = "0x16630")]
		private void EmitOld_Internal(ref ParticleSystem.Particle particle)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x17000002")]
		public ParticleSystem.EmissionModule emission
		{
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
			get
			{
				return default(ParticleSystem.EmissionModule);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1070E00", Offset = "0x1070200", VA = "0x11070E00")]
		private void Emit_Injected(ref ParticleSystem.EmitParams emitParams, int count)
		{
		}

		// Token: 0x02000003 RID: 3
		[Token(Token = "0x2000003")]
		public struct EmissionModule
		{
			// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000A")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			internal EmissionModule(ParticleSystem particleSystem)
			{
			}

			// Token: 0x17000003 RID: 3
			// (set) Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000003")]
			public bool enabled
			{
				[Token(Token = "0x600000B")]
				[Address(RVA = "0x1070D70", Offset = "0x1070170", VA = "0x11070D70")]
				set
				{
				}
			}

			// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x1070D70", Offset = "0x1070170", VA = "0x11070D70")]
			private static void set_enabled_Injected(ref ParticleSystem.EmissionModule _unity_self, bool value)
			{
			}

			// Token: 0x04000001 RID: 1
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000001")]
			internal ParticleSystem m_ParticleSystem;
		}

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x2000004")]
		[RequiredByNativeCode]
		public struct Particle
		{
			// Token: 0x17000004 RID: 4
			// (set) Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000004")]
			[Obsolete]
			public float lifetime
			{
				[Token(Token = "0x600000D")]
				[Address(RVA = "0x1071110", Offset = "0x1070510", VA = "0x11071110")]
				set
				{
				}
			}

			// Token: 0x17000005 RID: 5
			// (set) Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000005")]
			public Vector3 position
			{
				[Token(Token = "0x600000E")]
				[Address(RVA = "0xA216C0", Offset = "0xA20AC0", VA = "0x10A216C0")]
				set
				{
				}
			}

			// Token: 0x17000006 RID: 6
			// (set) Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000006")]
			public Vector3 velocity
			{
				[Token(Token = "0x600000F")]
				[Address(RVA = "0xA8CF20", Offset = "0xA8C320", VA = "0x10A8CF20")]
				set
				{
				}
			}

			// Token: 0x17000007 RID: 7
			// (set) Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000007")]
			public float remainingLifetime
			{
				[Token(Token = "0x6000010")]
				[Address(RVA = "0x1071110", Offset = "0x1070510", VA = "0x11071110")]
				set
				{
				}
			}

			// Token: 0x17000008 RID: 8
			// (set) Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000008")]
			public float startLifetime
			{
				[Token(Token = "0x6000011")]
				[Address(RVA = "0x10711C0", Offset = "0x10705C0", VA = "0x110711C0")]
				set
				{
				}
			}

			// Token: 0x17000009 RID: 9
			// (set) Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000009")]
			public Color32 startColor
			{
				[Token(Token = "0x6000012")]
				[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
				set
				{
				}
			}

			// Token: 0x1700000A RID: 10
			// (set) Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700000A")]
			public uint randomSeed
			{
				[Token(Token = "0x6000013")]
				[Address(RVA = "0x1DBE80", Offset = "0x1DB280", VA = "0x101DBE80")]
				set
				{
				}
			}

			// Token: 0x1700000B RID: 11
			// (set) Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700000B")]
			public float startSize
			{
				[Token(Token = "0x6000014")]
				[Address(RVA = "0x10711E0", Offset = "0x10705E0", VA = "0x110711E0")]
				set
				{
				}
			}

			// Token: 0x1700000C RID: 12
			// (set) Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700000C")]
			public Vector3 rotation3D
			{
				[Token(Token = "0x6000015")]
				[Address(RVA = "0x1071130", Offset = "0x1070530", VA = "0x11071130")]
				set
				{
				}
			}

			// Token: 0x1700000D RID: 13
			// (set) Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700000D")]
			public Vector3 angularVelocity3D
			{
				[Token(Token = "0x6000016")]
				[Address(RVA = "0x1071080", Offset = "0x1070480", VA = "0x11071080")]
				set
				{
				}
			}

			// Token: 0x04000002 RID: 2
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000002")]
			private Vector3 m_Position;

			// Token: 0x04000003 RID: 3
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000003")]
			private Vector3 m_Velocity;

			// Token: 0x04000004 RID: 4
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000004")]
			private Vector3 m_AnimatedVelocity;

			// Token: 0x04000005 RID: 5
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000005")]
			private Vector3 m_InitialVelocity;

			// Token: 0x04000006 RID: 6
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000006")]
			private Vector3 m_AxisOfRotation;

			// Token: 0x04000007 RID: 7
			[FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x4000007")]
			private Vector3 m_Rotation;

			// Token: 0x04000008 RID: 8
			[FieldOffset(Offset = "0x48")]
			[Token(Token = "0x4000008")]
			private Vector3 m_AngularVelocity;

			// Token: 0x04000009 RID: 9
			[FieldOffset(Offset = "0x54")]
			[Token(Token = "0x4000009")]
			private Vector3 m_StartSize;

			// Token: 0x0400000A RID: 10
			[FieldOffset(Offset = "0x60")]
			[Token(Token = "0x400000A")]
			private Color32 m_StartColor;

			// Token: 0x0400000B RID: 11
			[FieldOffset(Offset = "0x64")]
			[Token(Token = "0x400000B")]
			private uint m_RandomSeed;

			// Token: 0x0400000C RID: 12
			[FieldOffset(Offset = "0x68")]
			[Token(Token = "0x400000C")]
			private uint m_ParentRandomSeed;

			// Token: 0x0400000D RID: 13
			[FieldOffset(Offset = "0x6C")]
			[Token(Token = "0x400000D")]
			private float m_Lifetime;

			// Token: 0x0400000E RID: 14
			[FieldOffset(Offset = "0x70")]
			[Token(Token = "0x400000E")]
			private float m_StartLifetime;

			// Token: 0x0400000F RID: 15
			[FieldOffset(Offset = "0x74")]
			[Token(Token = "0x400000F")]
			private int m_MeshIndex;

			// Token: 0x04000010 RID: 16
			[FieldOffset(Offset = "0x78")]
			[Token(Token = "0x4000010")]
			private float m_EmitAccumulator0;

			// Token: 0x04000011 RID: 17
			[FieldOffset(Offset = "0x7C")]
			[Token(Token = "0x4000011")]
			private float m_EmitAccumulator1;

			// Token: 0x04000012 RID: 18
			[FieldOffset(Offset = "0x80")]
			[Token(Token = "0x4000012")]
			private uint m_Flags;
		}

		// Token: 0x02000005 RID: 5
		[Token(Token = "0x2000005")]
		public struct EmitParams
		{
			// Token: 0x04000013 RID: 19
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000013")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x174A0", Offset = "0x168A0")]
			private ParticleSystem.Particle m_Particle;

			// Token: 0x04000014 RID: 20
			[FieldOffset(Offset = "0x84")]
			[Token(Token = "0x4000014")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x174D0", Offset = "0x168D0")]
			private bool m_PositionSet;

			// Token: 0x04000015 RID: 21
			[FieldOffset(Offset = "0x85")]
			[Token(Token = "0x4000015")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x17500", Offset = "0x16900")]
			private bool m_VelocitySet;

			// Token: 0x04000016 RID: 22
			[FieldOffset(Offset = "0x86")]
			[Token(Token = "0x4000016")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x17530", Offset = "0x16930")]
			private bool m_AxisOfRotationSet;

			// Token: 0x04000017 RID: 23
			[FieldOffset(Offset = "0x87")]
			[Token(Token = "0x4000017")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x175E0", Offset = "0x169E0")]
			private bool m_RotationSet;

			// Token: 0x04000018 RID: 24
			[FieldOffset(Offset = "0x88")]
			[Token(Token = "0x4000018")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x17640", Offset = "0x16A40")]
			private bool m_AngularVelocitySet;

			// Token: 0x04000019 RID: 25
			[FieldOffset(Offset = "0x89")]
			[Token(Token = "0x4000019")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x176A0", Offset = "0x16AA0")]
			private bool m_StartSizeSet;

			// Token: 0x0400001A RID: 26
			[FieldOffset(Offset = "0x8A")]
			[Token(Token = "0x400001A")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x17700", Offset = "0x16B00")]
			private bool m_StartColorSet;

			// Token: 0x0400001B RID: 27
			[FieldOffset(Offset = "0x8B")]
			[Token(Token = "0x400001B")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x17760", Offset = "0x16B60")]
			private bool m_RandomSeedSet;

			// Token: 0x0400001C RID: 28
			[FieldOffset(Offset = "0x8C")]
			[Token(Token = "0x400001C")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x17790", Offset = "0x16B90")]
			private bool m_StartLifetimeSet;

			// Token: 0x0400001D RID: 29
			[FieldOffset(Offset = "0x8D")]
			[Token(Token = "0x400001D")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x17840", Offset = "0x16C40")]
			private bool m_MeshIndexSet;

			// Token: 0x0400001E RID: 30
			[FieldOffset(Offset = "0x8E")]
			[Token(Token = "0x400001E")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x17870", Offset = "0x16C70")]
			private bool m_ApplyShapeToPosition;
		}
	}
}
