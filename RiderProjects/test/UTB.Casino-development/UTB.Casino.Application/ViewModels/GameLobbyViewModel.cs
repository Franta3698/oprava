using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Application.ViewModels;

public class GameLobbyViewModel
{
    public decimal Balance { get; set; }
    public string Currency { get; set; } = "CZK";
    public IList<GameLobbyGameViewModel> Games { get; set; } = new List<GameLobbyGameViewModel>();
}

public class GameLobbyGameViewModel
{
    public Game Game { get; set; } = null!;
    public GameSession? LastSession { get; set; }
    
    public decimal NetResult => LastSession == null
        ? 0m
        : LastSession.Exchange - LastSession.BetAmount;
}
