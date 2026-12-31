using Godot;
using Parachute.Core;

namespace Parachute.Game;

/// <summary>The first scene. Picks a game, normal or kids mode, and Game A or B.</summary>
public partial class TitleScreen : Control
{
    public const string ScenePath = "res://scenes/Title.tscn";

    private readonly HighScores _highScores = HighScoreStorage.Load();
    private readonly List<GameCard> _cards = [];

    /// <summary>What each input action from the project settings does on this screen.</summary>
    private readonly Dictionary<string, Action> _responses;

    private int _chosenIndex;

    public TitleScreen() => _responses = new Dictionary<string, Action>
    {
        ["go_back"] = () => GetTree().Quit(),
        ["toggle_mute"] = SoundEffects.ToggleMute,
        ["toggle_kids_mode"] = ToggleKidsMode,
        ["move_left"] = () => ChooseGame(_chosenIndex - 1),
        ["move_right"] = () => ChooseGame(_chosenIndex + 1),
        ["start_game_a"] = () => StartGame(GameMode.GameA),
        ["start_game_b"] = () => StartGame(GameMode.GameB),
        ["play_again"] = () => StartGame(GameMode.GameA),
    };

    [Export] public required PackedScene CardScene { get; set; }
    [Export] public required Container Cards { get; set; }
    [Export] public required Button GameAButton { get; set; }
    [Export] public required Button GameBButton { get; set; }
    [Export] public required Button KidsButton { get; set; }
    [Export] public required Label DetailsLabel { get; set; }

    public override void _Ready()
    {
        for (var i = 0; i < GameCatalogue.Games.Count; i++) AddCard(i);
        GameAButton.Pressed += () => StartGame(GameMode.GameA);
        GameBButton.Pressed += () => StartGame(GameMode.GameB);
        KidsButton.Pressed += ToggleKidsMode;

        ShowDifficulty();
        ChooseGame(GameCatalogue.Games.ToList().FindIndex(game => game.Title == GameSession.Title));
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        var pressedAction = _responses.Keys.FirstOrDefault(action => @event.IsActionPressed(action));
        if (pressedAction is not null) _responses[pressedAction]();
    }

    private void AddCard(int index)
    {
        var card = CardScene.Instantiate<GameCard>();
        card.ShowGame(GameCatalogue.Games[index]);
        card.Pressed += () => ChooseGame(index);
        _cards.Add(card);
        Cards.AddChild(card);
    }

    /// <summary>Going past either end wraps around to the other.</summary>
    private void ChooseGame(int index)
    {
        _chosenIndex = Mathf.PosMod(index, GameCatalogue.Games.Count);
        for (var i = 0; i < _cards.Count; i++) _cards[i].SetPressedNoSignal(i == _chosenIndex);

        var game = GameCatalogue.Games[_chosenIndex];
        GameSession.Title = game.Title;
        DetailsLabel.Text = $"{game.Controls}\nIn Game B, {game.GameBTwist}";
    }

    private void ToggleKidsMode()
    {
        GameSession.Difficulty = GameSession.Difficulty == Difficulty.Kids ? Difficulty.Normal : Difficulty.Kids;
        ShowDifficulty();
    }

    private void ShowDifficulty()
    {
        KidsButton.Text = GameSession.Difficulty == Difficulty.Kids ? "K   KIDS MODE ON" : "K   KIDS MODE OFF";
        KidsButton.SetPressedNoSignal(GameSession.Difficulty == Difficulty.Kids);
        foreach (var (card, game) in _cards.Zip(GameCatalogue.Games))
        {
            card.ShowBest(GetBest(game.Title, GameMode.GameA), GetBest(game.Title, GameMode.GameB));
        }
    }

    private int GetBest(GameTitle title, GameMode mode) =>
        _highScores.GetBest(new GameChoice(title, mode, GameSession.Difficulty));

    private void StartGame(GameMode mode)
    {
        GameSession.Mode = mode;
        GetTree().ChangeSceneToFile(GameCatalogue.Games[_chosenIndex].ScenePath);
    }
}
