using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000119 RID: 281
	[Token(Token = "0x2000119")]
	public class AnimationControl : MonoBehaviour
	{
		// Token: 0x060030DC RID: 12508 RVA: 0x0011A2A4 File Offset: 0x001184A4
		[Token(Token = "0x60030DC")]
		[Address(RVA = "0xCEB2C0", Offset = "0xCEA6C0", VA = "0x10CEB2C0")]
		private void IIPBFABCJLJ()
		{
			Controller component = base.GetComponent<Controller>();
			this.AMJCAGOGOEP = component;
			Animator componentInChildren = base.GetComponentInChildren<Animator>();
			this.JKCGNFBIGIG = componentInChildren;
			Transform transform = componentInChildren.transform;
			this.MKDGMFHHFOA = transform;
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x0011A2F0 File Offset: 0x001184F0
		[Token(Token = "0x60030DD")]
		[Address(RVA = "0xCEBCA0", Offset = "0xCEB0A0", VA = "0x10CEBCA0")]
		private void LEJIMLDKLMB()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("RPC SyncChangeCharacter called on server.", z2);
			this.JKCGNFBIGIG.SetFloat("DetectionEvent", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("_Distortion", value);
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x0011A3F4 File Offset: 0x001185F4
		[Token(Token = "0x60030DE")]
		[Address(RVA = "0xCECAD0", Offset = "0xCEBED0", VA = "0x10CECAD0")]
		private void OnDisable()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x0011A448 File Offset: 0x00118648
		[Token(Token = "0x60030DF")]
		[Address(RVA = "0xCEB680", Offset = "0xCEAA80", VA = "0x10CEB680")]
		private void JMFLEIEHBGO()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x0011A49C File Offset: 0x0011869C
		[Token(Token = "0x60030E0")]
		[Address(RVA = "0xCE9C60", Offset = "0xCE9060", VA = "0x10CE9C60")]
		private void AOGOOHCJHEL()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("_WaterShallowColor", z2);
			this.JKCGNFBIGIG.SetFloat("|", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("FurColorG", value);
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x0011A5A0 File Offset: 0x001187A0
		[Token(Token = "0x60030E1")]
		[Address(RVA = "0xCEA4B0", Offset = "0xCE98B0", VA = "0x10CEA4B0")]
		private void EBAKCLKDODA()
		{
			Controller component = base.GetComponent<Controller>();
			this.AMJCAGOGOEP = component;
			Animator componentInChildren = base.GetComponentInChildren<Animator>();
			this.JKCGNFBIGIG = componentInChildren;
			Transform transform = componentInChildren.transform;
			this.MKDGMFHHFOA = transform;
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x0011A5EC File Offset: 0x001187EC
		[Token(Token = "0x60030E2")]
		[Address(RVA = "0xCEC340", Offset = "0xCEB740", VA = "0x10CEC340")]
		private void LOFBKHJHPNM()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60030E3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void AFMIMPIPBNF(Vector3 KDNMLNFMAMB)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x0011A640 File Offset: 0x00118840
		[Token(Token = "0x60030E4")]
		[Address(RVA = "0xCED1E0", Offset = "0xCEC5E0", VA = "0x10CED1E0")]
		public AnimationControl()
		{
			float z = Vector3.zero.z;
			this.MDPHMCJBANH.z = z;
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x0011A670 File Offset: 0x00118870
		[Token(Token = "0x60030E5")]
		[Address(RVA = "0xCEABC0", Offset = "0xCE9FC0", VA = "0x10CEABC0")]
		private void FHGLGFFAHOM(Vector3 KDNMLNFMAMB)
		{
			Animator jkcgnfbigig;
			do
			{
				jkcgnfbigig = this.JKCGNFBIGIG;
			}
			while (jkcgnfbigig == 0);
			jkcgnfbigig.SetTrigger("OnLand");
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x0011A694 File Offset: 0x00118894
		[Token(Token = "0x60030E6")]
		[Address(RVA = "0xCECDA0", Offset = "0xCEC1A0", VA = "0x10CECDA0")]
		private void POMAPPANCHA()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x0011A6E8 File Offset: 0x001188E8
		[Token(Token = "0x60030E7")]
		[Address(RVA = "0xCEA020", Offset = "0xCE9420", VA = "0x10CEA020")]
		private void BFAKFEHBNNE()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI a;
				Controller.OJKGBPPDEGI b;
				Delegate @delegate = Delegate.Combine(a, b);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI a2;
					Controller.OJKGBPPDEGI b2;
					delegate2 = Delegate.Combine(a2, b2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60030E8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void FFHIMDCNGNJ(Vector3 KDNMLNFMAMB)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x0011A73C File Offset: 0x0011893C
		[Token(Token = "0x60030E9")]
		[Address(RVA = "0xCEB770", Offset = "0xCEAB70", VA = "0x10CEB770")]
		private void JNPHNGEAPOA()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("_Linecount", z2);
			this.JKCGNFBIGIG.SetFloat("Menu", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("Hidden/Post FX/FXAA", value);
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60030EA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void JFCDJHEFJMH(Vector3 KDNMLNFMAMB)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60030EB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void DBDLBGILOHI(Vector3 KDNMLNFMAMB)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x0011A840 File Offset: 0x00118A40
		[Token(Token = "0x60030EC")]
		[Address(RVA = "0xCEC430", Offset = "0xCEB830", VA = "0x10CEC430")]
		private void NIFNPLFEJLH()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("Water Shadow Mask", z2);
			this.JKCGNFBIGIG.SetFloat("CameraFilterPack/Blur_Blurry", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("Prefab Name: ", value);
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x0011A944 File Offset: 0x00118B44
		[Token(Token = "0x60030ED")]
		[Address(RVA = "0xCEAD50", Offset = "0xCEA150", VA = "0x10CEAD50")]
		private void GMACNHKKAIN()
		{
			Controller component = base.GetComponent<Controller>();
			this.AMJCAGOGOEP = component;
			Animator componentInChildren = base.GetComponentInChildren<Animator>();
			this.JKCGNFBIGIG = componentInChildren;
			Transform transform = componentInChildren.transform;
			this.MKDGMFHHFOA = transform;
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x0011A990 File Offset: 0x00118B90
		[Token(Token = "0x60030EE")]
		[Address(RVA = "0xCE9B70", Offset = "0xCE8F70", VA = "0x10CE9B70")]
		private void AJMECFAPEPP()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x0011A9E4 File Offset: 0x00118BE4
		[Token(Token = "0x60030EF")]
		[Address(RVA = "0xCEA520", Offset = "0xCE9920", VA = "0x10CEA520")]
		private void FFCBLLCCPLP()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("RPC SyncChangeCharacter called on server.", z2);
			this.JKCGNFBIGIG.SetFloat("Attempt change to ", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("Chat", value);
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x0011AAE8 File Offset: 0x00118CE8
		[Token(Token = "0x60030F0")]
		[Address(RVA = "0xCEB180", Offset = "0xCEA580", VA = "0x10CEB180")]
		private void IEFKKIHOHOK()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x0011AB3C File Offset: 0x00118D3C
		[Token(Token = "0x60030F1")]
		[Address(RVA = "0xCECCB0", Offset = "0xCEC0B0", VA = "0x10CECCB0")]
		private void PMLFDCIOEAC()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI a;
				Controller.OJKGBPPDEGI b;
				Delegate @delegate = Delegate.Combine(a, b);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI a2;
					Controller.OJKGBPPDEGI b2;
					delegate2 = Delegate.Combine(a2, b2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x0011AB90 File Offset: 0x00118D90
		[Token(Token = "0x60030F2")]
		[Address(RVA = "0xCE9FB0", Offset = "0xCE93B0", VA = "0x10CE9FB0")]
		private void Awake()
		{
			Controller component = base.GetComponent<Controller>();
			this.AMJCAGOGOEP = component;
			Animator componentInChildren = base.GetComponentInChildren<Animator>();
			this.JKCGNFBIGIG = componentInChildren;
			Transform transform = componentInChildren.transform;
			this.MKDGMFHHFOA = transform;
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x0011ABDC File Offset: 0x00118DDC
		[Token(Token = "0x60030F3")]
		[Address(RVA = "0xCEA160", Offset = "0xCE9560", VA = "0x10CEA160")]
		private void DENDFOFMAAD()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("Sprint", z2);
			this.JKCGNFBIGIG.SetFloat("STARTLOCATION", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("o", value);
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x0011ACE0 File Offset: 0x00118EE0
		[Token(Token = "0x60030F4")]
		[Address(RVA = "0xCE9A30", Offset = "0xCE8E30", VA = "0x10CE9A30")]
		private void AACKABMGHDL(Vector3 KDNMLNFMAMB)
		{
			Animator jkcgnfbigig;
			do
			{
				jkcgnfbigig = this.JKCGNFBIGIG;
			}
			while (jkcgnfbigig == 0);
			jkcgnfbigig.SetTrigger("_Red_R");
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x0011AD04 File Offset: 0x00118F04
		[Token(Token = "0x60030F5")]
		[Address(RVA = "0xCEBFF0", Offset = "0xCEB3F0", VA = "0x10CEBFF0")]
		private void LNELGMMGGKB()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("", z2);
			this.JKCGNFBIGIG.SetFloat("_WaveSize", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool(" Players in area", value);
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x0011AE08 File Offset: 0x00119008
		[Token(Token = "0x60030F6")]
		[Address(RVA = "0xCEADC0", Offset = "0xCEA1C0", VA = "0x10CEADC0")]
		private void GMMHNKIEMDM()
		{
			Controller component = base.GetComponent<Controller>();
			this.AMJCAGOGOEP = component;
			Animator componentInChildren = base.GetComponentInChildren<Animator>();
			this.JKCGNFBIGIG = componentInChildren;
			Transform transform = componentInChildren.transform;
			this.MKDGMFHHFOA = transform;
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x0011AE54 File Offset: 0x00119054
		[Token(Token = "0x60030F7")]
		[Address(RVA = "0xCEB330", Offset = "0xCEA730", VA = "0x10CEB330")]
		private void ILKDMKGCPMN()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("_TimeX", z2);
			this.JKCGNFBIGIG.SetFloat("_USE_VC_INTERSECTION", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("_AO_DepthMipmap", value);
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x0011AF58 File Offset: 0x00119158
		[Token(Token = "0x60030F8")]
		[Address(RVA = "0xCEBBB0", Offset = "0xCEAFB0", VA = "0x10CEBBB0")]
		private void LCIHBFKEPEL()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x0011AFAC File Offset: 0x001191AC
		[Token(Token = "0x60030F9")]
		[Address(RVA = "0xCEA110", Offset = "0xCE9510", VA = "0x10CEA110")]
		private void BIMEIAFLPBJ(Vector3 KDNMLNFMAMB)
		{
			Animator jkcgnfbigig;
			do
			{
				jkcgnfbigig = this.JKCGNFBIGIG;
			}
			while (jkcgnfbigig == 0);
			jkcgnfbigig.SetTrigger("Custards");
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x0011AFD0 File Offset: 0x001191D0
		[Token(Token = "0x60030FA")]
		[Address(RVA = "0xCEBAC0", Offset = "0xCEAEC0", VA = "0x10CEBAC0")]
		private void KLNGOJBOJNF()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x0011B024 File Offset: 0x00119224
		[Token(Token = "0x60030FB")]
		[Address(RVA = "0xCEAC10", Offset = "0xCEA010", VA = "0x10CEAC10")]
		private void GAHFEBBDMIN(Vector3 KDNMLNFMAMB)
		{
			Animator jkcgnfbigig;
			do
			{
				jkcgnfbigig = this.JKCGNFBIGIG;
			}
			while (jkcgnfbigig == 0);
			jkcgnfbigig.SetTrigger("CameraFilterPack/TV_VHS");
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x0011B048 File Offset: 0x00119248
		[Token(Token = "0x60030FC")]
		[Address(RVA = "0xCEB270", Offset = "0xCEA670", VA = "0x10CEB270")]
		private void IENMBHNHOEP(Vector3 KDNMLNFMAMB)
		{
			Animator jkcgnfbigig;
			do
			{
				jkcgnfbigig = this.JKCGNFBIGIG;
			}
			while (jkcgnfbigig == 0);
			jkcgnfbigig.SetTrigger("OnPointerClick");
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60030FD")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void HPDEHNEHFMA(Vector3 KDNMLNFMAMB)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0011B06C File Offset: 0x0011926C
		[Token(Token = "0x60030FE")]
		[Address(RVA = "0xCEC780", Offset = "0xCEBB80", VA = "0x10CEC780")]
		private void OMMCKLLMABK()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("FurColorR", z2);
			this.JKCGNFBIGIG.SetFloat("SANDBOX", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("OnPointerClick", value);
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60030FF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void KCIGEPGOBMP(Vector3 KDNMLNFMAMB)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003100")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void DHGEOKOFGCB(Vector3 KDNMLNFMAMB)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x0011B170 File Offset: 0x00119370
		[Token(Token = "0x6003101")]
		[Address(RVA = "0xCECBC0", Offset = "0xCEBFC0", VA = "0x10CECBC0")]
		private void OnEnable()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI a;
				Controller.OJKGBPPDEGI b;
				Delegate @delegate = Delegate.Combine(a, b);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI a2;
					Controller.OJKGBPPDEGI b2;
					delegate2 = Delegate.Combine(a2, b2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x0011B1C4 File Offset: 0x001193C4
		[Token(Token = "0x6003102")]
		[Address(RVA = "0xCECE90", Offset = "0xCEC290", VA = "0x10CECE90")]
		private void Update()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("VerticalSpeed", z2);
			this.JKCGNFBIGIG.SetFloat("HorizontalSpeed", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("IsStrafing", value);
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x0011B2C8 File Offset: 0x001194C8
		[Token(Token = "0x6003103")]
		[Address(RVA = "0xCEAE30", Offset = "0xCEA230", VA = "0x10CEAE30")]
		private void HDDNPPLHDLJ()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("*", z2);
			this.JKCGNFBIGIG.SetFloat("_ScreenResolution", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("", value);
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x0011B3CC File Offset: 0x001195CC
		[Token(Token = "0x6003104")]
		[Address(RVA = "0xCEA870", Offset = "0xCE9C70", VA = "0x10CEA870")]
		private void FHBCNJKAAAK()
		{
			Controller amjcagogoep = this.AMJCAGOGOEP;
			float z = this.MELMJJADPFG.up.z;
			amjcagogoep.m_CachedPtr = (IntPtr)z;
			Vector3 vector;
			float z2 = vector.z;
			float pjopmghchjc = this.PJOPMGHCHJC;
			float z3 = this.MDPHMCJBANH.z;
			Animator jkcgnfbigig = this.JKCGNFBIGIG;
			Vector3 vector2;
			float z4 = vector2.z;
			this.MDPHMCJBANH.z = z4;
			Vector3 vector3;
			float z5 = vector3.z;
			float z6 = this.MELMJJADPFG.up.z;
			jkcgnfbigig.SetFloat("NetworkManager", z2);
			this.JKCGNFBIGIG.SetFloat("_FXColor", z2);
			if (this.useStrafeAnimations)
			{
				Transform mkdgmfhhfoa = this.MKDGMFHHFOA;
				Animator jkcgnfbigig2 = this.JKCGNFBIGIG;
				Vector3 vector4;
				float z7 = vector4.z;
				Animator jkcgnfbigig3 = this.JKCGNFBIGIG;
			}
			Controller amjcagogoep2 = this.AMJCAGOGOEP;
			Animator jkcgnfbigig4 = this.JKCGNFBIGIG;
			Animator jkcgnfbigig5 = this.JKCGNFBIGIG;
			bool value = this.useStrafeAnimations;
			jkcgnfbigig5.SetBool("_Glossiness", value);
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x0011B4D0 File Offset: 0x001196D0
		[Token(Token = "0x6003105")]
		[Address(RVA = "0xCEAC60", Offset = "0xCEA060", VA = "0x10CEAC60")]
		private void GJCICEPDOMD()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x0011B524 File Offset: 0x00119724
		[Token(Token = "0x6003106")]
		[Address(RVA = "0xCE9A80", Offset = "0xCE8E80", VA = "0x10CE9A80")]
		private void AJEDJMMHPBG()
		{
			Delegate delegate2;
			for (;;)
			{
				Controller amjcagogoep = this.AMJCAGOGOEP;
				Controller.OJKGBPPDEGI source;
				Controller.OJKGBPPDEGI value;
				Delegate @delegate = Delegate.Remove(source, value);
				if (@delegate == 0 || @delegate != 0)
				{
					Controller amjcagogoep2 = this.AMJCAGOGOEP;
					Controller.OJKGBPPDEGI source2;
					Controller.OJKGBPPDEGI value2;
					delegate2 = Delegate.Remove(source2, value2);
					if (delegate2 == 0 || delegate2 != 0)
					{
						break;
					}
				}
			}
			Controller controller;
			controller.OnJump = delegate2;
		}

		// Token: 0x04000802 RID: 2050
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000802")]
		private Controller AMJCAGOGOEP;

		// Token: 0x04000803 RID: 2051
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000803")]
		private Animator JKCGNFBIGIG;

		// Token: 0x04000804 RID: 2052
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000804")]
		private Transform MKDGMFHHFOA;

		// Token: 0x04000805 RID: 2053
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000805")]
		private Transform MELMJJADPFG;

		// Token: 0x04000806 RID: 2054
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000806")]
		public bool useStrafeAnimations;

		// Token: 0x04000807 RID: 2055
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000807")]
		private float PJOPMGHCHJC = 0.8f;

		// Token: 0x04000808 RID: 2056
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000808")]
		private Vector3 MDPHMCJBANH;
	}
}
