using UnityEngine;

namespace FoxRunner
{
    public class PlayerController : MonoBehaviour
    {
        public float gravity = 19.62f;
        public float jumpForce = 8f;

        readonly Sprite[] run = new Sprite[8];
        readonly Sprite[] jump = new Sprite[4];
        Sprite idle;
        SpriteRenderer view;
        CharacterController body;
        float velocity;
        float stride;
        float bufferedJump;
        float landed;

        internal float LeftEdge => body.bounds.min.x;

        void Awake()
        {
            view = GetComponent<SpriteRenderer>();
            body = GetComponent<CharacterController>();
            idle = Load("idle");
            for (int i = 0; i < run.Length; i++)
                run[i] = Load("fox" + i);
            for (int i = 0; i < jump.Length; i++)
                jump[i] = Load("jump" + i);
        }

        static Sprite Load(string key)
        {
            var texture = Resources.Load<Texture2D>("Orchard/" + key);
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(.5f, 0), texture.width / 1.65f);
        }

        void OnEnable()
        {
            body.enabled = false;
            transform.position = new Vector3(-Camera.main.orthographicSize * Camera.main.aspect * .72f, .05f, 0);
            body.enabled = true;
            view.sprite = idle;
            velocity = stride = bufferedJump = landed = 0;
        }

        void Update()
        {
            if (PauseMenu.Blocked) return;
            var game = GameManager.Instance;
            if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W))
            {
                if (game.GameSpeed == 0)
                    game.StartGame();
                bufferedJump = .12f;
            }
            if (game.GameSpeed == 0)
                return;

            bool grounded = body.isGrounded || transform.position.y <= .055f;
            if (grounded && bufferedJump > 0)
            {
                FoxAudio.Play(FoxAudio.Cue.Jump, .4f);
                velocity = jumpForce;
                bufferedJump = 0;
            }
            bufferedJump -= Time.deltaTime;
            velocity -= gravity * Time.deltaTime;
            body.Move(Vector3.up * (velocity * Time.deltaTime));
            if (!body.isGrounded)
            {
                view.sprite = jump[velocity > 2 ? 0 : velocity < -2 ? 2 : 1];
                return;
            }

            if (!grounded)
            {
                landed = .06f;
                FoxAudio.Play(FoxAudio.Cue.Land, .32f);
            }
            velocity = -1;
            landed -= Time.deltaTime;
            stride += Time.deltaTime * Mathf.Min(18, game.GameSpeed * 2.4f);
            view.sprite = landed > 0 ? jump[3] : run[(int)stride % run.Length];
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Obstacle") && GameManager.Instance.GameSpeed > 0)
                GameManager.Instance.GameOver();
        }

        void OnDestroy()
        {
            Destroy(idle);
            foreach (var frame in run) Destroy(frame);
            foreach (var frame in jump) Destroy(frame);
        }
    }
}
