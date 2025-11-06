using DesafioMVC.Models;

namespace DesafioMVC.Helpers
{
    public static class SortingHelper
    {
        public static List<Produto> BubbleSortByNome(List<Produto> input)
        {
            var arr = input.ToList(); // cópia
            for (int i = 0; i < arr.Count - 1; i++)
            {
                for (int j = 0; j < arr.Count - i - 1; j++)
                {
                    if (string.Compare(arr[j].Nome, arr[j + 1].Nome, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    }
                }
            }
            return arr;
        }
    }

}
