using System.Collections.Generic;
using UnityEngine;

public sealed class MoonhoppGame : MonoBehaviour
{
    const string RecordKey = "Moonhopp.HighScore";
    const float Gravity = 1600;
    const float Jump = 800;
    const float Step = 1f / 120;
    const float StartHeight = 85;
    const float Speed = 410;

    [SerializeField] MoonhoppView view;
    readonly List<Body> bodies = new();
    MinigameRewardConfig.ScoreReward reward;
    float lastBottom, x, y, velocity, cameraBottom, nextX, nextY, clock, remainder, flight;
    int score, record, direction;
    bool started, paused, dead, jet, exiting;

    public enum Kind { Pony, Satellite, Jet, Stone, Broken, Ice, Spring, Lava, Cap }

    class Body
    {
        public Kind kind;
        public float x, y;
        public RectTransform image;
        public bool gone;
    }

    void Start()
    {
        var config = new MinigameRewardConfig();
        config.Load();
        reward = config.Moonhopp;
        record = PlayerPrefs.GetInt(RecordKey);
        view.Build(Continue, Exit);
        Restart();
    }

    void Restart()
    {
        foreach (var body in bodies)
            Destroy(body.image.gameObject);
        bodies.Clear();
        lastBottom = x = cameraBottom = flight = remainder = clock = 0;
        started = paused = dead = jet = false;
        direction = 1;
        score = 0;
        velocity = Jump;
        y = StartHeight;
        Add(Kind.Stone, 0, y);
        Add(Kind.Stone, 145, y + 105);
        Add(Kind.Stone, -95, y + 235);
        nextX = 105;
        nextY = y + 350;
        Add(Kind.Stone, nextX, nextY);
        Generate();
        view.ResetRound(record);
        Render();
    }

    void Add(Kind kind, float px, float py)
    {
        bodies.Add(new Body { kind = kind, x = px, y = py, image = view.Spawn(kind) });
    }

    void Generate()
    {
        while (nextY < cameraBottom + 1150)
        {
            float difficulty = Mathf.Clamp01(nextY / 15000);
            float gap = Random.Range(95 + difficulty * 53, 130 + difficulty * 42);
            float descentTime = (Jump + Mathf.Sqrt(Jump * Jump - 2 * Gravity * gap)) / Gravity;
            float reach = Speed * descentTime * .77f;
            float sign = Random.value < .5f ? -1 : 1;
            float dx = Random.Range(100, Mathf.Min(225, reach)) * sign;
            if (Mathf.Abs(nextX + dx) > 225)
                dx = -dx;
            float previous = nextX;
            nextX += dx;
            nextY += gap;
            float roll = Random.value;
            var kind = roll < .09f ? Kind.Spring : roll < .24f ? Kind.Ice : Kind.Stone;
            Add(kind, nextX, nextY);
            if (roll > .93f)
                Add(Random.value < .5f ? Kind.Jet : Kind.Cap, nextX, nextY + 45);

            // Keep hazards on the outer edge opposite the reachable route.
            float side = previous + nextX > 0 ? -1 : 1;
            if (Mathf.Abs(nextX - side * 251) > 160 && Random.value < .56f - .28f * difficulty)
                Add(Random.value < .58f ? Kind.Broken : Kind.Lava, side * 251, nextY);
            else if (Mathf.Abs(nextX - side * 200) > 184 && Random.value < .18f + difficulty * .3f)
                Add(Kind.Satellite, side * 200, nextY - 12);
        }
    }

    void Update()
    {
        if (exiting) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (dead) Exit();
            else if (paused) Continue();
            else
            {
                paused = true;
                view.Dialog(false, score, record, 0);
            }
            return;
        }
        if (paused || dead)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                Continue();
            return;
        }

        int input = (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1 : 0)
                  - (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) ? 1 : 0);
        if (input != 0)
        {
            started = true;
            direction = input;
        }
        remainder += Time.deltaTime;
        while (remainder >= Step && !dead)
        {
            Tick(input);
            remainder -= Step;
        }
        Render();
    }

    void Tick(int input)
    {
        clock += Step;
        float oldY = y;
        x = Mathf.Clamp(x + input * Step * (jet ? 155 : Speed), -297, 297);
        if (flight > 0)
        {
            velocity = jet ? 1050 : 490;
            flight -= Step;
            if (flight <= 0)
            {
                jet = false;
                velocity = 455;
            }
        }
        else velocity -= Gravity * Step;
        y += velocity * Step;
        if (started)
        {
            cameraBottom = Mathf.Max(cameraBottom, y - 475);
            score = Mathf.Max(score, Mathf.FloorToInt((y - StartHeight) / 10));
        }
        if (y + 76 < cameraBottom)
        {
            Finish();
            return;
        }

        foreach (var body in bodies)
        {
            if (body.gone) continue;
            float distance = Mathf.Abs(x - PositionX(body));
            if (body.kind == Kind.Satellite)
            {
                if (!jet && distance < 52 && Mathf.Abs(y + 34 - body.y) < 43)
                {
                    Finish();
                    return;
                }
            }
            else if (body.kind == Kind.Jet || body.kind == Kind.Cap)
            {
                if (flight <= 0 && distance < 42 && Mathf.Abs(y + 32 - body.y) < 45)
                {
                    jet = body.kind == Kind.Jet;
                    FoxAudio.Play(FoxAudio.Cue.Boost);
                    flight = jet ? 1.65f : 2.15f;
                    body.gone = true;
                }
            }
            else if (distance < 80 && velocity < 0 && oldY >= body.y && y <= body.y)
            {
                if (body.kind == Kind.Lava)
                {
                    Finish();
                    return;
                }
                body.gone = body.kind == Kind.Broken || body.kind == Kind.Ice;
                if (body.gone) FoxAudio.Play(FoxAudio.Cue.Shatter, .38f);
                if (body.gone) view.Shatter(body.image);
                if (body.kind == Kind.Broken) continue;
                y = body.y;
                if (started) FoxAudio.Play(body.kind == Kind.Spring ? FoxAudio.Cue.Spring : FoxAudio.Cue.Bounce, .34f);
                velocity = body.kind == Kind.Spring ? 1330 : Jump;
            }
        }
        for (int i = bodies.Count - 1; i >= 0; i--)
        {
            var body = bodies[i];
            if (!body.gone && body.y + 32 >= cameraBottom) continue;
            Destroy(body.image.gameObject);
            bodies.RemoveAt(i);
        }
        Generate();
    }

    float PositionX(Body body) => body.kind == Kind.Satellite
        ? body.x + Mathf.Sin(clock * 2 + body.y) * 68 : body.x;

    void Render()
    {
        foreach (var body in bodies)
            body.image.anchoredPosition = new Vector2(PositionX(body), body.y - cameraBottom);
        view.Animate(clock, cameraBottom);
        view.Draw(x, y - cameraBottom, direction, flight > 0, jet, score, cameraBottom - lastBottom);
        lastBottom = cameraBottom;
    }

    void Finish()
    {
        FoxAudio.Play(FoxAudio.Cue.Lose);
        dead = true;
        if (score > record)
        {
            record = score;
            PlayerPrefs.SetInt(RecordKey, score);
            PlayerPrefs.Save();
        }
        int coins = PetStatsHelper.AwardMoney(reward.CoinsForScore(score));
        view.Dialog(true, score, record, coins);
    }

    void Continue()
    {
        if (dead) Restart();
        paused = false;
        view.HideDialog();
    }

    void Exit()
    {
        if (exiting) return;
        exiting = true;
        view.gameObject.SetActive(false);
        AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
    }

    void OnApplicationFocus(bool focused)
    {
        if (focused || !started || paused || dead || exiting) return;
        paused = true;
        view.Dialog(false, score, record, 0);
    }
}
