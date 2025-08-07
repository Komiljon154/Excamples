using MoneyChangeChain.Models;
using System;

namespace MoneyChangeChain.Handlers.Abstract
{
    public abstract class CurrencyHandler
    {
        protected CurrencyHandler nextHandler;
        protected int denomination;
        protected string name;

        public CurrencyHandler(int denomination, string name)
        {
            this.denomination = denomination;
            this.name = name;
        }

        public void SetNext(CurrencyHandler handler)
        {
            nextHandler = handler;
        }

        public virtual void HandleChange(ChangeRequest request)
        {
            int count = request.Amount / denomination;
            request.Result[request.CurrentIndex] = count;
            request.Amount %= denomination;
            request.CurrentIndex++;


            if (nextHandler != null && request.Amount > 0)
            {
                nextHandler.HandleChange(request);
            }
        }
    }
}
