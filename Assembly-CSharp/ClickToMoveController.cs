using System;
using CMF;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000074 RID: 116
[Token(Token = "0x2000074")]
public class ClickToMoveController : Controller
{
	// Token: 0x06001695 RID: 5781 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6001695")]
	[Address(RVA = "0x2F77A0", Offset = "0x2F6BA0", VA = "0x102F77A0", Slot = "7")]
	public virtual Vector3 DNEGOGLGCED()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x0008A200 File Offset: 0x00088400
	[Token(Token = "0x6001696")]
	[Address(RVA = "0x574560", Offset = "0x573960", VA = "0x10574560")]
	private void KBGPMFHNJCI()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(0);
				if (mouseButtonDown)
				{
					goto IL_34;
				}
				if (this.holdMouseButtonToMove == mouseButtonDown)
				{
					return;
				}
			}
			if (!this.MPPKHLIECHB())
			{
				return;
			}
			IL_34:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.MLJBKBLOEAA();
			Vector3 vector2;
			float z = vector2.z;
			if (this.mouseDetectionType == ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				float z2 = this.MELMJJADPFG.up.z;
				float z3 = this.MELMJJADPFG.position.z;
				bool flag2;
				if (flag2)
				{
					Vector3 vector3;
					float z4 = vector3.z;
					this.KINFKLMPMNC.z = z4;
					this.LAGHFEFBIEH = true;
					return;
				}
				this.LAGHFEFBIEH = flag2;
			}
		}
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6001697")]
	[Address(RVA = "0x2F77A0", Offset = "0x2F6BA0", VA = "0x102F77A0", Slot = "8")]
	public virtual Vector3 EGKCGHPNDNF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x0008A2BC File Offset: 0x000884BC
	[Token(Token = "0x6001698")]
	[Address(RVA = "0x572AC0", Offset = "0x571EC0", VA = "0x10572AC0")]
	private void DADJDHLPIHF()
	{
		Mover component = base.GetComponent<Mover>();
		this.NEMDOPNGLAK = component;
		Transform transform = base.transform;
		Camera camera = this.playerCamera;
		this.MELMJJADPFG = transform;
		bool flag;
		if (flag)
		{
			Debug.LogWarning("7", this);
		}
		float z = this.MELMJJADPFG.position.z;
		this.MNGKNMHBPJB.z = z;
		float z2 = base.transform.position.z;
		this.KINFKLMPMNC.z = z2;
		float z3 = this.MELMJJADPFG.up.z;
		Vector3 position = this.MELMJJADPFG.position;
		int num = 0;
		float z4 = position.z;
		position.z = z4;
		position.z = z3;
		int mmamndediep = num;
		this.MMAMNDEDIEP = mmamndediep;
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x0008A388 File Offset: 0x00088588
	[Token(Token = "0x6001699")]
	[Address(RVA = "0x5758D0", Offset = "0x574CD0", VA = "0x105758D0")]
	private void MPDJIJNMGDG()
	{
		if (!this.LAGHFEFBIEH)
		{
			this.LFLMMHJDIML = 538f;
			return;
		}
		Vector3 position = this.MELMJJADPFG.position;
		if (this <= this.timeOutDistanceThreshold)
		{
			float lflmmhjdiml = this.LFLMMHJDIML;
			float deltaTime = Time.deltaTime;
			float lflmmhjdiml2 = lflmmhjdiml;
			this.LFLMMHJDIML = lflmmhjdiml2;
			this.LAGHFEFBIEH = false;
			return;
		}
		Transform melmjjadpfg = this.MELMJJADPFG;
		this.LFLMMHJDIML = 1416f;
		float z = melmjjadpfg.position.z;
		this.MNGKNMHBPJB.z = z;
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x0008A414 File Offset: 0x00088614
	[Token(Token = "0x600169A")]
	[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0", Slot = "9")]
	public virtual bool MFNMKCPBAAN()
	{
		return this.AOOIFMIKMDE;
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x0008A428 File Offset: 0x00088628
	[Token(Token = "0x600169B")]
	[Address(RVA = "0x572CA0", Offset = "0x5720A0", VA = "0x10572CA0")]
	private void EMIPCLJKIEN()
	{
		float ingdlgcgphb = this.INGDLGCGPHB;
		if (this.AOOIFMIKMDE)
		{
			if (0 > (int)ingdlgcgphb && this.OnLand != 0)
			{
				Vector3 up = this.MELMJJADPFG.up;
				float ingdlgcgphb2 = this.INGDLGCGPHB;
			}
			this.INGDLGCGPHB = 0f;
			return;
		}
		float deltaTime = Time.deltaTime;
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600169C")]
	[Address(RVA = "0x2F7780", Offset = "0x2F6B80", VA = "0x102F7780", Slot = "10")]
	public virtual Vector3 NMIKEEGHFOK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600169D")]
	[Address(RVA = "0x2F77A0", Offset = "0x2F6BA0", VA = "0x102F77A0", Slot = "4")]
	public override Vector3 GetVelocity()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x0008A480 File Offset: 0x00088680
	[Token(Token = "0x600169E")]
	[Address(RVA = "0x576A70", Offset = "0x575E70", VA = "0x10576A70")]
	private void Start()
	{
		Mover component = base.GetComponent<Mover>();
		this.NEMDOPNGLAK = component;
		Transform transform = base.transform;
		Camera camera = this.playerCamera;
		this.MELMJJADPFG = transform;
		bool flag;
		if (flag)
		{
			Debug.LogWarning("No camera has been assigned to this controller!", this);
		}
		float z = this.MELMJJADPFG.position.z;
		this.MNGKNMHBPJB.z = z;
		float z2 = base.transform.position.z;
		this.KINFKLMPMNC.z = z2;
		float z3 = this.MELMJJADPFG.up.z;
		Vector3 position = this.MELMJJADPFG.position;
		int num = 0;
		float z4 = position.z;
		position.z = z4;
		position.z = z3;
		int mmamndediep = num;
		this.MMAMNDEDIEP = mmamndediep;
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x0008A54C File Offset: 0x0008874C
	[Token(Token = "0x600169F")]
	[Address(RVA = "0x575450", Offset = "0x574850", VA = "0x10575450")]
	private void MLKLEABEKOK()
	{
		this.NEMDOPNGLAK.NEDIMBALKBG();
		bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
		this.AOOIFMIKMDE = aooifmikmde;
		if (this.LAGHFEFBIEH)
		{
			Vector3 position = this.MELMJJADPFG.position;
			if (this <= this.timeOutDistanceThreshold)
			{
				float lflmmhjdiml = this.LFLMMHJDIML;
				float deltaTime = Time.deltaTime;
				float lflmmhjdiml2 = lflmmhjdiml;
				this.LFLMMHJDIML = lflmmhjdiml2;
				this.LAGHFEFBIEH = true;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			this.LFLMMHJDIML = 256f;
			float z = melmjjadpfg.position.z;
			this.MNGKNMHBPJB.z = z;
		}
		this.LFLMMHJDIML = 87f;
		Vector3 zero = Vector3.zero;
		Vector3 vector;
		float z2 = vector.z;
		this.IAHKIJPNGEF.z = z2;
		this.EMIPCLJKIEN();
		Vector3 up = this.MELMJJADPFG.up;
		float ingdlgcgphb = this.INGDLGCGPHB;
		float z3 = up.z;
		Vector3 vector2;
		float z4 = vector2.z;
		Vector3 vector3;
		vector3.x = z4;
		vector3.z = z3;
		Mover nemdopnglak = this.NEMDOPNGLAK;
		Vector3 vector4;
		float z5 = vector4.z;
		bool aooifmikmde2 = this.AOOIFMIKMDE;
		nemdopnglak.IEMGENCHKNB = aooifmikmde2;
		Mover nemdopnglak2 = this.NEMDOPNGLAK;
		this.ADFPKPJJEPI.z = z5;
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x0008A688 File Offset: 0x00088888
	[Token(Token = "0x60016A0")]
	[Address(RVA = "0x573970", Offset = "0x572D70", VA = "0x10573970")]
	private void GKJLPOKMIJD()
	{
		if (!this.LAGHFEFBIEH)
		{
			this.LFLMMHJDIML = 40f;
			return;
		}
		Vector3 position = this.MELMJJADPFG.position;
		if (this <= this.timeOutDistanceThreshold)
		{
			float lflmmhjdiml = this.LFLMMHJDIML;
			float deltaTime = Time.deltaTime;
			float lflmmhjdiml2 = lflmmhjdiml;
			this.LFLMMHJDIML = lflmmhjdiml2;
			this.LAGHFEFBIEH = true;
			return;
		}
		Transform melmjjadpfg = this.MELMJJADPFG;
		this.LFLMMHJDIML = 1465f;
		float z = melmjjadpfg.position.z;
		this.MNGKNMHBPJB.z = z;
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x0008A714 File Offset: 0x00088914
	[Token(Token = "0x60016A1")]
	[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0", Slot = "11")]
	public virtual bool JJKHDGJBMDH()
	{
		return this.AOOIFMIKMDE;
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x0008A728 File Offset: 0x00088928
	[Token(Token = "0x60016A2")]
	[Address(RVA = "0x5724C0", Offset = "0x5718C0", VA = "0x105724C0")]
	private void AKNPDEOFLOP()
	{
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x0008A738 File Offset: 0x00088938
	[Token(Token = "0x60016A3")]
	[Address(RVA = "0x576C10", Offset = "0x576010", VA = "0x10576C10")]
	public ClickToMoveController()
	{
		IntPtr intPtr = (IntPtr)(-1);
		this.raycastLayerMask = intPtr;
		this.timeOutTime = 1f;
		this.LFLMMHJDIML = 1f;
		this.timeOutDistanceThreshold = 0.05f;
		float z = Vector3.zero.z;
		this.ADFPKPJJEPI.z = z;
		float z2 = Vector3.zero.z;
		this.IAHKIJPNGEF.z = z2;
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x0008A7C4 File Offset: 0x000889C4
	[Token(Token = "0x60016A4")]
	[Address(RVA = "0x575AB0", Offset = "0x574EB0", VA = "0x10575AB0")]
	private void NDBOEJJOPGK()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(1);
				if (mouseButtonDown)
				{
					goto IL_34;
				}
				if (this.holdMouseButtonToMove == mouseButtonDown)
				{
					return;
				}
			}
			if (!this.MPPKHLIECHB())
			{
				return;
			}
			IL_34:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.KIIAMKEAGAD();
			Vector3 vector2;
			float z = vector2.z;
			if (this.mouseDetectionType == ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				float z2 = this.MELMJJADPFG.up.z;
				float z3 = this.MELMJJADPFG.position.z;
				bool flag2;
				if (flag2)
				{
					Vector3 vector3;
					float z4 = vector3.z;
					this.KINFKLMPMNC.z = z4;
				}
				this.LAGHFEFBIEH = false;
			}
		}
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x0008A878 File Offset: 0x00088A78
	[Token(Token = "0x60016A5")]
	[Address(RVA = "0x573650", Offset = "0x572A50", VA = "0x10573650")]
	protected bool GGLJMAHGLDB()
	{
		return Input.GetMouseButtonDown(0);
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x0008A88C File Offset: 0x00088A8C
	[Token(Token = "0x60016A6")]
	[Address(RVA = "0x5742C0", Offset = "0x5736C0", VA = "0x105742C0")]
	private void JMFEBOLLPCB()
	{
		this.NEMDOPNGLAK.KPIIMEKFPBM();
		bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
		this.AOOIFMIKMDE = aooifmikmde;
		if (this.LAGHFEFBIEH)
		{
			Vector3 position = this.MELMJJADPFG.position;
			if (this <= this.timeOutDistanceThreshold)
			{
				float lflmmhjdiml = this.LFLMMHJDIML;
				float deltaTime = Time.deltaTime;
				float lflmmhjdiml2 = lflmmhjdiml;
				this.LFLMMHJDIML = lflmmhjdiml2;
				this.LAGHFEFBIEH = true;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			this.LFLMMHJDIML = 1465f;
			float z = melmjjadpfg.position.z;
			this.MNGKNMHBPJB.z = z;
		}
		this.LFLMMHJDIML = 40f;
		Vector3 zero = Vector3.zero;
		Vector3 vector;
		float z2 = vector.z;
		this.IAHKIJPNGEF.z = z2;
		this.EMIPCLJKIEN();
		Vector3 up = this.MELMJJADPFG.up;
		float ingdlgcgphb = this.INGDLGCGPHB;
		float z3 = up.z;
		Vector3 vector2;
		float z4 = vector2.z;
		Vector3 vector3;
		vector3.x = z4;
		vector3.z = z3;
		Mover nemdopnglak = this.NEMDOPNGLAK;
		Vector3 vector4;
		float z5 = vector4.z;
		bool aooifmikmde2 = this.AOOIFMIKMDE;
		nemdopnglak.IEMGENCHKNB = aooifmikmde2;
		Mover nemdopnglak2 = this.NEMDOPNGLAK;
		this.ADFPKPJJEPI.z = z5;
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x0008A9C8 File Offset: 0x00088BC8
	[Token(Token = "0x60016A7")]
	[Address(RVA = "0x574030", Offset = "0x573430", VA = "0x10574030")]
	protected bool IEPNBPJPMEM()
	{
		return Input.GetMouseButtonDown(0);
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x0008A9DC File Offset: 0x00088BDC
	[Token(Token = "0x60016A8")]
	[Address(RVA = "0x576020", Offset = "0x575420", VA = "0x10576020")]
	private void NPPKJHBNGHK()
	{
		Mover component = base.GetComponent<Mover>();
		this.NEMDOPNGLAK = component;
		Transform transform = base.transform;
		Camera camera = this.playerCamera;
		this.MELMJJADPFG = transform;
		bool flag;
		if (flag)
		{
			Debug.LogWarning("_Red_C", this);
		}
		float z = this.MELMJJADPFG.position.z;
		this.MNGKNMHBPJB.z = z;
		float z2 = base.transform.position.z;
		this.KINFKLMPMNC.z = z2;
		float z3 = this.MELMJJADPFG.up.z;
		Vector3 position = this.MELMJJADPFG.position;
		int num = 0;
		float z4 = position.z;
		position.z = z4;
		position.z = z3;
		int mmamndediep = num;
		this.MMAMNDEDIEP = mmamndediep;
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x0008AAA8 File Offset: 0x00088CA8
	[Token(Token = "0x60016A9")]
	[Address(RVA = "0x5736A0", Offset = "0x572AA0", VA = "0x105736A0")]
	private void GJJDKPMOJFD()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(0);
				if (mouseButtonDown)
				{
					goto IL_34;
				}
				if (this.holdMouseButtonToMove == mouseButtonDown)
				{
					return;
				}
			}
			if (!this.PECGELACJAJ())
			{
				return;
			}
			IL_34:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.MLJBKBLOEAA();
			Vector3 vector2;
			float z = vector2.z;
			ClickToMoveController.PFMOFJPGNJG pfmofjpgnjg = this.mouseDetectionType;
			if (pfmofjpgnjg == ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				float z2 = this.MELMJJADPFG.up.z;
				float z3 = this.MELMJJADPFG.position.z;
				bool flag2;
				if (flag2)
				{
					Vector3 vector3;
					float z4 = vector3.z;
					this.KINFKLMPMNC.z = z4;
				}
				this.LAGHFEFBIEH = true;
				return;
			}
			if (pfmofjpgnjg == ClickToMoveController.PFMOFJPGNJG.Raycast)
			{
				IntPtr intPtr = (IntPtr)0;
				bool flag3;
				if (flag3)
				{
					this.KINFKLMPMNC.z = flag3;
				}
				this.LAGHFEFBIEH = false;
			}
		}
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x0008AB84 File Offset: 0x00088D84
	[Token(Token = "0x60016AA")]
	[Address(RVA = "0x575400", Offset = "0x574800", VA = "0x10575400")]
	protected Vector2 MLJBKBLOEAA()
	{
		return Input.mousePosition;
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60016AB")]
	[Address(RVA = "0x2F7780", Offset = "0x2F6B80", VA = "0x102F7780", Slot = "5")]
	public override Vector3 GetMovementVelocity()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x0008AB98 File Offset: 0x00088D98
	[Token(Token = "0x60016AC")]
	[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0", Slot = "12")]
	public virtual bool NKENBLGIPKB()
	{
		return this.AOOIFMIKMDE;
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x0008ABAC File Offset: 0x00088DAC
	[Token(Token = "0x60016AD")]
	[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0", Slot = "6")]
	public override bool IsGrounded()
	{
		return this.AOOIFMIKMDE;
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x0008ABC0 File Offset: 0x00088DC0
	[Token(Token = "0x60016AE")]
	[Address(RVA = "0x574D70", Offset = "0x574170", VA = "0x10574D70")]
	private void LGKEONMMCPB()
	{
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x0008ABD0 File Offset: 0x00088DD0
	[Token(Token = "0x60016AF")]
	[Address(RVA = "0x576750", Offset = "0x575B50", VA = "0x10576750")]
	protected bool PECGELACJAJ()
	{
		return Input.GetMouseButton(1);
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x0008ABE4 File Offset: 0x00088DE4
	[Token(Token = "0x60016B0")]
	[Address(RVA = "0x5722E0", Offset = "0x5716E0", VA = "0x105722E0")]
	protected bool ADCPBEKMNKI()
	{
		return Input.GetMouseButtonDown(0);
	}

	// Token: 0x060016B1 RID: 5809 RVA: 0x0008ABF8 File Offset: 0x00088DF8
	[Token(Token = "0x60016B1")]
	[Address(RVA = "0x575A60", Offset = "0x574E60", VA = "0x10575A60")]
	protected bool NAMGEJDPJKA()
	{
		return Input.GetMouseButtonDown(1);
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x0008AC0C File Offset: 0x00088E0C
	[Token(Token = "0x60016B2")]
	[Address(RVA = "0x5767A0", Offset = "0x575BA0", VA = "0x105767A0")]
	private Vector3 PHAMOLCBIDD()
	{
		if ("{il2cpp array field local1->}" != (ulong)0L)
		{
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			Vector3 vector3;
			float z3 = vector3.z;
			Vector3 vector4;
			float z4 = vector4.z;
			float fixedDeltaTime = Time.fixedDeltaTime;
			Vector3 normalized = vector4.normalized;
			Vector3 vector5;
			float z5 = vector5.z;
			this.m_CachedPtr = (IntPtr)z5;
		}
		float z6 = Vector3.zero.z;
		throw new NullReferenceException();
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x0008AC7C File Offset: 0x00088E7C
	[Token(Token = "0x60016B3")]
	[Address(RVA = "0x5733B0", Offset = "0x5727B0", VA = "0x105733B0")]
	private void FixedUpdate()
	{
		this.NEMDOPNGLAK.CheckForGround();
		bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
		this.AOOIFMIKMDE = aooifmikmde;
		if (this.LAGHFEFBIEH)
		{
			Vector3 position = this.MELMJJADPFG.position;
			if (this <= this.timeOutDistanceThreshold)
			{
				float lflmmhjdiml = this.LFLMMHJDIML;
				float deltaTime = Time.deltaTime;
				float lflmmhjdiml2 = lflmmhjdiml;
				this.LFLMMHJDIML = lflmmhjdiml2;
				this.LAGHFEFBIEH = false;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			this.LFLMMHJDIML = 0f;
			float z = melmjjadpfg.position.z;
			this.MNGKNMHBPJB.z = z;
		}
		this.LFLMMHJDIML = 0f;
		Vector3 zero = Vector3.zero;
		Vector3 vector;
		float z2 = vector.z;
		this.IAHKIJPNGEF.z = z2;
		this.EMIPCLJKIEN();
		Vector3 up = this.MELMJJADPFG.up;
		float ingdlgcgphb = this.INGDLGCGPHB;
		float z3 = up.z;
		Vector3 vector2;
		float z4 = vector2.z;
		Vector3 vector3;
		vector3.x = z4;
		vector3.z = z3;
		Mover nemdopnglak = this.NEMDOPNGLAK;
		Vector3 vector4;
		float z5 = vector4.z;
		bool aooifmikmde2 = this.AOOIFMIKMDE;
		nemdopnglak.IEMGENCHKNB = aooifmikmde2;
		Mover nemdopnglak2 = this.NEMDOPNGLAK;
		this.ADFPKPJJEPI.z = z5;
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x0008ADB8 File Offset: 0x00088FB8
	[Token(Token = "0x60016B4")]
	[Address(RVA = "0x573B00", Offset = "0x572F00", VA = "0x10573B00")]
	protected bool HOMEBEOCKLP()
	{
		return Input.GetMouseButtonDown(1);
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x0008ADCC File Offset: 0x00088FCC
	[Token(Token = "0x60016B5")]
	[Address(RVA = "0x573AB0", Offset = "0x572EB0", VA = "0x10573AB0")]
	protected bool HHKACGFANIJ()
	{
		return Input.GetMouseButtonDown(1);
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x0008ADE0 File Offset: 0x00088FE0
	[Token(Token = "0x60016B6")]
	[Address(RVA = "0x574D80", Offset = "0x574180", VA = "0x10574D80")]
	private void LKNKADNJCIG()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool flag2 = this.HOMEBEOCKLP();
				if (flag2)
				{
					goto IL_34;
				}
				if (this.holdMouseButtonToMove == flag2)
				{
					return;
				}
			}
			if (!this.MPPKHLIECHB())
			{
				return;
			}
			IL_34:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.KIIAMKEAGAD();
			Vector3 vector2;
			float z = vector2.z;
			if (this.mouseDetectionType == ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				float z2 = this.MELMJJADPFG.up.z;
				float z3 = this.MELMJJADPFG.position.z;
				bool flag3;
				if (flag3)
				{
					Vector3 vector3;
					float z4 = vector3.z;
					this.KINFKLMPMNC.z = z4;
					this.LAGHFEFBIEH = true;
					return;
				}
				this.LAGHFEFBIEH = flag3;
			}
		}
	}

	// Token: 0x060016B7 RID: 5815 RVA: 0x0008AE9C File Offset: 0x0008909C
	[Token(Token = "0x60016B7")]
	[Address(RVA = "0x575270", Offset = "0x574670", VA = "0x10575270")]
	private void MJKLBBNIJGN()
	{
		Mover component = base.GetComponent<Mover>();
		this.NEMDOPNGLAK = component;
		Transform transform = base.transform;
		Camera camera = this.playerCamera;
		this.MELMJJADPFG = transform;
		bool flag;
		if (flag)
		{
			Debug.LogWarning("", this);
		}
		float z = this.MELMJJADPFG.position.z;
		this.MNGKNMHBPJB.z = z;
		float z2 = base.transform.position.z;
		this.KINFKLMPMNC.z = z2;
		float z3 = this.MELMJJADPFG.up.z;
		Vector3 position = this.MELMJJADPFG.position;
		int num = 0;
		float z4 = position.z;
		position.z = z4;
		position.z = z3;
		int mmamndediep = num;
		this.MMAMNDEDIEP = mmamndediep;
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x0008AF68 File Offset: 0x00089168
	[Token(Token = "0x60016B8")]
	[Address(RVA = "0x572610", Offset = "0x571A10", VA = "0x10572610")]
	private Vector3 CBBGEMDBJGO()
	{
		if ("{il2cpp array field local1->}" != (ulong)0L)
		{
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			Vector3 vector3;
			float z3 = vector3.z;
			Vector3 vector4;
			float z4 = vector4.z;
			float fixedDeltaTime = Time.fixedDeltaTime;
			Vector3 normalized = vector4.normalized;
			Vector3 vector5;
			float z5 = vector5.z;
			this.m_CachedPtr = (IntPtr)z5;
		}
		float z6 = Vector3.zero.z;
		throw new NullReferenceException();
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x0008AFD8 File Offset: 0x000891D8
	[Token(Token = "0x60016B9")]
	[Address(RVA = "0x573B50", Offset = "0x572F50", VA = "0x10573B50")]
	private void HPCNCIAEAPP()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool flag2 = this.HHKACGFANIJ();
				if (flag2)
				{
					goto IL_34;
				}
				if (this.holdMouseButtonToMove == flag2)
				{
					return;
				}
			}
			if (!this.FPPPDONMOAJ())
			{
				return;
			}
			IL_34:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.KIIAMKEAGAD();
			Vector3 vector2;
			float z = vector2.z;
			if (this.mouseDetectionType == ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				float z2 = this.MELMJJADPFG.up.z;
				float z3 = this.MELMJJADPFG.position.z;
				bool flag3;
				if (flag3)
				{
					Vector3 vector3;
					float z4 = vector3.z;
					this.KINFKLMPMNC.z = z4;
					this.LAGHFEFBIEH = true;
					return;
				}
				this.LAGHFEFBIEH = flag3;
			}
		}
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x0008B094 File Offset: 0x00089294
	[Token(Token = "0x60016BA")]
	[Address(RVA = "0x572050", Offset = "0x571450", VA = "0x10572050")]
	private void AAELJAAKADM()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool flag2 = this.HOMEBEOCKLP();
				if (flag2)
				{
					goto IL_37;
				}
				if (this.holdMouseButtonToMove == flag2)
				{
					return;
				}
			}
			if (!this.MPPKHLIECHB())
			{
				return;
			}
			IL_37:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.KIIAMKEAGAD();
			Vector3 vector2;
			float z = vector2.z;
			ClickToMoveController.PFMOFJPGNJG pfmofjpgnjg = this.mouseDetectionType;
			if (pfmofjpgnjg != ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				if (pfmofjpgnjg != ClickToMoveController.PFMOFJPGNJG.Raycast)
				{
					return;
				}
				IntPtr intPtr = (IntPtr)0;
				bool flag3;
				if (!flag3)
				{
					goto IL_B8;
				}
			}
			float z2 = this.MELMJJADPFG.up.z;
			float z3 = this.MELMJJADPFG.position.z;
			bool flag4;
			if (!flag4)
			{
				this.LAGHFEFBIEH = true;
				return;
			}
			Vector3 vector3;
			float z4 = vector3.z;
			this.KINFKLMPMNC.z = z4;
			IL_B8:
			this.LAGHFEFBIEH = false;
			return;
		}
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x0008B168 File Offset: 0x00089368
	[Token(Token = "0x60016BB")]
	[Address(RVA = "0x575D00", Offset = "0x575100", VA = "0x10575D00")]
	protected Vector2 NDKHPDNLOPN()
	{
		return Input.mousePosition;
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x0008B17C File Offset: 0x0008937C
	[Token(Token = "0x60016BC")]
	[Address(RVA = "0x574130", Offset = "0x573530", VA = "0x10574130")]
	private void JKIJHMBCDKO()
	{
		Mover component = base.GetComponent<Mover>();
		this.NEMDOPNGLAK = component;
		Transform transform = base.transform;
		Camera camera = this.playerCamera;
		this.MELMJJADPFG = transform;
		bool flag;
		if (flag)
		{
			Debug.LogWarning("_CompareTex", this);
		}
		float z = this.MELMJJADPFG.position.z;
		this.MNGKNMHBPJB.z = z;
		float z2 = base.transform.position.z;
		this.KINFKLMPMNC.z = z2;
		float z3 = this.MELMJJADPFG.up.z;
		Vector3 position = this.MELMJJADPFG.position;
		int num = 0;
		float z4 = position.z;
		position.z = z4;
		position.z = z3;
		int mmamndediep = num;
		this.MMAMNDEDIEP = mmamndediep;
	}

	// Token: 0x060016BD RID: 5821 RVA: 0x0008B248 File Offset: 0x00089448
	[Token(Token = "0x60016BD")]
	[Address(RVA = "0x574BE0", Offset = "0x573FE0", VA = "0x10574BE0")]
	private void LDGGALIDJLM()
	{
		Mover component = base.GetComponent<Mover>();
		this.NEMDOPNGLAK = component;
		Transform transform = base.transform;
		Camera camera = this.playerCamera;
		this.MELMJJADPFG = transform;
		bool flag;
		if (flag)
		{
			Debug.LogWarning("NetworkManager", this);
		}
		float z = this.MELMJJADPFG.position.z;
		this.MNGKNMHBPJB.z = z;
		float z2 = base.transform.position.z;
		this.KINFKLMPMNC.z = z2;
		float z3 = this.MELMJJADPFG.up.z;
		Vector3 position = this.MELMJJADPFG.position;
		int num = 0;
		float z4 = position.z;
		position.z = z4;
		position.z = z3;
		int mmamndediep = num;
		this.MMAMNDEDIEP = mmamndediep;
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x0008B314 File Offset: 0x00089514
	[Token(Token = "0x60016BE")]
	[Address(RVA = "0x576C00", Offset = "0x576000", VA = "0x10576C00")]
	private void Update()
	{
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x0008B324 File Offset: 0x00089524
	[Token(Token = "0x60016BF")]
	[Address(RVA = "0x572A70", Offset = "0x571E70", VA = "0x10572A70")]
	protected bool CNJLMLPFEGA()
	{
		return Input.GetMouseButtonDown(1);
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x0008B338 File Offset: 0x00089538
	[Token(Token = "0x60016C0")]
	[Address(RVA = "0x5756F0", Offset = "0x574AF0", VA = "0x105756F0")]
	protected bool MMIGPHDNDCE()
	{
		return Input.GetMouseButtonDown(1);
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60016C1")]
	[Address(RVA = "0x2F77A0", Offset = "0x2F6BA0", VA = "0x102F77A0", Slot = "13")]
	public virtual Vector3 AICOAFDCHMK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x0008B34C File Offset: 0x0008954C
	[Token(Token = "0x60016C2")]
	[Address(RVA = "0x572330", Offset = "0x571730", VA = "0x10572330")]
	private void AJEGGHIBAAG()
	{
		if (!this.LAGHFEFBIEH)
		{
			this.LFLMMHJDIML = 87f;
			return;
		}
		Vector3 position = this.MELMJJADPFG.position;
		if (this <= this.timeOutDistanceThreshold)
		{
			float lflmmhjdiml = this.LFLMMHJDIML;
			float deltaTime = Time.deltaTime;
			float lflmmhjdiml2 = lflmmhjdiml;
			this.LFLMMHJDIML = lflmmhjdiml2;
			this.LAGHFEFBIEH = true;
			return;
		}
		Transform melmjjadpfg = this.MELMJJADPFG;
		this.LFLMMHJDIML = 256f;
		float z = melmjjadpfg.position.z;
		this.MNGKNMHBPJB.z = z;
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60016C3")]
	[Address(RVA = "0x2F77A0", Offset = "0x2F6BA0", VA = "0x102F77A0", Slot = "14")]
	public virtual Vector3 BKPDLFGPNEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x0008B3D8 File Offset: 0x000895D8
	[Token(Token = "0x60016C4")]
	[Address(RVA = "0x5724C0", Offset = "0x5718C0", VA = "0x105724C0")]
	private void MDHIEEKHMIK()
	{
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x0008B3E8 File Offset: 0x000895E8
	[Token(Token = "0x60016C5")]
	[Address(RVA = "0x5724D0", Offset = "0x5718D0", VA = "0x105724D0")]
	private void BIKAPJIKCKH()
	{
		if (!this.LAGHFEFBIEH)
		{
			this.LFLMMHJDIML = 1255f;
			return;
		}
		Vector3 position = this.MELMJJADPFG.position;
		if (this <= this.timeOutDistanceThreshold)
		{
			float lflmmhjdiml = this.LFLMMHJDIML;
			float deltaTime = Time.deltaTime;
			float lflmmhjdiml2 = lflmmhjdiml;
			this.LFLMMHJDIML = lflmmhjdiml2;
			this.LAGHFEFBIEH = true;
			return;
		}
		Transform melmjjadpfg = this.MELMJJADPFG;
		this.LFLMMHJDIML = 312f;
		float z = melmjjadpfg.position.z;
		this.MNGKNMHBPJB.z = z;
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x0008B474 File Offset: 0x00089674
	[Token(Token = "0x60016C6")]
	[Address(RVA = "0x575D50", Offset = "0x575150", VA = "0x10575D50")]
	private void NEAHBMDBLAL()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(0);
				if (mouseButtonDown)
				{
					goto IL_31;
				}
				if (this.holdMouseButtonToMove == mouseButtonDown)
				{
					return;
				}
			}
			if (!this.FPPPDONMOAJ())
			{
				return;
			}
			IL_31:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.MLJBKBLOEAA();
			Vector3 vector2;
			float z = vector2.z;
			ClickToMoveController.PFMOFJPGNJG pfmofjpgnjg = this.mouseDetectionType;
			if (pfmofjpgnjg != ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				if (pfmofjpgnjg != ClickToMoveController.PFMOFJPGNJG.Raycast)
				{
					return;
				}
				IntPtr intPtr = (IntPtr)0;
				bool flag2;
				if (!flag2)
				{
					this.LAGHFEFBIEH = false;
					return;
				}
			}
			float z2 = this.MELMJJADPFG.up.z;
			float z3 = this.MELMJJADPFG.position.z;
			bool flag3;
			while (!flag3)
			{
			}
			Vector3 vector3;
			float z4 = vector3.z;
			this.KINFKLMPMNC.z = z4;
			this.LAGHFEFBIEH = true;
			return;
		}
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x0008B540 File Offset: 0x00089740
	[Token(Token = "0x60016C7")]
	[Address(RVA = "0x574FA0", Offset = "0x5743A0", VA = "0x10574FA0")]
	private Vector3 MEHFPKCCBKN()
	{
		if ("{il2cpp array field local1->}" != (ulong)0L)
		{
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			Vector3 vector3;
			float z3 = vector3.z;
			Vector3 vector4;
			float z4 = vector4.z;
			float fixedDeltaTime = Time.fixedDeltaTime;
			Vector3 normalized = vector4.normalized;
			Vector3 vector5;
			float z5 = vector5.z;
			this.m_CachedPtr = (IntPtr)z5;
		}
		float z6 = Vector3.zero.z;
		throw new NullReferenceException();
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x0008B5B0 File Offset: 0x000897B0
	[Token(Token = "0x60016C8")]
	[Address(RVA = "0x573040", Offset = "0x572440", VA = "0x10573040")]
	private void FDIFFIKBDGB()
	{
		this.NEMDOPNGLAK.DIHNENFAFCB();
		bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
		this.AOOIFMIKMDE = aooifmikmde;
		this.MPDJIJNMGDG();
		Vector3 zero = Vector3.zero;
		Vector3 vector;
		float z = vector.z;
		this.IAHKIJPNGEF.z = z;
		this.EMIPCLJKIEN();
		Vector3 up = this.MELMJJADPFG.up;
		float ingdlgcgphb = this.INGDLGCGPHB;
		float z2 = up.z;
		Vector3 vector2;
		float z3 = vector2.z;
		Vector3 vector3;
		vector3.x = z3;
		vector3.z = z2;
		Mover nemdopnglak = this.NEMDOPNGLAK;
		Vector3 vector4;
		float z4 = vector4.z;
		bool aooifmikmde2 = this.AOOIFMIKMDE;
		nemdopnglak.IEMGENCHKNB = aooifmikmde2;
		Mover nemdopnglak2 = this.NEMDOPNGLAK;
		this.ADFPKPJJEPI.z = z4;
	}

	// Token: 0x060016C9 RID: 5833 RVA: 0x0008B678 File Offset: 0x00089878
	[Token(Token = "0x60016C9")]
	[Address(RVA = "0x573D70", Offset = "0x573170", VA = "0x10573D70")]
	private void ICFKGKAMILA()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(1);
				if (mouseButtonDown)
				{
					goto IL_3A;
				}
				if (this.holdMouseButtonToMove == mouseButtonDown)
				{
					return;
				}
			}
			if (!this.FPPPDONMOAJ())
			{
				return;
			}
			IL_3A:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.MLJBKBLOEAA();
			Vector3 vector2;
			float z = vector2.z;
			ClickToMoveController.PFMOFJPGNJG pfmofjpgnjg = this.mouseDetectionType;
			if (pfmofjpgnjg != ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				if (pfmofjpgnjg != ClickToMoveController.PFMOFJPGNJG.Raycast)
				{
					return;
				}
				IntPtr intPtr = (IntPtr)0;
				bool flag2;
				if (!flag2)
				{
					goto IL_B7;
				}
			}
			float z2 = this.MELMJJADPFG.up.z;
			float z3 = this.MELMJJADPFG.position.z;
			bool flag3;
			if (flag3)
			{
				Vector3 vector3;
				float z4 = vector3.z;
				this.KINFKLMPMNC.z = z4;
			}
			IL_B7:
			this.LAGHFEFBIEH = false;
		}
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60016CA")]
	[Address(RVA = "0x2F7780", Offset = "0x2F6B80", VA = "0x102F7780", Slot = "15")]
	public virtual Vector3 MPIKEEMPLBO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60016CB")]
	[Address(RVA = "0x2F7780", Offset = "0x2F6B80", VA = "0x102F7780", Slot = "16")]
	public virtual Vector3 FHCEBNCLABE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x0008B74C File Offset: 0x0008994C
	[Token(Token = "0x60016CC")]
	[Address(RVA = "0x573360", Offset = "0x572760", VA = "0x10573360")]
	protected bool FPPPDONMOAJ()
	{
		return Input.GetMouseButton(0);
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x0008B760 File Offset: 0x00089960
	[Token(Token = "0x60016CD")]
	[Address(RVA = "0x574AA0", Offset = "0x573EA0", VA = "0x10574AA0")]
	private void LCBNLIEDBND()
	{
		if (!this.LAGHFEFBIEH)
		{
			this.LFLMMHJDIML = 0f;
			return;
		}
		Vector3 position = this.MELMJJADPFG.position;
		if (this <= this.timeOutDistanceThreshold)
		{
			float lflmmhjdiml = this.LFLMMHJDIML;
			float deltaTime = Time.deltaTime;
			float lflmmhjdiml2 = lflmmhjdiml;
			this.LFLMMHJDIML = lflmmhjdiml2;
			this.LAGHFEFBIEH = false;
			return;
		}
		Transform melmjjadpfg = this.MELMJJADPFG;
		this.LFLMMHJDIML = 0f;
		float z = melmjjadpfg.position.z;
		this.MNGKNMHBPJB.z = z;
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60016CE")]
	[Address(RVA = "0x2F77A0", Offset = "0x2F6BA0", VA = "0x102F77A0", Slot = "17")]
	public virtual Vector3 FDLCEMMNHFE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x0008B7EC File Offset: 0x000899EC
	[Token(Token = "0x60016CF")]
	[Address(RVA = "0x576480", Offset = "0x575880", VA = "0x10576480")]
	private Vector3 ONJOCBOHBDH()
	{
		if ("{il2cpp array field local1->}" != (ulong)0L)
		{
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			Vector3 vector3;
			float z3 = vector3.z;
			Vector3 vector4;
			float z4 = vector4.z;
			float fixedDeltaTime = Time.fixedDeltaTime;
			Vector3 normalized = vector4.normalized;
			Vector3 vector5;
			float z5 = vector5.z;
			this.m_CachedPtr = (IntPtr)z5;
		}
		float z6 = Vector3.zero.z;
		throw new NullReferenceException();
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x0008B85C File Offset: 0x00089A5C
	[Token(Token = "0x60016D0")]
	[Address(RVA = "0x5761B0", Offset = "0x5755B0", VA = "0x105761B0")]
	private Vector3 OAEMFGIMGNJ()
	{
		if ("{il2cpp array field local1->}" != (ulong)0L)
		{
			Vector3 vector;
			float z = vector.z;
			Vector3 vector2;
			float z2 = vector2.z;
			Vector3 vector3;
			float z3 = vector3.z;
			Vector3 vector4;
			float z4 = vector4.z;
			float fixedDeltaTime = Time.fixedDeltaTime;
			Vector3 normalized = vector4.normalized;
			Vector3 vector5;
			float z5 = vector5.z;
			this.m_CachedPtr = (IntPtr)z5;
		}
		float z6 = Vector3.zero.z;
		throw new NullReferenceException();
	}

	// Token: 0x060016D1 RID: 5841 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60016D1")]
	[Address(RVA = "0x2F7780", Offset = "0x2F6B80", VA = "0x102F7780", Slot = "18")]
	public virtual Vector3 NBMNPCJIMMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x0008B8CC File Offset: 0x00089ACC
	[Token(Token = "0x60016D2")]
	[Address(RVA = "0x574810", Offset = "0x573C10", VA = "0x10574810")]
	private void KKGILBPOHKP()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(0);
				if (mouseButtonDown)
				{
					goto IL_34;
				}
				if (this.holdMouseButtonToMove == mouseButtonDown)
				{
					return;
				}
			}
			if (!this.MPPKHLIECHB())
			{
				return;
			}
			IL_34:
			Camera camera2 = this.playerCamera;
			Vector2 mousePosition = Input.mousePosition;
			Vector3 vector;
			float z = vector.z;
			if (this.mouseDetectionType == ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				float z2 = this.MELMJJADPFG.up.z;
				float z3 = this.MELMJJADPFG.position.z;
				bool flag2;
				if (flag2)
				{
					Vector3 vector2;
					float z4 = vector2.z;
					this.KINFKLMPMNC.z = z4;
					this.LAGHFEFBIEH = true;
					return;
				}
				this.LAGHFEFBIEH = flag2;
			}
		}
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x0008B988 File Offset: 0x00089B88
	[Token(Token = "0x60016D3")]
	[Address(RVA = "0x572E20", Offset = "0x572220", VA = "0x10572E20")]
	private void EOILFELJJHF()
	{
		Camera camera = this.playerCamera;
		bool flag;
		if (!flag)
		{
			if (this.holdMouseButtonToMove == flag)
			{
				bool flag2 = this.HHKACGFANIJ();
				if (flag2)
				{
					goto IL_34;
				}
				if (this.holdMouseButtonToMove == flag2)
				{
					return;
				}
			}
			if (!this.PECGELACJAJ())
			{
				return;
			}
			IL_34:
			Camera camera2 = this.playerCamera;
			Vector2 vector = this.KIIAMKEAGAD();
			Vector3 vector2;
			float z = vector2.z;
			if (this.mouseDetectionType == ClickToMoveController.PFMOFJPGNJG.AbstractPlane)
			{
				float z2 = this.MELMJJADPFG.up.z;
				float z3 = this.MELMJJADPFG.position.z;
				bool flag3;
				if (flag3)
				{
					Vector3 vector3;
					float z4 = vector3.z;
					this.KINFKLMPMNC.z = z4;
					this.LAGHFEFBIEH = true;
					return;
				}
				this.LAGHFEFBIEH = flag3;
			}
		}
	}

	// Token: 0x060016D4 RID: 5844 RVA: 0x0008BA44 File Offset: 0x00089C44
	[Token(Token = "0x60016D4")]
	[Address(RVA = "0x5747C0", Offset = "0x573BC0", VA = "0x105747C0")]
	protected Vector2 KIIAMKEAGAD()
	{
		return Input.mousePosition;
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x0008BA58 File Offset: 0x00089C58
	[Token(Token = "0x60016D5")]
	[Address(RVA = "0x572DD0", Offset = "0x5721D0", VA = "0x10572DD0")]
	protected bool EMOHEJBILKO()
	{
		return Input.GetMouseButtonDown(0);
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x0008BA6C File Offset: 0x00089C6C
	[Token(Token = "0x60016D6")]
	[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0", Slot = "19")]
	public virtual bool NAKCKIOPAPA()
	{
		return this.AOOIFMIKMDE;
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x0008BA80 File Offset: 0x00089C80
	[Token(Token = "0x60016D7")]
	[Address(RVA = "0x574090", Offset = "0x573490", VA = "0x10574090")]
	protected Vector2 INBHPBOOJHM()
	{
		return Input.mousePosition;
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x0008BA94 File Offset: 0x00089C94
	[Token(Token = "0x60016D8")]
	[Address(RVA = "0x5740E0", Offset = "0x5734E0", VA = "0x105740E0")]
	protected bool JFJDOPAOGJA()
	{
		return Input.GetMouseButtonDown(0);
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x0008BAA8 File Offset: 0x00089CA8
	[Token(Token = "0x60016D9")]
	[Address(RVA = "0x5731D0", Offset = "0x5725D0", VA = "0x105731D0")]
	private void FJFCFPLLHHK()
	{
		Mover component = base.GetComponent<Mover>();
		this.NEMDOPNGLAK = component;
		Transform transform = base.transform;
		Camera camera = this.playerCamera;
		this.MELMJJADPFG = transform;
		bool flag;
		if (flag)
		{
			Debug.LogWarning("HAT", this);
		}
		float z = this.MELMJJADPFG.position.z;
		this.MNGKNMHBPJB.z = z;
		float z2 = base.transform.position.z;
		this.KINFKLMPMNC.z = z2;
		float z3 = this.MELMJJADPFG.up.z;
		Vector3 position = this.MELMJJADPFG.position;
		int num = 0;
		float z4 = position.z;
		position.z = z4;
		position.z = z3;
		int mmamndediep = num;
		this.MMAMNDEDIEP = mmamndediep;
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x0008BB74 File Offset: 0x00089D74
	[Token(Token = "0x60016DA")]
	[Address(RVA = "0x575A10", Offset = "0x574E10", VA = "0x10575A10")]
	protected bool MPPKHLIECHB()
	{
		return Input.GetMouseButton(0);
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x0008BB88 File Offset: 0x00089D88
	[Token(Token = "0x60016DB")]
	[Address(RVA = "0x575740", Offset = "0x574B40", VA = "0x10575740")]
	private void MPCKEDPHIOH()
	{
		this.NEMDOPNGLAK.CheckForGround();
		bool aooifmikmde = this.NEMDOPNGLAK.AOOIFMIKMDE;
		this.AOOIFMIKMDE = aooifmikmde;
		this.MPDJIJNMGDG();
		Vector3 zero = Vector3.zero;
		Vector3 vector;
		float z = vector.z;
		this.IAHKIJPNGEF.z = z;
		this.EMIPCLJKIEN();
		Vector3 up = this.MELMJJADPFG.up;
		float ingdlgcgphb = this.INGDLGCGPHB;
		float z2 = up.z;
		Vector3 vector2;
		float z3 = vector2.z;
		Vector3 vector3;
		vector3.x = z3;
		vector3.z = z2;
		Mover nemdopnglak = this.NEMDOPNGLAK;
		Vector3 vector4;
		float z4 = vector4.z;
		bool aooifmikmde2 = this.AOOIFMIKMDE;
		nemdopnglak.IEMGENCHKNB = aooifmikmde2;
		Mover nemdopnglak2 = this.NEMDOPNGLAK;
		this.ADFPKPJJEPI.z = z4;
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x0008BC50 File Offset: 0x00089E50
	[Token(Token = "0x60016DC")]
	[Address(RVA = "0x5728E0", Offset = "0x571CE0", VA = "0x105728E0")]
	private void CKCHPDBPLGO()
	{
		Mover component = base.GetComponent<Mover>();
		this.NEMDOPNGLAK = component;
		Transform transform = base.transform;
		Camera camera = this.playerCamera;
		this.MELMJJADPFG = transform;
		bool flag;
		if (flag)
		{
			Debug.LogWarning(" Player Online", this);
		}
		float z = this.MELMJJADPFG.position.z;
		this.MNGKNMHBPJB.z = z;
		float z2 = base.transform.position.z;
		this.KINFKLMPMNC.z = z2;
		float z3 = this.MELMJJADPFG.up.z;
		Vector3 position = this.MELMJJADPFG.position;
		int num = 0;
		float z4 = position.z;
		position.z = z4;
		position.z = z3;
		int mmamndediep = num;
		this.MMAMNDEDIEP = mmamndediep;
	}

	// Token: 0x060016DD RID: 5853 RVA: 0x0008BD1C File Offset: 0x00089F1C
	[Token(Token = "0x60016DD")]
	[Address(RVA = "0x572C50", Offset = "0x572050", VA = "0x10572C50")]
	protected Vector2 EIMFKLMFNJF()
	{
		return Input.mousePosition;
	}

	// Token: 0x060016DE RID: 5854 RVA: 0x0008BD30 File Offset: 0x00089F30
	[Token(Token = "0x60016DE")]
	[Address(RVA = "0x574080", Offset = "0x573480", VA = "0x10574080")]
	private void ILPGCIGJFCD()
	{
	}

	// Token: 0x060016DF RID: 5855 RVA: 0x0008BD40 File Offset: 0x00089F40
	[Token(Token = "0x60016DF")]
	[Address(RVA = "0x572470", Offset = "0x571870", VA = "0x10572470")]
	protected bool AJGBBKFONCN()
	{
		return Input.GetMouseButtonDown(0);
	}

	// Token: 0x04000381 RID: 897
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000381")]
	public float movementSpeed = 10f;

	// Token: 0x04000382 RID: 898
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000382")]
	public float gravity = 30f;

	// Token: 0x04000383 RID: 899
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000383")]
	private float INGDLGCGPHB;

	// Token: 0x04000384 RID: 900
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000384")]
	private bool AOOIFMIKMDE;

	// Token: 0x04000385 RID: 901
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000385")]
	private Vector3 KINFKLMPMNC;

	// Token: 0x04000386 RID: 902
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000386")]
	private float IDMPOHNKKMB = 0.001f;

	// Token: 0x04000387 RID: 903
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000387")]
	public bool holdMouseButtonToMove;

	// Token: 0x04000388 RID: 904
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000388")]
	public ClickToMoveController.PFMOFJPGNJG mouseDetectionType;

	// Token: 0x04000389 RID: 905
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000389")]
	public LayerMask raycastLayerMask;

	// Token: 0x0400038A RID: 906
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400038A")]
	public float timeOutTime;

	// Token: 0x0400038B RID: 907
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400038B")]
	private float LFLMMHJDIML;

	// Token: 0x0400038C RID: 908
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400038C")]
	public float timeOutDistanceThreshold;

	// Token: 0x0400038D RID: 909
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400038D")]
	private Vector3 MNGKNMHBPJB;

	// Token: 0x0400038E RID: 910
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400038E")]
	public Camera playerCamera;

	// Token: 0x0400038F RID: 911
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400038F")]
	private bool LAGHFEFBIEH;

	// Token: 0x04000390 RID: 912
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000390")]
	private Vector3 ADFPKPJJEPI;

	// Token: 0x04000391 RID: 913
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000391")]
	private Vector3 IAHKIJPNGEF;

	// Token: 0x04000392 RID: 914
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000392")]
	private Plane MMAMNDEDIEP;

	// Token: 0x04000393 RID: 915
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000393")]
	private Mover NEMDOPNGLAK;

	// Token: 0x04000394 RID: 916
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000394")]
	private Transform MELMJJADPFG;

	// Token: 0x02000075 RID: 117
	[Token(Token = "0x2000075")]
	public enum PFMOFJPGNJG
	{
		// Token: 0x04000396 RID: 918
		[Token(Token = "0x4000396")]
		AbstractPlane,
		// Token: 0x04000397 RID: 919
		[Token(Token = "0x4000397")]
		Raycast
	}
}
