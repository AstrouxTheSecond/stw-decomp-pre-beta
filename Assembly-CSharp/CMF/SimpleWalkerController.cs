using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000127 RID: 295
	[Token(Token = "0x2000127")]
	public class SimpleWalkerController : Controller
	{
		// Token: 0x06003350 RID: 13136 RVA: 0x00128C60 File Offset: 0x00126E60
		[Token(Token = "0x6003350")]
		[Address(RVA = "0x7056D0", Offset = "0x704AD0", VA = "0x107056D0")]
		private void BDNKGOEGILL()
		{
			if (this.OnJump != 0)
			{
			}
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x00128C78 File Offset: 0x00126E78
		[Token(Token = "0x6003351")]
		[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0", Slot = "7")]
		public virtual bool DGADCJANKMF()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x00128C8C File Offset: 0x00126E8C
		[Token(Token = "0x6003352")]
		[Address(RVA = "0x706D90", Offset = "0x706190", VA = "0x10706D90")]
		private Vector3 PLMEGNAPNHE()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x00128D6C File Offset: 0x00126F6C
		[Token(Token = "0x6003353")]
		[Address(RVA = "0x7072E0", Offset = "0x7066E0", VA = "0x107072E0")]
		public SimpleWalkerController()
		{
			float z = Vector3.zero.z;
			this.ADFPKPJJEPI.z = z;
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003354")]
		[Address(RVA = "0x705D00", Offset = "0x705100", VA = "0x10705D00", Slot = "8")]
		public virtual Vector3 HCKKPBHAPPB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x00128DB4 File Offset: 0x00126FB4
		[Token(Token = "0x6003355")]
		[Address(RVA = "0x706A90", Offset = "0x705E90", VA = "0x10706A90")]
		private void OJACNJBBJMF()
		{
			this.NEMDOPNGLAK.DIHNENFAFCB();
			if (!this.AOOIFMIKMDE && this.NEMDOPNGLAK.AOOIFMIKMDE)
			{
				Controller.OJKGBPPDEGI onLand = this.OnLand;
				if (onLand != 0)
				{
					Vector3 igbjapaeell;
					onLand(igbjapaeell);
				}
			}
			bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
			this.AOOIFMIKMDE = aooifmikmde;
			float z = Vector3.zero.z;
			float num = this.movementSpeed;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			Vector3 vector3;
			vector3.x = z3;
			vector3.z = z2;
			float ingdlgcgphb = this.INGDLGCGPHB;
			Vector3 vector4;
			float z4 = vector4.z;
			if (this.AOOIFMIKMDE)
			{
				this.INGDLGCGPHB = 1039f;
			}
			float deltaTime = Time.deltaTime;
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			bool flag;
			CharacterInput blabljfobab2;
			if (flag && this.AOOIFMIKMDE)
			{
				blabljfobab2 = this.BLABLJFOBAB;
				if (this.OnJump != 0)
				{
					float z5 = this.ADFPKPJJEPI.z;
					blabljfobab2.m_CachedPtr = (IntPtr)z5;
				}
				float ingdlgcgphb2 = this.jumpSpeed;
				this.INGDLGCGPHB = ingdlgcgphb2;
				this.AOOIFMIKMDE = false;
			}
			Vector3 up = this.MELMJJADPFG.up;
			float ingdlgcgphb3 = this.INGDLGCGPHB;
			Vector3 vector5;
			float z6 = vector5.z;
			blabljfobab2.m_CachedPtr = (IntPtr)z6;
			Mover nemdopnglak = this.NEMDOPNGLAK;
			Vector3 vector6;
			float z7 = vector6.z;
			this.ADFPKPJJEPI.z = z7;
			bool aooifmikmde2 = this.AOOIFMIKMDE;
			nemdopnglak.IEMGENCHKNB = aooifmikmde2;
			Mover nemdopnglak2 = this.NEMDOPNGLAK;
			Vector3 vector7;
			vector7.y = z6;
			nemdopnglak2.CPIBNHBDHJL(vector7);
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x00128F38 File Offset: 0x00127138
		[Token(Token = "0x6003356")]
		[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0", Slot = "6")]
		public override bool IsGrounded()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x00128F4C File Offset: 0x0012714C
		[Token(Token = "0x6003357")]
		[Address(RVA = "0x706210", Offset = "0x705610", VA = "0x10706210")]
		private Vector3 HOADBFPMNKL()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003358")]
		[Address(RVA = "0x705D00", Offset = "0x705100", VA = "0x10705D00", Slot = "4")]
		public override Vector3 GetVelocity()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x0012902C File Offset: 0x0012722C
		[Token(Token = "0x6003359")]
		[Address(RVA = "0x7056D0", Offset = "0x704AD0", VA = "0x107056D0")]
		private void ALJMMBMEHME()
		{
			if (this.OnJump != 0)
			{
			}
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x00129044 File Offset: 0x00127244
		[Token(Token = "0x600335A")]
		[Address(RVA = "0x7056D0", Offset = "0x704AD0", VA = "0x107056D0")]
		private void DNMIMNGDJKF()
		{
			if (this.OnJump != 0)
			{
			}
		}

		// Token: 0x0600335B RID: 13147 RVA: 0x0012905C File Offset: 0x0012725C
		[Token(Token = "0x600335B")]
		[Address(RVA = "0x7056D0", Offset = "0x704AD0", VA = "0x107056D0")]
		private void NANNMMCAIPJ()
		{
			if (this.OnJump != 0)
			{
			}
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x00129074 File Offset: 0x00127274
		[Token(Token = "0x600335C")]
		[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0", Slot = "9")]
		public virtual bool JJKHDGJBMDH()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600335D")]
		[Address(RVA = "0x705D00", Offset = "0x705100", VA = "0x10705D00", Slot = "5")]
		public override Vector3 GetMovementVelocity()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x00129088 File Offset: 0x00127288
		[Token(Token = "0x600335E")]
		[Address(RVA = "0x707280", Offset = "0x706680", VA = "0x10707280")]
		private void Start()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x001290C0 File Offset: 0x001272C0
		[Token(Token = "0x600335F")]
		[Address(RVA = "0x706700", Offset = "0x705B00", VA = "0x10706700")]
		private void PBKAMGNPEFF(Vector3 AGAPGBDHOBP)
		{
			if (this.OnLand != 0)
			{
			}
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x001290D8 File Offset: 0x001272D8
		[Token(Token = "0x6003360")]
		[Address(RVA = "0x7056D0", Offset = "0x704AD0", VA = "0x107056D0")]
		private void JHJPMNIMBMN()
		{
			if (this.OnJump != 0)
			{
			}
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x001290F0 File Offset: 0x001272F0
		[Token(Token = "0x6003361")]
		[Address(RVA = "0x705700", Offset = "0x704B00", VA = "0x10705700")]
		private void DACJOEMCCAM()
		{
			this.NEMDOPNGLAK.CIKCKHIPEGP();
			if (!this.AOOIFMIKMDE && this.NEMDOPNGLAK.AOOIFMIKMDE)
			{
				Controller.OJKGBPPDEGI onLand = this.OnLand;
				if (onLand != 0)
				{
					Vector3 igbjapaeell;
					onLand(igbjapaeell);
				}
			}
			bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
			this.AOOIFMIKMDE = aooifmikmde;
			float z = Vector3.zero.z;
			float num = this.movementSpeed;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			Vector3 vector3;
			vector3.x = z3;
			vector3.z = z2;
			float ingdlgcgphb = this.INGDLGCGPHB;
			Vector3 vector4;
			float z4 = vector4.z;
			if (this.AOOIFMIKMDE)
			{
				this.INGDLGCGPHB = 559f;
			}
			float deltaTime = Time.deltaTime;
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			bool flag;
			CharacterInput blabljfobab2;
			if (flag && this.AOOIFMIKMDE)
			{
				blabljfobab2 = this.BLABLJFOBAB;
				if (this.OnJump != 0)
				{
					float z5 = this.ADFPKPJJEPI.z;
					blabljfobab2.m_CachedPtr = (IntPtr)z5;
				}
				float ingdlgcgphb2 = this.jumpSpeed;
				this.INGDLGCGPHB = ingdlgcgphb2;
				this.AOOIFMIKMDE = true;
			}
			Vector3 up = this.MELMJJADPFG.up;
			float ingdlgcgphb3 = this.INGDLGCGPHB;
			Vector3 vector5;
			float z6 = vector5.z;
			blabljfobab2.m_CachedPtr = (IntPtr)z6;
			Mover nemdopnglak = this.NEMDOPNGLAK;
			Vector3 vector6;
			float z7 = vector6.z;
			this.ADFPKPJJEPI.z = z7;
			bool aooifmikmde2 = this.AOOIFMIKMDE;
			nemdopnglak.IEMGENCHKNB = aooifmikmde2;
			Mover nemdopnglak2 = this.NEMDOPNGLAK;
			Vector3 vector7;
			vector7.y = z6;
			nemdopnglak2.SetVelocity(vector7);
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x00129274 File Offset: 0x00127474
		[Token(Token = "0x6003362")]
		[Address(RVA = "0x705A00", Offset = "0x704E00", VA = "0x10705A00")]
		private void FixedUpdate()
		{
			this.NEMDOPNGLAK.CheckForGround();
			if (!this.AOOIFMIKMDE && this.NEMDOPNGLAK.AOOIFMIKMDE)
			{
				Controller.OJKGBPPDEGI onLand = this.OnLand;
				if (onLand != 0)
				{
					Vector3 igbjapaeell;
					onLand(igbjapaeell);
				}
			}
			bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
			this.AOOIFMIKMDE = aooifmikmde;
			float z = Vector3.zero.z;
			float num = this.movementSpeed;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			Vector3 vector3;
			vector3.x = z3;
			vector3.z = z2;
			float ingdlgcgphb = this.INGDLGCGPHB;
			Vector3 vector4;
			float z4 = vector4.z;
			if (this.AOOIFMIKMDE)
			{
				this.INGDLGCGPHB = 0f;
			}
			float deltaTime = Time.deltaTime;
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			bool flag;
			CharacterInput blabljfobab2;
			if (flag && this.AOOIFMIKMDE)
			{
				blabljfobab2 = this.BLABLJFOBAB;
				if (this.OnJump != 0)
				{
					float z5 = this.ADFPKPJJEPI.z;
					blabljfobab2.m_CachedPtr = (IntPtr)z5;
				}
				float ingdlgcgphb2 = this.jumpSpeed;
				this.INGDLGCGPHB = ingdlgcgphb2;
				this.AOOIFMIKMDE = false;
			}
			Vector3 up = this.MELMJJADPFG.up;
			float ingdlgcgphb3 = this.INGDLGCGPHB;
			Vector3 vector5;
			float z6 = vector5.z;
			blabljfobab2.m_CachedPtr = (IntPtr)z6;
			Mover nemdopnglak = this.NEMDOPNGLAK;
			Vector3 vector6;
			float z7 = vector6.z;
			this.ADFPKPJJEPI.z = z7;
			bool aooifmikmde2 = this.AOOIFMIKMDE;
			nemdopnglak.IEMGENCHKNB = aooifmikmde2;
			Mover nemdopnglak2 = this.NEMDOPNGLAK;
			Vector3 vector7;
			vector7.y = z6;
			nemdopnglak2.SetVelocity(vector7);
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x001293F8 File Offset: 0x001275F8
		[Token(Token = "0x6003363")]
		[Address(RVA = "0x705D20", Offset = "0x705120", VA = "0x10705D20")]
		private Vector3 HHKLBPICNBG()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x001294D8 File Offset: 0x001276D8
		[Token(Token = "0x6003364")]
		[Address(RVA = "0x706790", Offset = "0x705B90", VA = "0x10706790")]
		private void MCALMIIFDHP()
		{
			this.NEMDOPNGLAK.NEDIMBALKBG();
			if (!this.AOOIFMIKMDE && this.NEMDOPNGLAK.AOOIFMIKMDE)
			{
				Controller.OJKGBPPDEGI onLand = this.OnLand;
				if (onLand != 0)
				{
					Vector3 igbjapaeell;
					onLand(igbjapaeell);
				}
			}
			bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
			this.AOOIFMIKMDE = aooifmikmde;
			float z = Vector3.zero.z;
			float num = this.movementSpeed;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			Vector3 vector3;
			vector3.x = z3;
			vector3.z = z2;
			float ingdlgcgphb = this.INGDLGCGPHB;
			Vector3 vector4;
			float z4 = vector4.z;
			if (this.AOOIFMIKMDE)
			{
				this.INGDLGCGPHB = 812f;
			}
			float deltaTime = Time.deltaTime;
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			bool flag;
			CharacterInput blabljfobab2;
			if (flag && this.AOOIFMIKMDE)
			{
				blabljfobab2 = this.BLABLJFOBAB;
				if (this.OnJump != 0)
				{
					float z5 = this.ADFPKPJJEPI.z;
					blabljfobab2.m_CachedPtr = (IntPtr)z5;
				}
				float ingdlgcgphb2 = this.jumpSpeed;
				this.INGDLGCGPHB = ingdlgcgphb2;
				this.AOOIFMIKMDE = false;
			}
			Vector3 up = this.MELMJJADPFG.up;
			float ingdlgcgphb3 = this.INGDLGCGPHB;
			Vector3 vector5;
			float z6 = vector5.z;
			blabljfobab2.m_CachedPtr = (IntPtr)z6;
			Mover nemdopnglak = this.NEMDOPNGLAK;
			Vector3 vector6;
			float z7 = vector6.z;
			this.ADFPKPJJEPI.z = z7;
			bool aooifmikmde2 = this.AOOIFMIKMDE;
			nemdopnglak.IEMGENCHKNB = aooifmikmde2;
			Mover nemdopnglak2 = this.NEMDOPNGLAK;
			Vector3 vector7;
			vector7.y = z6;
			nemdopnglak2.DDCACPEOOKN(vector7);
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x0012965C File Offset: 0x0012785C
		[Token(Token = "0x6003365")]
		[Address(RVA = "0x706730", Offset = "0x705B30", VA = "0x10706730")]
		private void LDGGALIDJLM()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x00129694 File Offset: 0x00127894
		[Token(Token = "0x6003366")]
		[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0", Slot = "10")]
		public virtual bool AEMAFPGOHBK()
		{
			return this.AOOIFMIKMDE;
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x001296A8 File Offset: 0x001278A8
		[Token(Token = "0x6003367")]
		[Address(RVA = "0x706700", Offset = "0x705B00", VA = "0x10706700")]
		private void IJGLMCPJHCP(Vector3 AGAPGBDHOBP)
		{
			if (this.OnLand != 0)
			{
			}
		}

		// Token: 0x04000865 RID: 2149
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000865")]
		private Mover NEMDOPNGLAK;

		// Token: 0x04000866 RID: 2150
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000866")]
		private float INGDLGCGPHB;

		// Token: 0x04000867 RID: 2151
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000867")]
		private bool AOOIFMIKMDE;

		// Token: 0x04000868 RID: 2152
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000868")]
		public float movementSpeed = 7f;

		// Token: 0x04000869 RID: 2153
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000869")]
		public float jumpSpeed = 10f;

		// Token: 0x0400086A RID: 2154
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400086A")]
		public float gravity = 10f;

		// Token: 0x0400086B RID: 2155
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400086B")]
		private Vector3 ADFPKPJJEPI;

		// Token: 0x0400086C RID: 2156
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400086C")]
		public Transform cameraTransform;

		// Token: 0x0400086D RID: 2157
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400086D")]
		private CharacterInput BLABLJFOBAB;

		// Token: 0x0400086E RID: 2158
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400086E")]
		private Transform MELMJJADPFG;
	}
}
