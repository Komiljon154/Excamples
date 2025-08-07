using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class HundredHandler : CurrencyHandler
    {
        public HundredHandler() : base(100, "100 =>") { }
    }
}
