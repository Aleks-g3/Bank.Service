using Bank.Service.Application;
using Bank.Service.Domain;
using System.Text;

namespace Bank.Service.Tests
{
    /// <summary>
    /// Characterisation tests that pin the current behaviour of
    /// <see cref="CardActionRules.IsActionAllowed"/> across every combination of
    /// (AllowedAction x CardType x CardStatus x isPinSet).
    /// The golden snapshot was captured before the rules were refactored, so any
    /// accidental behaviour change fails here.
    /// </summary>
    public class CardActionRulesCharacterizationTests
    {
        [Fact]
        public void IsActionAllowed_MatchesSnapshot_ForAllCombinations()
        {
            var snapshot = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "CardActionRules.snapshot.txt"));

            Assert.Equal(snapshot, RenderCurrentOutput());
        }

        private static string RenderCurrentOutput()
        {
            var sb = new StringBuilder();
            foreach (AllowedAction action in Enum.GetValues<AllowedAction>())
            foreach (CardType cardType in Enum.GetValues<CardType>())
            foreach (CardStatus cardStatus in Enum.GetValues<CardStatus>())
            foreach (var isPinSet in new[] { false, true })
            {
                var allowed = CardActionRules.IsActionAllowed(action, cardType, cardStatus, isPinSet);
                sb.AppendLine($"{action}|{cardType}|{cardStatus}|{isPinSet}={allowed}");
            }
            return sb.ToString();
        }
    }
}
