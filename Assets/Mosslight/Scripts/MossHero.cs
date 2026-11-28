using UnityEngine;
using UnityEngine.InputSystem;

namespace Mosslight
{
    public sealed class MossHero : MonoBehaviour
    {
        [Header("Movement")] public float speed=6.8f, jumpSpeed=12.8f, dashSpeed=19f;
        public int Health { get; private set; } = 5;
        public int Facing { get; private set; } = 1;
        public bool Grounded { get; private set; }
        public float DashReady => Mathf.Clamp01(1-(dashCooldown-Time.time)/.8f);
        public Rigidbody2D Body { get; private set; }
        Transform art;
        float axis, coyote, jumpBuffer, dashUntil, dashCooldown, attackCooldown, invulnerable, knockUntil;
        bool jumpReleased;
        readonly RaycastHit2D[] hits=new RaycastHit2D[4];
        Collider2D colliderBody;
        void Awake()
        {
            Body=gameObject.AddComponent<Rigidbody2D>(); Body.gravityScale=3.3f; Body.freezeRotation=true;
            Body.interpolation=RigidbodyInterpolation2D.Interpolate; Body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
            var col=gameObject.AddComponent<CapsuleCollider2D>(); col.size=new Vector2(.62f,1.36f); col.offset=new Vector2(0,.15f); colliderBody=col;
            col.sharedMaterial=new PhysicsMaterial2D("Mosslight frictionless") { friction=0,bounciness=0 };
            art=Ink.Hero(transform);
        }
        void Update()
        {
            if(MossGame.Instance.State!=RunState.Playing) { axis=0; return; }
            var k=Keyboard.current; var pad=Gamepad.current;
            axis=k==null?0:((k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0));
            if(pad!=null && Mathf.Abs(pad.leftStick.x.ReadValue())>.15f) axis=pad.leftStick.x.ReadValue();
            if(axis!=0) Facing=axis>0?1:-1;
            if((k!=null&&(k.spaceKey.wasPressedThisFrame||k.wKey.wasPressedThisFrame))||(pad!=null&&pad.buttonSouth.wasPressedThisFrame)) jumpBuffer=Time.time+.13f;
            jumpReleased=(k!=null&&(k.spaceKey.wasReleasedThisFrame||k.wKey.wasReleasedThisFrame))||(pad!=null&&pad.buttonSouth.wasReleasedThisFrame);
            if((k!=null&&(k.leftShiftKey.wasPressedThisFrame||k.kKey.wasPressedThisFrame))||(pad!=null&&pad.rightShoulder.wasPressedThisFrame)) Dash();
            if((k!=null&&k.jKey.wasPressedThisFrame)||(Mouse.current!=null&&Mouse.current.leftButton.wasPressedThisFrame)||(pad!=null&&pad.buttonWest.wasPressedThisFrame)) Attack();
            if((k!=null&&k.eKey.wasPressedThisFrame)||(pad!=null&&pad.buttonNorth.wasPressedThisFrame)) MossGame.Instance.Interact();
            if(jumpReleased && Body.linearVelocity.y>3) Body.linearVelocityY*=.5f;
            float bob=Grounded?Mathf.Sin(Time.time*(Mathf.Abs(axis)>.1f?16:3))*.035f:0;
            art.localPosition=new Vector3(0,bob,0);
            art.localScale=new Vector3(Facing,1+Mathf.Sin(Time.time*3)*.012f,1);
            art.localRotation=Quaternion.Euler(0,0,-axis*4);
            art.gameObject.SetActive(Time.time>invulnerable||Mathf.FloorToInt(Time.time*18)%2==0);
            if(transform.position.y < -7) Hurt(1,Vector2.zero,true);
        }
        void FixedUpdate()
        {
            if(MossGame.Instance.State!=RunState.Playing) return;
            bool wasGrounded=Grounded;
            var filter=new ContactFilter2D { useLayerMask=true, layerMask=1<<8, useTriggers=false };
            Grounded=colliderBody.Cast(Vector2.down,filter,hits,.08f)>0 && Body.linearVelocity.y<.1f;
            if(Grounded) coyote=Time.time+.11f;
            if(Grounded&&!wasGrounded) MossGame.Instance.Burst(transform.position+Vector3.down*.45f,Ink.Mint,6);
            if(jumpBuffer>Time.time && coyote>Time.time)
            {
                Body.linearVelocityY=jumpSpeed; coyote=0; jumpBuffer=0; Grounded=false;
                MossGame.Instance.Sound.Play("jump");
            }
            if(Time.time<dashUntil) { Body.gravityScale=0; Body.linearVelocity=new Vector2(Facing*dashSpeed,0); }
            else
            {
                Body.gravityScale=Body.linearVelocity.y<0?4.3f:3.3f;
                if(Time.time>knockUntil) Body.linearVelocityX=Mathf.MoveTowards(Body.linearVelocityX,axis*speed,65*Time.fixedDeltaTime);
                Body.linearVelocityY=Mathf.Max(Body.linearVelocityY,-20);
            }
        }
        public void Dash()
        {
            if(Time.time<dashCooldown) return;
            dashUntil=Time.time+.17f; dashCooldown=Time.time+.8f;
            invulnerable=Mathf.Max(invulnerable,dashUntil);
            MossGame.Instance.Burst(transform.position,Ink.Mint,12); MossGame.Instance.Sound.Play("dash");
        }
        public void Attack()
        {
            if(Time.time<attackCooldown) return; attackCooldown=Time.time+.29f;
            var game=MossGame.Instance;
            Vector2 center=(Vector2)transform.position+new Vector2(Facing*.85f,.2f);
            var arc=Ink.Group("Sword arc",game.transform,transform.position);
            var points=new Vector2[16];
            for(int i=0;i<points.Length;i++) { float a=Mathf.Lerp(-1.15f,1.15f,i/15f); points[i]=new Vector2(Facing*Mathf.Cos(a)*1.3f,.2f+Mathf.Sin(a)*1.1f); }
            Ink.Stroke(arc,points,Ink.Cream,.13f,70); Destroy(arc.gameObject,.12f);
            game.Sound.Play("slash");
            foreach(var enemy in game.Enemies.ToArray())
                if(enemy && !enemy.Dead && Vector2.Distance(center,enemy.transform.position)<(enemy.IsBoss?1.9f:1.2f)) enemy.TakeHit(Facing);
        }
        public void Hurt(int damage, Vector2 source, bool falling=false)
        {
            if(MossGame.Instance.State!=RunState.Playing || (!falling&&Time.time<invulnerable)) return;
            Health=Mathf.Max(0,Health-damage); invulnerable=Time.time+1.25f;
            dashUntil=0; knockUntil=Time.time+.2f;
            Body.linearVelocity=new Vector2(transform.position.x<source.x?-7:7,6);
            MossGame.Instance.Burst(transform.position,Ink.Coral,16); MossGame.Instance.Sound.Play("hurt");
            MossGame.Instance.Impact(.15f);
            if(Health==0) MossGame.Instance.SetState(RunState.Lost);
            else if(falling) { transform.position=MossGame.Instance.Checkpoint; Body.linearVelocity=Vector2.zero; }
        }
        public void Heal() { Health=5; invulnerable=Time.time+1; }
        void OnCollisionStay2D(Collision2D hit) { var enemy=hit.collider.GetComponent<MossEnemy>(); if(enemy&&!enemy.Dead) Hurt(1,enemy.transform.position); }
        void OnDestroy() { if(colliderBody&&colliderBody.sharedMaterial) Destroy(colliderBody.sharedMaterial); }
    }
}
