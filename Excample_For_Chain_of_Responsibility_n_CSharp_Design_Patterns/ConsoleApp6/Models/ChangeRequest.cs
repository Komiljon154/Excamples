namespace MoneyChangeChain.Models
{
    public class ChangeRequest
    {
        public int Amount { get; set; }
        public int[] Result { get; set; }
        public int CurrentIndex { get; set; }

        public ChangeRequest(int amount)
        {
            Amount = amount;
            Result = new int[6]; 
            CurrentIndex = 0;
        }
    }
}
