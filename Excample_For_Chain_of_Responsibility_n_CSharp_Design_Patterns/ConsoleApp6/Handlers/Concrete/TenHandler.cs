using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class TenHandler : CurrencyHandler
    {
        public TenHandler() : base(10, "10 =>") { }
    }
}
