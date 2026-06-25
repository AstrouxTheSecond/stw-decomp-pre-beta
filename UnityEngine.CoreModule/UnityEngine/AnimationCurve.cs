using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200002B RID: 43
	[Token(Token = "0x200002B")]
	[RequiredByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x40860", Offset = "0x3FC60")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x40860", Offset = "0x3FC60")]
	[StructLayout(0)]
	public class AnimationCurve : IEquatable<AnimationCurve>
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000039")]
		[Address(RVA = "0xA8A2B0", Offset = "0xA896B0", VA = "0x10A8A2B0")]
		[FreeFunction]
		private static void Internal_Destroy(IntPtr ptr)
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x600003A")]
		[Address(RVA = "0xA8A280", Offset = "0xA89680", VA = "0x10A8A280")]
		[FreeFunction]
		private static IntPtr Internal_Create(Keyframe[] keys)
		{
			return 0;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x600003B")]
		[Address(RVA = "0xA8A2E0", Offset = "0xA896E0", VA = "0x10A8A2E0")]
		[FreeFunction]
		private bool Internal_Equals(IntPtr other)
		{
			return default(bool);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003C")]
		[Address(RVA = "0xA8A110", Offset = "0xA89510", VA = "0x10A8A110", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x600003D")]
		[Address(RVA = "0xA8A0D0", Offset = "0xA894D0", VA = "0x10A8A0D0")]
		[ThreadSafe]
		public float Evaluate(float time)
		{
			return 0f;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000006")]
		public Keyframe[] keys
		{
			[Token(Token = "0x600003E")]
			[Address(RVA = "0xA8A250", Offset = "0xA89650", VA = "0x10A8A250")]
			get
			{
				return null;
			}
			[Token(Token = "0x600003F")]
			[Address(RVA = "0xA8A310", Offset = "0xA89710", VA = "0x10A8A310")]
			set
			{
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x6000040")]
		[Address(RVA = "0xA89ED0", Offset = "0xA892D0", VA = "0x10A89ED0")]
		public int AddKey(Keyframe key)
		{
			return 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x6000041")]
		[Address(RVA = "0xA89EA0", Offset = "0xA892A0", VA = "0x10A89EA0")]
		[NativeMethod]
		private int AddKey_Internal(Keyframe key)
		{
			return 0;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x17000007")]
		public Keyframe Item
		{
			[Token(Token = "0x6000042")]
			[Address(RVA = "0xA8A3C0", Offset = "0xA897C0", VA = "0x10A8A3C0")]
			get
			{
				return default(Keyframe);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x17000008")]
		public int length
		{
			[Token(Token = "0x6000043")]
			[Address(RVA = "0xA8A440", Offset = "0xA89840", VA = "0x10A8A440")]
			[NativeMethod]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000044")]
		[Address(RVA = "0xA8A310", Offset = "0xA89710", VA = "0x10A8A310")]
		[FreeFunction]
		private void SetKeys(Keyframe[] keys)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000045")]
		[Address(RVA = "0xA8A200", Offset = "0xA89600", VA = "0x10A8A200")]
		[FreeFunction]
		[NativeThrows]
		private Keyframe GetKey(int index)
		{
			return default(Keyframe);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000046")]
		[Address(RVA = "0xA8A250", Offset = "0xA89650", VA = "0x10A8A250")]
		[FreeFunction]
		private Keyframe[] GetKeys()
		{
			return null;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0xA8A380", Offset = "0xA89780", VA = "0x10A8A380")]
		public AnimationCurve(params Keyframe[] keys)
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0xA8A340", Offset = "0xA89740", VA = "0x10A8A340")]
		[RequiredByNativeCode]
		public AnimationCurve()
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000049")]
		[Address(RVA = "0xA89F30", Offset = "0xA89330", VA = "0x10A89F30", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x600004A")]
		[Address(RVA = "0xA8A040", Offset = "0xA89440", VA = "0x10A8A040", Slot = "4")]
		public bool Equals(AnimationCurve other)
		{
			return default(bool);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x8811A0", Offset = "0x8805A0", VA = "0x108811A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x600004C")]
		[Address(RVA = "0xA89E70", Offset = "0xA89270", VA = "0x10A89E70")]
		private int AddKey_Internal_Injected(ref Keyframe key)
		{
			return 0;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004D")]
		[Address(RVA = "0xA8A1D0", Offset = "0xA895D0", VA = "0x10A8A1D0")]
		private void GetKey_Injected(int index, out Keyframe ret)
		{
		}

		// Token: 0x04000062 RID: 98
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000062")]
		internal IntPtr m_Ptr;
	}
}
