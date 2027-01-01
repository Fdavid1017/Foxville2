using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public sealed partial class RockPaperScissorsGame : MonoBehaviour
{
    [SerializeField] Font font;
    [SerializeField] Sprite dojo;
    [SerializeField] Sprite[] fighters;
    [SerializeField] Sprite[] attacks;

    enum Phase { Loading, Select, Fight, Result, Exit }
    enum Fighter { Rock, Paper, Scissors }
    Phase phase;
    int selected, winCoins;
    readonly string[] names = new string[3];

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        var rewards = new MinigameRewardConfig();
        rewards.Load();
        winCoins = rewards.RockPaperScissorsWin;
        for (int i = 0; i < names.Length; i++)
            names[i] = Local(((Fighter)i).ToString());
        BuildUI();
        Select();
    }

    static string Local(string key, params object[] args) =>
        LocalizationHelper.GetLocalizedString("Main", "RockPaperScissors." + key, args).ToUpperInvariant();

    void Select()
    {
        phase = Phase.Select;
        selection.SetActive(true);
        arena.SetActive(false);
        result.SetActive(false);
        Preview(selected);
    }

    void Preview(int index)
    {
        if (phase != Phase.Select) return;
        selected = index;
        portrait.sprite = fighters[index];
        caption.text = names[index];
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].color = i == index ? Gold : Ink;
        }
    }

    void Update()
    {
        if (phase == Phase.Loading || phase == Phase.Exit) return;
        if (PauseMenu.Blocked) return;
        bool hasSelection = UI.FeedbackButton.HasSelection;
        if (phase == Phase.Select)
        {
            if (!hasSelection && Input.GetKeyDown(KeyCode.LeftArrow)) Preview((selected + 2) % 3);
            if (!hasSelection && Input.GetKeyDown(KeyCode.RightArrow)) Preview((selected + 1) % 3);
            Idle(portrait, selected, 0, 76);
            if (!hasSelection && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))) Choose(selected);
        }
        else if (phase == Phase.Result && !hasSelection && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)))
            Select();
    }

    void Exit()
    {
        if (phase == Phase.Exit) return;
        phase = Phase.Exit;
        StopAllCoroutines();
        AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
    }

    void Choose(int index)
    {
        if (phase != Phase.Select) return;
        phase = Phase.Fight;
        selected = index;
        StartCoroutine(Duel(index, Random.Range(0, 3)));
    }

    static int Outcome(int player, int cpu) => player == cpu ? 0 : (player + 1) % 3 == cpu ? -1 : 1;

    static void Pose(Image image, float x, float y, float angle = 0, float sx = 1, float sy = 1)
    {
        var rect = image.rectTransform;
        rect.anchoredPosition = new Vector2(Mathf.Round(x), Mathf.Round(y));
        rect.localRotation = Quaternion.Euler(0, 0, angle);
        rect.localScale = new Vector3(sx, sy, 1);
    }

    void Idle(Image image, int id, float x, float y, int side = 1)
    {
        float beat = Mathf.Floor(Time.unscaledTime * 15) / 15 * (5 + id);
        float hop = Mathf.Abs(Mathf.Sin(beat));
        float rise = image == portrait ? hop * (7 + id * 4) : (hop * .06f - .04f) * 130;
        Pose(image, x + 5 * Mathf.Cos(beat), y + rise,
            Mathf.Sin(beat) * (2 + id), side * (1.03f - hop * .04f), .96f + hop * .06f);
    }

    static IEnumerator Animate(float duration, System.Action<float> draw)
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            draw(t / duration);
            yield return null;
        }
        draw(1);
    }

    IEnumerator Duel(int player, int cpu)
    {
        int outcome = Outcome(player, cpu);
        selection.SetActive(false);
        arena.SetActive(true);
        parcel.SetActive(false);
        for (int i = 0; i < 2; i++)
        {
            int id = i == 0 ? player : cpu;
            int side = i == 0 ? 1 : -1;
            actors[i].sprite = closeups[i].sprite = fighters[id];
            actors[i].enabled = true;
            Pose(actors[i], -side * 330, -65, 0, side);
            labels[i].text = names[id];
            hp[i].sizeDelta = new Vector2(446, 24);
        }

        FoxAudio.Play(FoxAudio.Cue.Whoosh);
        versus.SetActive(true);
        yield return Animate(.95f, t =>
        {
            float slide = Mathf.Pow(1 - Mathf.Clamp01(t * 3.8f), 3) + Mathf.Clamp01((t - .83f) * 6) * Mathf.Clamp01((t - .83f) * 6);
            Pose(closeups[0], -365 - slide * 730, -15, -5);
            Pose(closeups[1], 365 + slide * 730, -15, 5, -1);
            vs.localScale = Vector3.one * (Mathf.Clamp01((t - .14f) * 9) + .24f * Mathf.Sin(Mathf.Clamp01((t - .14f) * 5) * Mathf.PI));
        });
        versus.SetActive(false);
        yield return Animate(.48f, t =>
        {
            Idle(actors[0], player, -330, -65);
            Idle(actors[1], cpu, 330, -65, -1);
        });

        int attacker = outcome < 0 ? 1 : 0;
        int direction = attacker == 0 ? 1 : -1;
        var winner = actors[attacker];
        var loser = actors[1 - attacker];
        var move = (Fighter)(attacker == 0 ? player : cpu);
        winner.transform.SetAsLastSibling();
        winner.sprite = attacks[(int)move];
        bool draw = outcome == 0;
        float contact = draw ? -115 : move == Fighter.Rock ? 320 : 125;
        yield return Animate(.56f, t =>
        {
            float p = Mathf.Clamp01((t - .2f) / .8f);
            float x = Mathf.Lerp(-370, contact, p * p) + 40 * Mathf.Max(0, 1 - t * 5);
            float height = Mathf.Sin(p * Mathf.PI) * (!draw && move == Fighter.Rock ? 210 : 65);
            Pose(winner, direction * x, height - 65, direction * (move == Fighter.Paper ? -360 * p : 0), direction);
            if (draw)
            {
                loser.sprite = winner.sprite;
                Pose(loser, -x, height - 65, 0, -1);
            }
        });

        float hit = draw ? 0 : 320 * direction;
        FoxAudio.Play(FoxAudio.Cue.Hit);
        sparks.SetActive(true);
        yield return Animate(.84f, t =>
        {
            float recoil = Mathf.Clamp01(t * 2);
            float jump = Mathf.Sin(recoil * Mathf.PI);
            float shake = (FoxGraphics.Shake ? 13 : 0) * Mathf.Max(0, 1 - t * 4);
            stage.anchoredPosition = new Vector2(Mathf.Sin(90 * t), Mathf.Cos(78 * t)) * shake;
            Burst(hit, t, move == Fighter.Scissors && !draw);
            if (!draw) hp[1 - attacker].sizeDelta = new Vector2(446 * Mathf.Max(0, 1 - t * 5), 24);
            if (t > .21f) winner.sprite = fighters[(int)move];
            Pose(winner, direction * Mathf.Lerp(contact, -330, recoil), -65 + 120 * jump, direction * 13 * jump, direction);
            if (draw)
            {
                loser.sprite = winner.sprite;
                Pose(loser, Mathf.Lerp(115, 330, recoil), -65 + 120 * jump, -13 * jump, -1);
            }
            else if (move == Fighter.Rock)
            {
                float squash = Mathf.Clamp01(t * 12);
                Pose(loser, hit, -65 - 111 * squash, 0, -direction * (1 + .24f * squash), 1 - .88f * squash);
            }
            else if (move == Fighter.Paper)
            {
                float wrap = Mathf.Clamp01(t * 3);
                Pose(loser, hit, -65 + jump * 55, 360 * wrap, -direction * (1 - wrap), 1 - wrap);
                parcel.SetActive(t > .15f);
                parcel.transform.localScale = Vector3.one * wrap;
                parcel.GetComponent<RectTransform>().anchoredPosition = new Vector2(hit, -109 + Mathf.Abs(Mathf.Sin(t * 12)) * 90 * (1 - t));
            }
            else loser.enabled = false;
        });
        sparks.SetActive(false);
        int coins = outcome > 0 ? PetStatsHelper.AwardMoney(winCoins) : 0;
        headline.text = Local(draw ? "Draw" : outcome > 0 ? "Win" : "Loss");
        headline.color = outcome < 0 ? Coral : Gold;
        payout.text = coins > 0 ? Local("Coins", coins) : string.Empty;
        FoxAudio.Play(draw ? FoxAudio.Cue.Draw : outcome > 0 ? FoxAudio.Cue.Win : FoxAudio.Cue.Lose);
        result.SetActive(true);
        phase = Phase.Result;
        while (phase == Phase.Result)
        {
            if (outcome >= 0) Idle(actors[0], player, -330, -65);
            if (outcome <= 0) Idle(actors[1], cpu, 330, -65, -1);
            yield return null;
        }
    }
}
