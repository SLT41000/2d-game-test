using UnityEngine;

namespace Mosslight
{
    public sealed class MossEnemy : MonoBehaviour
    {
        public bool IsBoss, Dead;
        public int Health {get;private set;}
        public int MaxHealth => IsBoss?18:3;
        public bool Engaged {get;private set;}
        Rigidbody2D body;
        Transform art;
        float home, radius, nextAttack, chargeUntil, stunnedUntil, hitUntil;
        int direction=1;
        public void Setup(bool boss,float patrolRadius)
        {
            IsBoss=boss; radius=patrolRadius; home=transform.position.x; Health=MaxHealth;
            body=gameObject.AddComponent<Rigidbody2D>(); body.gravityScale=3; body.freezeRotation=true;
            body.interpolation=RigidbodyInterpolation2D.Interpolate;
            var col=gameObject.AddComponent<CapsuleCollider2D>(); col.size=boss?new Vector2(2.2f,1.8f):new Vector2(1.05f,.85f);
            col.sharedMaterial=new PhysicsMaterial2D("Beetle frictionless") {friction=0};
            art=Ink.Beetle(transform,boss); nextAttack=Time.time+2;
        }
        void FixedUpdate()
        {
            var game=MossGame.Instance;
            if(Dead || game.State!=RunState.Playing) return;
            float dx=game.Hero.transform.position.x-transform.position.x;
            if(IsBoss)
            {
                Engaged=Mathf.Abs(dx)<16 && game.Hero.transform.position.x>65;
                if(!Engaged) chargeUntil=0;
            }
            float speed=1.45f;
            if(IsBoss)
            {
                speed=0;
                if(Engaged && Time.time>nextAttack)
                {
                    direction=dx>0?1:-1; chargeUntil=Time.time+1.25f; nextAttack=Time.time+3.1f;
                    game.Toast("THE GUARDIAN CHARGES — jump or dash through!");
                }
                if(Time.time<chargeUntil-.8f) { art.localRotation=Quaternion.Euler(0,0,Mathf.Sin(Time.time*50)*5); }
                else if(Time.time<chargeUntil) { speed=9; art.localRotation=Quaternion.identity; }
                else { art.localRotation=Quaternion.identity; }
                if(transform.position.x<67) direction=1;
                if(transform.position.x>81) direction=-1;
            }
            else
            {
                if(transform.position.x>home+radius) direction=-1;
                if(transform.position.x<home-radius) direction=1;
                var ledge=Physics2D.Raycast((Vector2)transform.position+new Vector2(direction*.7f,0),Vector2.down,1.2f,1<<8);
                if(!ledge) direction=-direction;
            }
            if(Time.time>stunnedUntil) body.linearVelocityX=direction*speed;
            float scale=IsBoss?2.1f:1;
            art.localScale=new Vector3(direction*scale,scale*(1+Mathf.Sin(Time.time*9)*.025f),1);
            art.gameObject.SetActive(Time.time>hitUntil||Mathf.FloorToInt(Time.time*30)%2==0);
        }
        public void TakeHit(int facing)
        {
            if(Dead) return;
            Health--; stunnedUntil=Time.time+.17f; hitUntil=Time.time+.12f;
            body.linearVelocity=new Vector2(facing*(IsBoss?2:7),IsBoss?1:3);
            var game=MossGame.Instance; game.Burst(transform.position,Ink.Gold,12); game.Sound.Play("hit"); game.Impact(IsBoss?.1f:.06f);
            if(Health<=0)
            {
                Dead=true; game.Enemies.Remove(this); game.Burst(transform.position,Ink.Mint,24);
                if(IsBoss) { game.BossDefeated=true; game.Toast("THE GROVE IS FREE  •  Enter the lantern gate"); game.Sound.Play("win"); }
                else game.Spores+=3;
                Destroy(gameObject);
            }
        }
        void OnDestroy() {var col=GetComponent<Collider2D>();if(col&&col.sharedMaterial) Destroy(col.sharedMaterial);}
    }
}
