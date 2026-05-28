namespace OSLABUTEN2.Models
{
    public class TextReport
    {
        public int SentenceCount { get; set; }
        public int SymbolCount { get; set; }
        public int WordCount { get; set; }
        public int QuestionSentenceCount { get; set; }
        public int ExclamationSentenceCount { get; set; }
        public override string ToString()
        {
            return
                $"Количество предложений: {SentenceCount}\n" +
                $"Количество символов: {SymbolCount}\n" +
                $"Количество слов: {WordCount}\n" +
                $"Количество вопросительных предложений: {QuestionSentenceCount}\n" +
                $"Количество восклицательных предложений: {ExclamationSentenceCount}";
        }
    }
}