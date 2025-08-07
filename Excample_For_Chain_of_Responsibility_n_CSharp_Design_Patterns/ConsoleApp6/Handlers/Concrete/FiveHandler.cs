using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class FiveHandler : CurrencyHandler
    {
        public FiveHandler() : base(5, "5 =>") { }
    }
}
