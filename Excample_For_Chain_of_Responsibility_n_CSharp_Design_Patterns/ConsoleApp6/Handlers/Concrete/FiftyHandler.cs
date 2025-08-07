using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class FiftyHandler : CurrencyHandler
    {
        public FiftyHandler() : base(50, "50 =>") { }
    }
}
