using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class OneHandler : CurrencyHandler
    {
        public OneHandler() : base(1, "1 =>") { }
    }
}
