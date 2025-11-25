using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeBoatController : JumpAppElement
{
    public GameObject TargetStage;
    public GameObject GockelObj;
    public Rigidbody BoatRigidBody;

    // Start is called before the first frame update
    void Start()
    {
        this.BoatRigidBody = GetComponentInChildren<Rigidbody>();
        //ResetLifeBoot();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResetLifeBoot()
    {
        if (this.BoatRigidBody != null)
        {
            DOTweenModulePhysics.DORotate(this.BoatRigidBody, new Vector3(0, 180, 0), 4.0f, RotateMode.Fast);
            DOTweenModulePhysics.DOMove(this.BoatRigidBody, new Vector3(6.0f, 1.9f, -20.0f), 10.0f);
        }
    }

    public void ResetLifeBootBasedOnStage(GameObject stage)
    {
        if (this.BoatRigidBody != null)
        {
            Vector3 boat_traget_pos = new Vector3(6.0f, 1.9f, -17.0f);
            boat_traget_pos.x = stage.transform.localPosition.x + 5.0f;
            DOTweenModulePhysics.DORotate(this.BoatRigidBody, new Vector3(0, 180, 0), 4.0f, RotateMode.Fast);
            DOTweenModulePhysics.DOMove(this.BoatRigidBody, boat_traget_pos, 5.0f);
        }
    }

    public void ResetLifeBootToHome(GameObject final_stage)
    {
        Vector3 boat_reset_pos = final_stage.transform.localPosition;
        boat_reset_pos.z = -2.2f;
        boat_reset_pos.y = 1.0f;
        Vector3 final_rota = new Vector3(0, 90, 0);
        if (this.BoatRigidBody != null)
        {
            //DOTweenModulePhysics.DORotate(this.BoatRigidBody, new Vector3(0, 180, 0), 4.0f, RotateMode.Fast);
            //DOTweenModulePhysics.DOMove(this.BoatRigidBody, new Vector3(10.0f, 1.9f, -20.0f), 10.0f); 
            DOTweenModulePhysics.DORotate(this.BoatRigidBody, final_rota, 4.0f, RotateMode.Fast);
            DOTweenModulePhysics.DOMove(this.BoatRigidBody, boat_reset_pos, 10.0f);
        }
    }

    public void MoveBoatTo(Vector3 target_pos, Vector3 target_rotation, float duration)
    {
        if (this.BoatRigidBody != null)
        {
            DOTweenModulePhysics.DOMove(this.BoatRigidBody, target_pos, duration);
            DOTweenModulePhysics.DORotate(this.BoatRigidBody, target_rotation, duration, RotateMode.Fast);
        }
    }
}
